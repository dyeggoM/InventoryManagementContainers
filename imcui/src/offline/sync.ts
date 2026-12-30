import { ApiError, api, getErrorMessage, isNetworkError } from '../services/api';
import type { Constants } from '../services/constants';
import type { Item } from '../services/items';
import { currentSession, type OfflineSession } from './context';
import {
  acquireSyncLease,
  constantDelete,
  constantGetInOrg,
  constantPut,
  constantsAll,
  itemDelete,
  itemGetInOrg,
  itemPut,
  itemsAll,
  outboxAll,
  outboxDelete,
  outboxGet,
  outboxPut,
  releaseSyncLease,
  renewSyncLease,
  updateMeta,
} from './db';
import { intentReferences, newIntentId, recomputePendingFlags, refreshQueueFromDb } from './outbox';
import { mergeAttachments } from './snapshot';
import {
  lastSyncError,
  markServerReachable,
  markServerUnreachable,
  paused,
  syncing,
} from './state';
import type {
  CachedItem,
  ConstantCreatePayload,
  DetachChildPayload,
  ItemCreatePayload,
  ItemIdPayload,
  ItemUpdatePayload,
  MoveChildrenPayload,
  OutboxIntent,
} from './types';

function withExpectedUpdatedAt(endpoint: string, expected: string | undefined): string {
  if (!expected) return endpoint;
  const separator = endpoint.includes('?') ? '&' : '?';
  return `${endpoint}${separator}expectedUpdatedAt=${encodeURIComponent(expected)}`;
}

async function sendIntent(intent: OutboxIntent): Promise<unknown> {
  const expected = intent.expectedUpdatedAt;
  switch (intent.kind) {
    case 'item.create': {
      const payload = intent.payload as ItemCreatePayload;
      return api.post<Item>('/item', payload.item, {
        headers: { 'Idempotency-Key': intent.id },
      });
    }
    case 'item.update': {
      const payload = intent.payload as ItemUpdatePayload;
      return api.put<Item | undefined>(
        withExpectedUpdatedAt(`/item/${payload.id}`, expected),
        payload.item,
      );
    }
    case 'item.delete': {
      const payload = intent.payload as ItemIdPayload;
      return api.delete<void>(withExpectedUpdatedAt(`/item/${payload.id}`, expected));
    }
    case 'item.moveChildren': {
      const payload = intent.payload as MoveChildrenPayload;
      return api.post<unknown>(
        withExpectedUpdatedAt(`/item/${payload.parentId}/children`, expected),
        {
          ids: payload.ids,
        },
      );
    }
    case 'item.detachChild': {
      const payload = intent.payload as DetachChildPayload;
      return api.delete<void>(
        withExpectedUpdatedAt(`/item/${payload.parentId}/children/${payload.childId}`, expected),
      );
    }
    case 'item.activate': {
      const payload = intent.payload as ItemIdPayload;
      return api.patch<Item | undefined>(
        withExpectedUpdatedAt(`/item/${payload.id}/activate`, expected),
      );
    }
    case 'constant.create': {
      const payload = intent.payload as ConstantCreatePayload;
      return api.post<Constants>('/constants', payload.constant, {
        headers: { 'Idempotency-Key': intent.id },
      });
    }
  }
}

function extractCurrent(error: unknown): Item | undefined {
  if (!(error instanceof ApiError) || error.status !== 409) return undefined;
  const data = error.data;
  if (!data || typeof data !== 'object') return undefined;
  const current = (data as { current?: unknown }).current;
  if (!current || typeof current !== 'object') return undefined;
  return current as Item;
}

async function refreshItemVersion(id: number): Promise<Item | undefined> {
  try {
    const fetched = await api.get<Item>(`/item/${id}`);
    markServerReachable();
    return fetched;
  } catch (error) {
    if (isNetworkError(error)) throw error;
    return undefined;
  }
}

function sortAttributesValue(value: unknown): unknown {
  if (Array.isArray(value)) return value.map(sortAttributesValue);
  if (value && typeof value === 'object') {
    const record = value as Record<string, unknown>;
    const sorted: Record<string, unknown> = {};
    for (const key of Object.keys(record).toSorted()) {
      sorted[key] = sortAttributesValue(record[key]);
    }
    return sorted;
  }
  return value;
}

function canonicalAttributes(raw: string | null | undefined): string {
  if (!raw) return '';
  try {
    return JSON.stringify(sortAttributesValue(JSON.parse(raw)));
  } catch {
    return raw;
  }
}

function intentMatchesCurrent(intent: OutboxIntent, current: Item): boolean {
  if (intent.kind !== 'item.update') return false;
  const payload = (intent.payload as ItemUpdatePayload).item;
  if ((payload.label ?? '') !== (current.label ?? '')) return false;
  if ((payload.parentId ?? null) !== (current.parentId ?? null)) return false;
  return canonicalAttributes(payload.attributes) === canonicalAttributes(current.attributes);
}

function canonicalItemRecord(
  item: Item,
  orgId: string,
  existing: CachedItem | undefined,
  order?: number,
): CachedItem {
  const merged = mergeAttachments(item.attachments, item.attachmentCount, existing);
  return {
    id: item.id,
    orgId: existing?.orgId ?? orgId,
    label: item.label ?? existing?.label ?? '',
    icon: item.icon ?? existing?.icon ?? '',
    parentId: item.parentId !== undefined ? item.parentId : (existing?.parentId ?? null),
    attributes: item.attributes !== undefined ? item.attributes : (existing?.attributes ?? null),
    attachments: merged.attachments,
    attachmentCount: merged.attachmentCount ?? existing?.attachmentCount,
    updatedAt:
      typeof item.updatedAt === 'string'
        ? item.updatedAt
        : item.updatedAt === null
          ? null
          : (existing?.updatedAt ?? null),
    pending: existing?.pending ?? false,
    order: existing?.order ?? order,
  };
}

async function upsertCanonicalItem(item: Item, orgId: string): Promise<void> {
  const existing = await itemGetInOrg(item.id, orgId);
  await itemPut(canonicalItemRecord(item, orgId, existing));
}

function targetEntityId(intent: OutboxIntent): number | undefined {
  switch (intent.kind) {
    case 'item.update':
      return (intent.payload as ItemUpdatePayload).id;
    case 'item.delete':
    case 'item.activate':
      return (intent.payload as ItemIdPayload).id;
    case 'item.moveChildren':
      return (intent.payload as MoveChildrenPayload).parentId;
    case 'item.detachChild':
      return (intent.payload as DetachChildPayload).parentId;
    default:
      return undefined;
  }
}

function remapId(value: number, tempId: number, realId: number): number {
  return value === tempId ? realId : value;
}

function remapIntent(intent: OutboxIntent, tempId: number, realId: number): OutboxIntent {
  switch (intent.kind) {
    case 'item.create': {
      const payload = intent.payload as ItemCreatePayload;
      const parentId = payload.item.parentId;
      return {
        ...intent,
        payload: {
          item: {
            ...payload.item,
            parentId: typeof parentId === 'number' ? remapId(parentId, tempId, realId) : parentId,
          },
        },
      };
    }
    case 'item.update': {
      const payload = intent.payload as ItemUpdatePayload;
      const parentId = payload.item.parentId;
      return {
        ...intent,
        payload: {
          id: remapId(payload.id, tempId, realId),
          item: {
            ...payload.item,
            id: remapId(payload.item.id, tempId, realId),
            parentId: typeof parentId === 'number' ? remapId(parentId, tempId, realId) : parentId,
          },
        },
      };
    }
    case 'item.delete':
    case 'item.activate': {
      const payload = intent.payload as ItemIdPayload;
      return { ...intent, payload: { id: remapId(payload.id, tempId, realId) } };
    }
    case 'item.moveChildren': {
      const payload = intent.payload as MoveChildrenPayload;
      return {
        ...intent,
        payload: {
          parentId: remapId(payload.parentId, tempId, realId),
          ids: payload.ids.map((id) => remapId(id, tempId, realId)),
        },
      };
    }
    case 'item.detachChild': {
      const payload = intent.payload as DetachChildPayload;
      return {
        ...intent,
        payload: {
          parentId: remapId(payload.parentId, tempId, realId),
          childId: remapId(payload.childId, tempId, realId),
        },
      };
    }
    case 'constant.create': {
      const payload = intent.payload as ConstantCreatePayload;
      const parentId = payload.constant.parentId;
      return {
        ...intent,
        payload: {
          constant: {
            ...payload.constant,
            parentId: typeof parentId === 'number' ? remapId(parentId, tempId, realId) : parentId,
          },
        },
      };
    }
  }
}

async function remapRemainingIntents(
  tempId: number,
  realId: number,
  canonicalUpdatedAt: string | undefined,
  allowExpectedFromCreate: boolean,
): Promise<void> {
  const remaining = await outboxAll();
  for (const intent of remaining) {
    const remapped = remapIntent(intent, tempId, realId);
    if (
      allowExpectedFromCreate &&
      canonicalUpdatedAt &&
      targetEntityId(remapped) === realId &&
      !remapped.expectedUpdatedAt
    ) {
      remapped.expectedUpdatedAt = canonicalUpdatedAt;
    }
    await outboxPut(remapped);
  }
}

async function remapCachedItemIds(tempId: number, realId: number, orgId: string): Promise<void> {
  const records = await itemsAll();
  for (const record of records) {
    if (record.orgId !== orgId) continue;
    if (record.id === tempId) continue;
    if (record.parentId === tempId) {
      await itemPut({ ...record, parentId: realId });
    }
  }
}

async function remapCachedConstantIds(
  tempId: number,
  realId: number,
  orgId: string,
): Promise<void> {
  const records = await constantsAll();
  for (const record of records) {
    if (record.orgId !== orgId) continue;
    if (record.id === tempId) continue;
    if (record.parentId === tempId) {
      await constantPut({ ...record, parentId: realId });
    }
  }
}

async function propagateExpectedForItem(
  id: number,
  canonicalUpdatedAt: string | undefined,
  skipId?: string,
): Promise<void> {
  const remaining = await outboxAll();
  for (const intent of remaining) {
    if (intent.id === skipId) continue;
    if (targetEntityId(intent) !== id) continue;
    if (canonicalUpdatedAt) {
      await outboxPut({ ...intent, expectedUpdatedAt: canonicalUpdatedAt });
    } else if (intent.expectedUpdatedAt !== undefined) {
      await outboxPut({ ...intent, expectedUpdatedAt: undefined });
    }
  }
}

async function clearExpectedForIds(ids: number[]): Promise<void> {
  const wanted = new Set(ids);
  const remaining = await outboxAll();
  for (const intent of remaining) {
    const target = targetEntityId(intent);
    if (target === undefined || !wanted.has(target)) continue;
    if (intent.expectedUpdatedAt !== undefined) {
      await outboxPut({ ...intent, expectedUpdatedAt: undefined });
    }
  }
}

async function clearCachedUpdatedAt(ids: number[], orgId: string): Promise<void> {
  for (const id of ids) {
    const record = await itemGetInOrg(id, orgId);
    if (record && record.updatedAt !== undefined) {
      await itemPut({ ...record, updatedAt: undefined });
    }
  }
}

async function finishCreateItem(intent: OutboxIntent, response: unknown): Promise<void> {
  const payload = intent.payload as ItemCreatePayload;
  const tempId = intent.tempId;
  const item = response as Item | undefined;
  if (tempId === undefined || !item || typeof item.id !== 'number') {
    throw new Error('La API no devolvió el identificador del ítem creado.');
  }
  const existing = await itemGetInOrg(tempId, intent.orgId);
  const canonical: Item = {
    ...payload.item,
    ...item,
    id: item.id,
  };
  const canonicalUpdatedAt =
    typeof canonical.updatedAt === 'string' ? canonical.updatedAt : undefined;
  await itemPut(canonicalItemRecord(canonical, intent.orgId, existing));
  await itemDelete(tempId);
  await remapCachedItemIds(tempId, item.id, intent.orgId);
  await remapRemainingIntents(tempId, item.id, canonicalUpdatedAt, true);
}

async function finishCreateConstant(intent: OutboxIntent, response: unknown): Promise<void> {
  const payload = intent.payload as ConstantCreatePayload;
  const tempId = intent.tempId;
  const constant = response as Constants | undefined;
  if (tempId === undefined || !constant || typeof constant.id !== 'number') {
    throw new Error('La API no devolvió el identificador de la constante creada.');
  }
  const existing = await constantGetInOrg(tempId, intent.orgId);
  await constantPut({
    id: constant.id,
    orgId: existing?.orgId ?? intent.orgId,
    code: constant.code ?? payload.constant.code ?? constant.label,
    label: constant.label ?? payload.constant.label,
    icon: constant.icon ?? existing?.icon ?? '',
    group: constant.group ?? existing?.group ?? '',
    sortOrder: constant.sortOrder ?? existing?.sortOrder ?? 0,
    parentId: constant.parentId !== undefined ? constant.parentId : (existing?.parentId ?? null),
    description: constant.description ?? existing?.description ?? '',
    dataType: constant.dataType ?? existing?.dataType ?? null,
    updatedAt:
      typeof constant.updatedAt === 'string'
        ? constant.updatedAt
        : constant.updatedAt === null
          ? null
          : (existing?.updatedAt ?? null),
    pending: existing?.pending ?? false,
    order: existing?.order,
  });
  await constantDelete(tempId);
  await remapCachedConstantIds(tempId, constant.id, intent.orgId);
  const remaining = await outboxAll();
  for (const pending of remaining) {
    await outboxPut(remapIntent(pending, tempId, constant.id));
  }
}

async function finishSuccess(intent: OutboxIntent, response: unknown): Promise<void> {
  if (intent.kind === 'item.create') {
    await finishCreateItem(intent, response);
  } else if (intent.kind === 'constant.create') {
    await finishCreateConstant(intent, response);
  } else if (intent.kind === 'item.update' || intent.kind === 'item.activate') {
    const id = targetEntityId(intent);
    let item = response as Item | undefined;
    if (
      intent.kind === 'item.update' &&
      id !== undefined &&
      !(item && typeof item.updatedAt === 'string')
    ) {
      const fetched = await refreshItemVersion(id);
      if (fetched && typeof fetched.id === 'number') item = fetched;
    }
    if (item && typeof item.id === 'number') {
      await upsertCanonicalItem(item, intent.orgId);
    }
    const canonicalUpdatedAt =
      item && typeof item.updatedAt === 'string' ? item.updatedAt : undefined;
    if (id !== undefined) {
      if (!canonicalUpdatedAt) await clearCachedUpdatedAt([id], intent.orgId);
      await propagateExpectedForItem(id, canonicalUpdatedAt, intent.id);
    }
  } else if (intent.kind === 'item.moveChildren') {
    const ids = (intent.payload as MoveChildrenPayload).ids;
    await clearExpectedForIds(ids);
    await clearCachedUpdatedAt(ids, intent.orgId);
  } else if (intent.kind === 'item.detachChild') {
    const childId = (intent.payload as DetachChildPayload).childId;
    await clearExpectedForIds([childId]);
    await clearCachedUpdatedAt([childId], intent.orgId);
  }
  await outboxDelete(intent.id);
  await recomputePendingFlags();
  await refreshQueueFromDb();
}

async function pauseForLogin(session: OfflineSession): Promise<void> {
  paused.value = { email: session.email };
  await updateMeta({ pausedEmail: session.email });
}

async function replayOne(
  intent: OutboxIntent,
  session: OfflineSession,
): Promise<'ok' | 'blocked' | 'stop' | 'pause'> {
  try {
    const response = await sendIntent(intent);
    markServerReachable();
    await finishSuccess(intent, response);
    return 'ok';
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      await pauseForLogin(session);
      return 'pause';
    }
    if (isNetworkError(error)) {
      markServerUnreachable();
      lastSyncError.value = getErrorMessage(error);
      return 'stop';
    }
    if (error instanceof ApiError && error.status >= 500) {
      lastSyncError.value = error.message;
      return 'stop';
    }
    if (intent.kind === 'item.delete' && error instanceof ApiError && error.status === 404) {
      markServerReachable();
      await finishSuccess(intent, undefined);
      return 'ok';
    }
    if (error instanceof ApiError && error.status === 409) {
      const current = extractCurrent(error);
      if (current && intentMatchesCurrent(intent, current)) {
        markServerReachable();
        await finishSuccess(intent, current);
        return 'ok';
      }
      if (current) {
        await outboxPut({
          ...intent,
          status: 'conflict',
          current,
          error: error.message,
        });
        await refreshQueueFromDb();
        return 'blocked';
      }
    }
    if (error instanceof ApiError && error.status >= 400 && error.status < 500) {
      await outboxPut({ ...intent, status: 'failed', error: error.message });
      await refreshQueueFromDb();
      return 'blocked';
    }
    lastSyncError.value = getErrorMessage(error);
    return 'stop';
  }
}

const LEASE_MS = 10_000;
const syncOwner = newIntentId();

interface NavigatorLocks {
  request(
    name: string,
    options: { ifAvailable: boolean },
    callback: (lock: unknown) => Promise<void>,
  ): Promise<void>;
}

function navigatorLocks(): NavigatorLocks | undefined {
  if (typeof navigator === 'undefined') return undefined;
  const locks = (navigator as unknown as { locks?: NavigatorLocks }).locks;
  return locks && typeof locks.request === 'function' ? locks : undefined;
}

async function runSync(renew?: () => Promise<void>): Promise<void> {
  const session = currentSession();
  if (!session) return;
  if (paused.value) {
    if (paused.value.email !== session.email) paused.value = null;
    paused.value = null;
    await updateMeta({ pausedEmail: null });
  }
  if (typeof navigator !== 'undefined' && navigator.onLine === false) return;

  syncing.value = true;
  lastSyncError.value = null;
  const skipped = new Set<string>();
  try {
    for (;;) {
      if (renew) await renew();
      const intents = (await outboxAll()).filter(
        (intent) => intent.orgId === session.orgId && intent.userId === session.userId,
      );
      const blocked = new Set<number>();
      for (const intent of intents) {
        if (intent.status !== 'pending' || skipped.has(intent.id)) {
          for (const id of intentReferences(intent)) blocked.add(id);
        }
      }
      const next = intents.find(
        (intent) =>
          intent.status === 'pending' &&
          !skipped.has(intent.id) &&
          !intentReferences(intent).some((id) => blocked.has(id)),
      );
      if (!next) break;
      const outcome = await replayOne(next, session);
      if (outcome === 'stop' || outcome === 'pause') break;
      if (outcome === 'blocked') skipped.add(next.id);
    }
  } finally {
    syncing.value = false;
    await refreshQueueFromDb();
  }
}

let running: Promise<void> | null = null;

async function runExclusive(): Promise<void> {
  const locks = navigatorLocks();
  if (locks) {
    await locks.request('imc-sync', { ifAvailable: true }, async (lock) => {
      if (!lock) return;
      await runSync();
    });
    return;
  }
  if (!(await acquireSyncLease(syncOwner, Date.now(), LEASE_MS))) return;
  try {
    await runSync(async () => {
      await renewSyncLease(syncOwner, Date.now(), LEASE_MS);
    });
  } finally {
    await releaseSyncLease(syncOwner);
  }
}

export function syncNow(): Promise<void> {
  if (!running) {
    running = runExclusive().finally(() => {
      running = null;
    });
  }
  return running;
}

async function revertPrevious(intent: OutboxIntent): Promise<void> {
  if (intent.kind === 'item.moveChildren') {
    const previous = Array.isArray(intent.previous)
      ? (intent.previous as { id: number; parentId: number | null }[])
      : [];
    for (const entry of previous) {
      const child = await itemGetInOrg(entry.id, intent.orgId);
      if (child) await itemPut({ ...child, parentId: entry.parentId });
    }
  } else if (intent.kind === 'item.detachChild') {
    const previous = intent.previous as { id: number; parentId: number | null } | null;
    if (previous) {
      const child = await itemGetInOrg(previous.id, intent.orgId);
      if (child) await itemPut({ ...child, parentId: previous.parentId });
    }
  }
}

export async function resolveConflict(intentId: string, choice: 'mine' | 'theirs'): Promise<void> {
  const intent = await outboxGet(intentId);
  if (!intent) return;
  if (choice === 'theirs') {
    await revertPrevious(intent);
    if (intent.current) {
      const orgId = intent.orgId;
      const id = intent.current.id;
      const existing = await itemGetInOrg(id, orgId);
      await itemPut(canonicalItemRecord(intent.current, orgId, existing));
    }
    await outboxDelete(intentId);
    await recomputePendingFlags();
    await refreshQueueFromDb();
    return;
  }
  const expectedUpdatedAt =
    intent.current && typeof intent.current.updatedAt === 'string'
      ? intent.current.updatedAt
      : undefined;
  await outboxPut({
    ...intent,
    status: 'pending',
    current: undefined,
    error: undefined,
    expectedUpdatedAt,
  });
  await refreshQueueFromDb();
  await syncNow();
}

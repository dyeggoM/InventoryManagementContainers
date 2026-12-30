import type { Constants } from '../services/constants';
import type { Item } from '../services/items';
import { assertCanQueue, currentSession } from './context';
import {
  allocateTempCounter,
  constantDelete,
  constantGet,
  constantGetInOrg,
  constantPut,
  constantsAll,
  itemDelete,
  itemGet,
  itemGetInOrg,
  itemPut,
  itemsAll,
  outboxAdd,
  outboxAll,
  outboxDelete,
  outboxGet,
  outboxPut,
} from './db';
import { queue } from './state';
import type {
  CachedConstant,
  CachedItem,
  ConstantCreatePayload,
  DetachChildPayload,
  IntentKind,
  IntentPayload,
  ItemCreatePayload,
  ItemIdPayload,
  ItemUpdatePayload,
  MoveChildrenPayload,
  OutboxIntent,
} from './types';

export function newIntentId(): string {
  if (typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function') {
    return crypto.randomUUID();
  }
  return `intent-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 10)}`;
}

const MAX_DEPTH = 12;

function parentChainHas(records: CachedItem[], startId: number, targetId: number): boolean {
  const byId = new Map(records.map((row) => [row.id, row]));
  const seen = new Set<number>();
  let current: number | null | undefined = startId;
  while (current != null && !seen.has(current)) {
    if (current === targetId) return true;
    seen.add(current);
    current = byId.get(current)?.parentId ?? null;
  }
  return false;
}

function depthOf(records: CachedItem[], id: number): number {
  const byId = new Map(records.map((row) => [row.id, row]));
  const seen = new Set<number>();
  let depth = 0;
  let current: number | null | undefined = id;
  while (current != null && !seen.has(current)) {
    seen.add(current);
    depth += 1;
    current = byId.get(current)?.parentId ?? null;
  }
  return depth;
}

function subtreeHeight(records: CachedItem[], id: number): number {
  const childrenByParent = new Map<number, number[]>();
  for (const row of records) {
    if (row.parentId == null) continue;
    const list = childrenByParent.get(row.parentId) ?? [];
    list.push(row.id);
    childrenByParent.set(row.parentId, list);
  }
  const walk = (current: number, seen: Set<number>): number => {
    if (seen.has(current)) return 0;
    seen.add(current);
    let height = 0;
    for (const child of childrenByParent.get(current) ?? []) {
      height = Math.max(height, walk(child, new Set(seen)));
    }
    return height + 1;
  };
  return walk(id, new Set());
}

function assertParentAllowed(
  records: CachedItem[],
  childId: number,
  parentId: number | null,
): void {
  if (parentId == null) return;
  if (parentId === childId) {
    throw new Error('No se puede mover: un ítem no puede ser su propio padre.');
  }
  if (parentChainHas(records, parentId, childId)) {
    const label = records.find((row) => row.id === parentId)?.label || `#${parentId}`;
    throw new Error(
      `No se puede mover: «${label}» quedaría dentro de sí mismo (la jerarquía tendría un ciclo).`,
    );
  }
  const level = depthOf(records, parentId) + subtreeHeight(records, childId);
  if (level > MAX_DEPTH) {
    throw new Error(
      `No se puede mover: la jerarquía alcanzaría el nivel ${level}; el máximo permitido es ${MAX_DEPTH}.`,
    );
  }
}

function withoutLocalFields(item: Item): Item {
  return {
    id: item.id,
    label: item.label,
    icon: item.icon ?? '',
    children: [],
    parentId: item.parentId ?? null,
    attributes: item.attributes,
    attachments: Array.isArray(item.attachments) ? item.attachments : [],
    parent: undefined,
  };
}

function withoutLocalConstant(constant: Constants): Constants {
  return {
    id: constant.id,
    code: constant.code ?? constant.label,
    label: constant.label,
    icon: constant.icon ?? '',
    children: [],
    sortOrder: constant.sortOrder ?? 0,
    group: constant.group ?? '',
    parentId: constant.parentId ?? null,
    description: constant.description ?? '',
    dataType: constant.dataType ?? null,
    parent: undefined,
  };
}

export function intentReferences(intent: OutboxIntent): number[] {
  const refs = new Set<number>();
  if (intent.tempId !== undefined) refs.add(intent.tempId);
  switch (intent.kind) {
    case 'item.create': {
      const payload = intent.payload as ItemCreatePayload;
      if (typeof payload.item.parentId === 'number' && payload.item.parentId < 0) {
        refs.add(payload.item.parentId);
      }
      break;
    }
    case 'item.update': {
      const payload = intent.payload as ItemUpdatePayload;
      refs.add(payload.id);
      if (typeof payload.item.id === 'number') refs.add(payload.item.id);
      if (typeof payload.item.parentId === 'number' && payload.item.parentId < 0) {
        refs.add(payload.item.parentId);
      }
      break;
    }
    case 'item.delete':
    case 'item.activate': {
      const payload = intent.payload as ItemIdPayload;
      refs.add(payload.id);
      break;
    }
    case 'item.moveChildren': {
      const payload = intent.payload as MoveChildrenPayload;
      refs.add(payload.parentId);
      for (const id of payload.ids) refs.add(id);
      break;
    }
    case 'item.detachChild': {
      const payload = intent.payload as DetachChildPayload;
      refs.add(payload.parentId);
      refs.add(payload.childId);
      break;
    }
    case 'constant.create': {
      const payload = intent.payload as ConstantCreatePayload;
      if (typeof payload.constant.parentId === 'number' && payload.constant.parentId < 0) {
        refs.add(payload.constant.parentId);
      }
      break;
    }
  }
  return [...refs];
}

export async function refreshQueueFromDb(): Promise<void> {
  try {
    queue.value = await outboxAll();
  } catch {
    queue.value = [];
  }
}

async function allocateTempId(): Promise<number> {
  for (;;) {
    const candidate = await allocateTempCounter();
    const [item, constant] = await Promise.all([itemGet(candidate), constantGet(candidate)]);
    if (!item && !constant) return candidate;
  }
}

async function addIntent(intent: OutboxIntent): Promise<OutboxIntent> {
  const stored = await outboxAdd(intent);
  await refreshQueueFromDb();
  return stored;
}

function baseIntent(
  kind: IntentKind,
  payload: IntentPayload,
  orgId: string,
  userId: string,
  extra: Partial<OutboxIntent> = {},
): OutboxIntent {
  return {
    id: newIntentId(),
    orgId,
    userId,
    createdAt: new Date().toISOString(),
    kind,
    payload,
    status: 'pending',
    ...extra,
  };
}

function maxOrder(records: { order?: number | undefined }[]): number {
  return records.reduce((highest, record) => Math.max(highest, record.order ?? 0), 0) + 1;
}

export async function queueItemCreate(input: Item, intentId?: string): Promise<Item> {
  const session = assertCanQueue('item.create');
  const tempId = await allocateTempId();
  const body = { ...withoutLocalFields(input), id: 0, attachments: [] };
  const records = (await itemsAll()).filter((row) => row.orgId === session.orgId);
  const cached: CachedItem = {
    id: tempId,
    orgId: session.orgId,
    label: body.label ?? '',
    icon: body.icon ?? '',
    parentId: body.parentId ?? null,
    attributes: body.attributes ?? null,
    attachments: [],
    attachmentCount: 0,
    updatedAt: null,
    pending: true,
    order: maxOrder(records),
  };
  await addIntent(
    baseIntent(
      'item.create',
      { item: body },
      session.orgId,
      session.userId,
      intentId ? { tempId, id: intentId } : { tempId },
    ),
  );
  await itemPut(cached);
  return {
    ...body,
    id: tempId,
    attachments: [],
    updatedAt: null,
    pending: true,
  };
}

export async function queueItemUpdate(id: number, input: Item): Promise<Item> {
  const session = assertCanQueue('item.update');
  const found = await itemGet(id);
  const existing = found && found.orgId === session.orgId ? found : undefined;
  const body = { ...withoutLocalFields(input), id };
  const records = (await itemsAll()).filter((row) => row.orgId === session.orgId);
  const nextParentId = body.parentId ?? existing?.parentId ?? null;
  if (nextParentId !== (existing?.parentId ?? null)) {
    assertParentAllowed(records, id, nextParentId);
  }
  const updated: CachedItem = existing
    ? {
        ...existing,
        label: body.label,
        icon: body.icon ?? '',
        parentId: nextParentId,
        attributes: body.attributes ?? existing.attributes,
        pending: true,
      }
    : {
        id,
        orgId: session.orgId,
        label: body.label,
        icon: body.icon ?? '',
        parentId: body.parentId ?? null,
        attributes: body.attributes ?? null,
        attachments: [],
        attachmentCount: 0,
        updatedAt: null,
        pending: true,
        order: maxOrder(records),
      };
  const expectedUpdatedAt =
    id > 0 && typeof existing?.updatedAt === 'string' && existing.updatedAt.length > 0
      ? existing.updatedAt
      : undefined;
  await addIntent(
    baseIntent('item.update', { id, item: body }, session.orgId, session.userId, {
      expectedUpdatedAt,
      previous: existing ?? null,
    }),
  );
  await itemPut(updated);
  return {
    ...body,
    id,
    attachments: updated.attachments ?? [],
    updatedAt: updated.updatedAt ?? null,
    pending: true,
  };
}

export async function queueItemDelete(id: number): Promise<void> {
  const session = assertCanQueue('item.delete');
  if (id < 0) {
    await cancelTempEntity(id, session.orgId);
    await recomputePendingFlags();
    await refreshQueueFromDb();
    return;
  }
  const existing = await itemGetInOrg(id, session.orgId);
  const expectedUpdatedAt =
    typeof existing?.updatedAt === 'string' && existing.updatedAt.length > 0
      ? existing.updatedAt
      : undefined;
  await addIntent(
    baseIntent('item.delete', { id }, session.orgId, session.userId, {
      expectedUpdatedAt,
      previous: existing ?? null,
    }),
  );
  await itemDelete(id);
}

export async function queueMoveChildren(
  parentId: number,
  ids: number[],
): Promise<{ moved: number }> {
  const session = assertCanQueue('item.moveChildren');
  const all = (await itemsAll()).filter((row) => row.orgId === session.orgId);
  for (const childId of ids) assertParentAllowed(all, childId, parentId);
  const parent = all.find((row) => row.id === parentId);
  const expectedUpdatedAt =
    parentId > 0 && typeof parent?.updatedAt === 'string' && parent.updatedAt.length > 0
      ? parent.updatedAt
      : undefined;
  const previous: { id: number; parentId: number | null }[] = [];
  for (const childId of ids) {
    const child = all.find((row) => row.id === childId);
    if (!child) continue;
    previous.push({ id: childId, parentId: child.parentId ?? null });
    await itemPut({ ...child, parentId, updatedAt: undefined, pending: true });
  }
  if (parent) await itemPut({ ...parent, pending: true });
  await addIntent(
    baseIntent('item.moveChildren', { parentId, ids: [...ids] }, session.orgId, session.userId, {
      expectedUpdatedAt,
      previous,
    }),
  );
  return { moved: ids.length };
}

export async function queueDetachChild(parentId: number, childId: number): Promise<void> {
  const session = assertCanQueue('item.detachChild');
  const all = (await itemsAll()).filter((row) => row.orgId === session.orgId);
  const parent = all.find((row) => row.id === parentId);
  const child = all.find((row) => row.id === childId);
  const expectedUpdatedAt =
    parentId > 0 && typeof parent?.updatedAt === 'string' && parent.updatedAt.length > 0
      ? parent.updatedAt
      : undefined;
  if (child) await itemPut({ ...child, parentId: null, updatedAt: undefined, pending: true });
  if (parent) await itemPut({ ...parent, pending: true });
  await addIntent(
    baseIntent('item.detachChild', { parentId, childId }, session.orgId, session.userId, {
      expectedUpdatedAt,
      previous: child ? { id: childId, parentId: child.parentId ?? null } : null,
    }),
  );
}

export async function queueConstantCreate(input: Constants, intentId?: string): Promise<Constants> {
  const session = assertCanQueue('constant.create');
  const tempId = await allocateTempId();
  const body = { ...withoutLocalConstant(input), id: 0 };
  const records = (await constantsAll()).filter((row) => row.orgId === session.orgId);
  const cached: CachedConstant = {
    id: tempId,
    orgId: session.orgId,
    code: body.code ?? body.label,
    label: body.label ?? '',
    icon: body.icon ?? '',
    group: body.group ?? '',
    sortOrder: body.sortOrder ?? 0,
    parentId: body.parentId ?? null,
    description: body.description ?? '',
    dataType: body.dataType ?? null,
    updatedAt: null,
    pending: true,
    order: maxOrder(records),
  };
  await addIntent(
    baseIntent(
      'constant.create',
      { constant: body },
      session.orgId,
      session.userId,
      intentId ? { tempId, id: intentId } : { tempId },
    ),
  );
  await constantPut(cached);
  return {
    ...body,
    id: tempId,
    code: body.code ?? body.label,
    updatedAt: null,
    pending: true,
    children: [],
  };
}

export async function recomputePendingFlags(): Promise<void> {
  const intents = await outboxAll();
  const referenced = new Set<string>();
  for (const intent of intents) {
    for (const id of intentReferences(intent)) referenced.add(`${intent.orgId}:${id}`);
  }
  for (const record of await itemsAll()) {
    const pending = referenced.has(`${record.orgId}:${record.id}`);
    if ((record.pending === true) !== pending) await itemPut({ ...record, pending });
  }
  for (const record of await constantsAll()) {
    const pending = referenced.has(`${record.orgId}:${record.id}`);
    if ((record.pending === true) !== pending) await constantPut({ ...record, pending });
  }
}

async function cancelTempEntity(tempId: number, orgId: string): Promise<void> {
  const pendingTempIds: number[] = [tempId];
  const processed = new Set<number>();
  while (pendingTempIds.length > 0) {
    const current = pendingTempIds.shift();
    if (current === undefined || processed.has(current)) continue;
    processed.add(current);
    const intents = await outboxAll();
    for (const intent of intents) {
      const ownTemp = intent.tempId;
      const references = intentReferences(intent);
      if (ownTemp === current) {
        await outboxDelete(intent.id);
      } else if (references.includes(current)) {
        await outboxDelete(intent.id);
        if (
          ownTemp !== undefined &&
          ownTemp !== current &&
          (intent.kind === 'item.create' || intent.kind === 'constant.create')
        ) {
          pendingTempIds.push(ownTemp);
        }
      }
    }
    if (await itemGetInOrg(current, orgId)) await itemDelete(current);
    if (await constantGetInOrg(current, orgId)) await constantDelete(current);
  }
}

export async function discardIntent(intentId: string): Promise<void> {
  const intent = await outboxGet(intentId);
  if (!intent) return;
  if (intent.kind === 'item.create' || intent.kind === 'constant.create') {
    if (intent.tempId !== undefined) await cancelTempEntity(intent.tempId, intent.orgId);
    await recomputePendingFlags();
    await refreshQueueFromDb();
    return;
  }
  if (intent.kind === 'item.update') {
    const payload = intent.payload as ItemUpdatePayload;
    if (intent.previous) await itemPut(intent.previous as CachedItem);
    else await itemDelete(payload.id);
  } else if (intent.kind === 'item.delete') {
    if (intent.previous) await itemPut(intent.previous as CachedItem);
  } else if (intent.kind === 'item.moveChildren') {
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
  await outboxDelete(intentId);
  await recomputePendingFlags();
  await refreshQueueFromDb();
}

export async function retryIntent(intentId: string): Promise<void> {
  const intent = await outboxGet(intentId);
  if (!intent) return;
  await outboxPut({ ...intent, status: 'pending', error: undefined });
  await refreshQueueFromDb();
}

export async function clearQueue(): Promise<void> {
  const session = currentSession();
  const intents = await outboxAll();
  const target = intents
    .filter(
      (intent) => !session || (intent.orgId === session.orgId && intent.userId === session.userId),
    )
    .toSorted((left, right) => (right.seq ?? 0) - (left.seq ?? 0));
  for (const intent of target) await discardIntent(intent.id);
  await refreshQueueFromDb();
}

export function intentActionLabel(kind: IntentKind): string {
  switch (kind) {
    case 'item.create':
      return 'Crear ítem';
    case 'item.update':
      return 'Editar ítem';
    case 'item.delete':
      return 'Eliminar ítem';
    case 'item.moveChildren':
      return 'Mover ítems';
    case 'item.detachChild':
      return 'Quitar ítem del conjunto';
    case 'item.activate':
      return 'Restaurar ítem';
    case 'constant.create':
      return 'Crear constante';
  }
}

export function intentSubject(intent: OutboxIntent): string {
  const previous = intent.previous as Partial<CachedItem> | null | undefined;
  switch (intent.kind) {
    case 'item.create': {
      const payload = intent.payload as ItemCreatePayload;
      return payload.item.label || 'Ítem nuevo';
    }
    case 'item.update': {
      const payload = intent.payload as ItemUpdatePayload;
      return payload.item.label || previous?.label || `Ítem #${payload.id}`;
    }
    case 'item.delete': {
      const payload = intent.payload as ItemIdPayload;
      return previous?.label || `Ítem #${payload.id}`;
    }
    case 'item.moveChildren': {
      const payload = intent.payload as MoveChildrenPayload;
      return `${payload.ids.length} ${payload.ids.length === 1 ? 'ítem' : 'ítems'} en #${payload.parentId}`;
    }
    case 'item.detachChild': {
      const payload = intent.payload as DetachChildPayload;
      return `Ítem #${payload.childId}`;
    }
    case 'item.activate': {
      const payload = intent.payload as ItemIdPayload;
      return `Ítem #${payload.id}`;
    }
    case 'constant.create': {
      const payload = intent.payload as ConstantCreatePayload;
      return payload.constant.label || 'Constante nueva';
    }
  }
}

export function localItemOfIntent(intent: OutboxIntent): Partial<Item> | null {
  switch (intent.kind) {
    case 'item.create':
      return (intent.payload as ItemCreatePayload).item;
    case 'item.update':
      return (intent.payload as ItemUpdatePayload).item;
    default:
      return null;
  }
}

import { api } from '../services/api';
import type { Attachment } from '../services/attachment';
import type { Constants, ConstantsReponse } from '../services/constants';
import type { Item, ItemReponse } from '../services/items';
import { currentSession, requireSession } from './context';
import {
  constantDelete,
  constantGet,
  constantGetInOrg,
  constantPut,
  constantsAll,
  constantsReplace,
  getMeta,
  itemDelete,
  itemGet,
  itemGetInOrg,
  itemPut,
  itemsAll,
  itemsReplace,
  updateMeta,
} from './db';
import { markServerReachable, snapshotAt } from './state';
import type { CachedConstant, CachedItem } from './types';

export class OfflineDataError extends Error {
  constructor(message = 'Sin conexión y sin datos cargados: conectate una vez.') {
    super(message);
    this.name = 'OfflineDataError';
  }
}

function textOrNull(value: unknown): string | null | undefined {
  if (typeof value === 'string') return value;
  if (value === null) return null;
  return undefined;
}

export interface AttachmentCarrier {
  attachments?: Attachment[] | undefined;
  attachmentCount?: number | undefined;
}

export function mergeAttachments(
  incoming: Attachment[] | undefined,
  incomingCount: number | undefined,
  existing: AttachmentCarrier | undefined,
): { attachments: Attachment[] | undefined; attachmentCount: number | undefined } {
  const existingList = existing?.attachments;
  const keepExisting =
    (incoming === undefined || incoming.length === 0) && (existingList?.length ?? 0) > 0;
  const attachments = keepExisting ? existingList : (incoming ?? existingList);
  const incomingTotal = incomingCount ?? (incoming ? incoming.length : undefined);
  const attachmentCount = keepExisting
    ? (existing?.attachmentCount ?? existingList?.length ?? 0)
    : (incomingTotal ?? attachments?.length ?? existing?.attachmentCount);
  return { attachments, attachmentCount };
}

export async function clearSessionSnapshot(): Promise<void> {
  await itemsReplace([]);
  await constantsReplace([]);
  await updateMeta({
    orgId: undefined,
    userId: undefined,
    role: undefined,
    email: undefined,
    snapshotAt: null,
  });
  snapshotAt.value = null;
}

function collectTreeNodes(nodes: Item[], acc: Map<number, Item> = new Map()): Map<number, Item> {
  for (const node of nodes) {
    acc.set(node.id, node);
    collectTreeNodes(node.children ?? [], acc);
  }
  return acc;
}

function toCachedItem(
  raw: Item,
  orgId: string,
  order: number,
  treeNode: Item | undefined,
  existing: CachedItem | undefined,
): CachedItem {
  const incoming = Array.isArray(raw.attachments)
    ? raw.attachments
    : Array.isArray(treeNode?.attachments)
      ? treeNode.attachments
      : undefined;
  const merged = mergeAttachments(
    incoming,
    treeNode?.attachmentCount ?? raw.attachmentCount,
    existing,
  );
  return {
    id: raw.id,
    orgId,
    label: raw.label ?? '',
    icon: raw.icon ?? treeNode?.icon ?? '',
    parentId: raw.parentId ?? treeNode?.parentId ?? null,
    attributes: raw.attributes ?? treeNode?.attributes ?? null,
    attachments: merged.attachments,
    attachmentCount: merged.attachmentCount ?? 0,
    updatedAt:
      textOrNull(raw.updatedAt) ?? textOrNull(treeNode?.updatedAt) ?? existing?.updatedAt ?? null,
    pending: false,
    order,
  };
}

export async function saveItemsSnapshot(response: ItemReponse): Promise<void> {
  const session = currentSession();
  const orgId = session?.orgId ?? 'default';
  const treeMap = collectTreeNodes(response?.tree ?? []);
  const existing = await itemsAll();
  const existingById = new Map(
    existing.filter((row) => row.orgId === orgId).map((row) => [row.id, row]),
  );
  const preserved = existing.filter(
    (row) => row.orgId === orgId && (row.pending === true || row.id < 0),
  );
  const preservedIds = new Set(preserved.map((row) => row.id));

  const source: Item[] = [];
  if (Array.isArray(response?.panels) && response.panels.length > 0) {
    source.push(...response.panels);
  } else if (Array.isArray(response?.tree)) {
    const walk = (nodes: Item[]) => {
      for (const node of nodes) {
        source.push(node);
        walk(node.children ?? []);
      }
    };
    walk(response.tree);
  }

  const seen = new Set<number>();
  const fresh: CachedItem[] = [];
  source.forEach((raw, index) => {
    if (seen.has(raw.id) || preservedIds.has(raw.id)) return;
    seen.add(raw.id);
    fresh.push(toCachedItem(raw, orgId, index, treeMap.get(raw.id), existingById.get(raw.id)));
  });

  const preservedOrdered = preserved.map((row, index) => ({
    ...row,
    order: fresh.length + index,
  }));

  await itemsReplace([...fresh, ...preservedOrdered]);
  const now = new Date().toISOString();
  await updateMeta({
    orgId,
    userId: session?.userId,
    role: session?.roles[0],
    email: session?.email,
    snapshotAt: now,
  });
  snapshotAt.value = now;
}

function collectConstantTree(
  nodes: Constants[],
  acc: Map<number, Constants> = new Map(),
): Map<number, Constants> {
  for (const node of nodes) {
    acc.set(node.id, node);
    collectConstantTree(node.children ?? [], acc);
  }
  return acc;
}

function toCachedConstant(
  raw: Constants,
  orgId: string,
  order: number,
  treeNode: Constants | undefined,
  existing: CachedConstant | undefined,
): CachedConstant {
  const code = raw.code ?? treeNode?.code ?? existing?.code ?? raw.label;
  return {
    id: raw.id,
    orgId,
    code,
    label: raw.label ?? '',
    icon: raw.icon ?? treeNode?.icon ?? '',
    group: raw.group ?? treeNode?.group ?? existing?.group ?? '',
    sortOrder: raw.sortOrder ?? treeNode?.sortOrder ?? existing?.sortOrder ?? 0,
    parentId: raw.parentId ?? treeNode?.parentId ?? null,
    description: raw.description ?? treeNode?.description ?? existing?.description ?? '',
    dataType: raw.dataType ?? treeNode?.dataType ?? existing?.dataType ?? null,
    updatedAt:
      textOrNull(raw.updatedAt) ?? textOrNull(treeNode?.updatedAt) ?? existing?.updatedAt ?? null,
    pending: false,
    order,
  };
}

export async function saveConstantsSnapshot(response: ConstantsReponse): Promise<void> {
  const session = currentSession();
  const orgId = session?.orgId ?? 'default';
  const treeMap = collectConstantTree(response?.tree ?? []);
  const existing = await constantsAll();
  const existingById = new Map(
    existing.filter((row) => row.orgId === orgId).map((row) => [row.id, row]),
  );
  const preserved = existing.filter(
    (row) => row.orgId === orgId && (row.pending === true || row.id < 0),
  );
  const preservedIds = new Set(preserved.map((row) => row.id));

  const source: Constants[] = [];
  if (Array.isArray(response?.panels) && response.panels.length > 0) {
    source.push(...response.panels);
  } else if (Array.isArray(response?.tree)) {
    const walk = (nodes: Constants[]) => {
      for (const node of nodes) {
        source.push(node);
        walk(node.children ?? []);
      }
    };
    walk(response.tree);
  }

  const seen = new Set<number>();
  const fresh: CachedConstant[] = [];
  source.forEach((raw, index) => {
    if (seen.has(raw.id) || preservedIds.has(raw.id)) return;
    seen.add(raw.id);
    fresh.push(toCachedConstant(raw, orgId, index, treeMap.get(raw.id), existingById.get(raw.id)));
  });

  const preservedOrdered = preserved.map((row, index) => ({
    ...row,
    order: fresh.length + index,
  }));

  await constantsReplace([...fresh, ...preservedOrdered]);
  const now = new Date().toISOString();
  await updateMeta({
    orgId,
    userId: session?.userId,
    role: session?.roles[0],
    email: session?.email,
    snapshotAt: now,
  });
  snapshotAt.value = now;
}

export async function refreshSnapshot(): Promise<{ snapshotAt: string }> {
  const session = requireSession();
  const [items, constants] = await Promise.all([
    api.get<ItemReponse>('/item'),
    api.get<ConstantsReponse>('/constants'),
  ]);
  markServerReachable();
  await saveItemsSnapshot(items);
  await saveConstantsSnapshot(constants);
  const now = new Date().toISOString();
  await updateMeta({
    orgId: session.orgId,
    userId: session.userId,
    role: session.roles[0],
    email: session.email,
    snapshotAt: now,
  });
  snapshotAt.value = now;
  return { snapshotAt: now };
}

async function snapshotReady(): Promise<{ orgId: string }> {
  const session = currentSession();
  const meta = await getMeta();
  const mismatch =
    meta !== undefined &&
    (!session || meta.orgId !== session.orgId || meta.userId !== session.userId);
  if (mismatch) await clearSessionSnapshot();
  if (!meta?.snapshotAt || !session || mismatch) throw new OfflineDataError();
  return { orgId: session.orgId };
}

function itemFromCached(record: CachedItem): Item {
  return {
    id: record.id,
    label: record.label,
    icon: record.icon ?? '',
    children: [],
    parentId: record.parentId ?? null,
    attributes: record.attributes ?? undefined,
    attachments: record.attachments ?? [],
    attachmentCount:
      record.attachmentCount ?? (record.attachments ? record.attachments.length : undefined),
    updatedAt: record.updatedAt ?? null,
    pending: record.pending === true,
    parent: undefined,
  };
}

export async function readItemsFromCache(): Promise<ItemReponse> {
  const { orgId } = await snapshotReady();
  const records = (await itemsAll())
    .filter((row) => row.orgId === orgId)
    .toSorted((left, right) => (left.order ?? 0) - (right.order ?? 0) || left.id - right.id);
  if (records.length === 0) {
    const meta = await getMeta();
    if (!meta?.snapshotAt) throw new OfflineDataError();
  }

  const nodes = new Map<number, Item>();
  for (const record of records) nodes.set(record.id, itemFromCached(record));

  const roots: Item[] = [];
  const links = new Map<number, Item>();
  for (const record of records) {
    const node = nodes.get(record.id)!;
    const parent = record.parentId == null ? undefined : nodes.get(record.parentId);
    if (parent && parent.id !== node.id) {
      parent.children.push(node);
      links.set(node.id, parent);
    } else {
      roots.push(node);
    }
  }

  const reachable = new Set<number>();
  const visit = (list: Item[]): void => {
    for (const item of list) {
      if (reachable.has(item.id)) continue;
      reachable.add(item.id);
      visit(item.children);
    }
  };
  visit(roots);
  for (const record of records) {
    if (reachable.has(record.id)) continue;
    const node = nodes.get(record.id)!;
    const parent = links.get(record.id);
    if (parent) {
      const index = parent.children.indexOf(node);
      if (index >= 0) parent.children.splice(index, 1);
    }
    roots.push(node);
    visit([node]);
  }

  const panels = records.map((record): Item => {
    const node = itemFromCached(record);
    return { ...node, children: [], parent: undefined };
  });

  return { tree: roots, panels };
}

export async function readItemFromCache(id: number): Promise<Item | undefined> {
  const { orgId } = await snapshotReady();
  const records = await itemsAll();
  const record = records.find((row) => row.id === id && row.orgId === orgId);
  if (!record) return undefined;
  const response = await readItemsFromCache();
  const found = response.panels.find((node) => node.id === id);
  if (found) return found;
  const node = itemFromCached(record);
  return node;
}

export async function readCachedAttachments(itemId: number): Promise<Attachment[] | undefined> {
  let orgId: string;
  try {
    ({ orgId } = await snapshotReady());
  } catch {
    return undefined;
  }
  const record = await itemGetInOrg(itemId, orgId);
  if (!record || !Array.isArray(record.attachments)) return undefined;
  return record.attachments;
}

export async function updateCachedItemAttachments(
  itemId: number,
  attachments: Attachment[],
): Promise<void> {
  const session = currentSession();
  if (!session) return;
  const record = await itemGetInOrg(itemId, session.orgId);
  if (!record) return;
  await itemPut({ ...record, attachments, attachmentCount: attachments.length });
}

function constantFromCached(record: CachedConstant): Constants {
  return {
    id: record.id,
    code: record.code ?? record.label,
    label: record.label,
    icon: record.icon ?? '',
    children: [],
    sortOrder: record.sortOrder ?? 0,
    group: record.group ?? '',
    parentId: record.parentId ?? null,
    description: record.description ?? '',
    dataType: record.dataType ?? null,
    updatedAt: record.updatedAt ?? null,
    pending: record.pending === true,
    parent: undefined,
  };
}

export async function readConstantsFromCache(): Promise<ConstantsReponse> {
  const { orgId } = await snapshotReady();
  const records = (await constantsAll())
    .filter((row) => row.orgId === orgId)
    .toSorted((left, right) => (left.order ?? 0) - (right.order ?? 0) || left.id - right.id);

  const nodes = new Map<number, Constants>();
  for (const record of records) nodes.set(record.id, constantFromCached(record));

  const roots: Constants[] = [];
  for (const record of records) {
    const node = nodes.get(record.id)!;
    const parent = record.parentId == null ? undefined : nodes.get(record.parentId);
    if (parent) parent.children.push(node);
    else roots.push(node);
  }

  const panels = records.map((record): Constants => {
    const node = constantFromCached(record);
    return { ...node, children: [], parent: undefined };
  });

  return { tree: roots, panels };
}

export async function readConstantsByGroupFromCache(group: string): Promise<Constants[]> {
  const { orgId } = await snapshotReady();
  const records = (await constantsAll())
    .filter((row) => row.orgId === orgId && row.group === group && row.parentId != null)
    .toSorted((left, right) => (left.order ?? 0) - (right.order ?? 0));
  const rows = records.map(constantFromCached);
  if (rows.every((row) => (row.sortOrder ?? 0) === 0)) {
    return rows.toSorted((left, right) => left.label.localeCompare(right.label));
  }
  return rows.toSorted((left, right) => (left.sortOrder ?? 0) - (right.sortOrder ?? 0));
}

export async function loadOfflineMeta(): Promise<void> {
  const meta = await getMeta();
  const session = currentSession();
  const matches =
    meta !== undefined &&
    session !== null &&
    meta.orgId === session.orgId &&
    meta.userId === session.userId;
  snapshotAt.value = matches ? (meta?.snapshotAt ?? null) : null;
}

export async function cacheServerItem(item: Item): Promise<void> {
  const session = currentSession();
  const orgId = session?.orgId ?? 'default';
  const existing = await itemGetInOrg(item.id, orgId);
  const records = await itemsAll();
  const nextOrder = existing?.order ?? maxItemOrder(records);
  await itemPut({
    id: item.id,
    orgId,
    label: item.label ?? '',
    icon: item.icon ?? '',
    parentId: item.parentId ?? null,
    attributes: item.attributes ?? null,
    attachments: Array.isArray(item.attachments) ? item.attachments : existing?.attachments,
    attachmentCount:
      item.attachmentCount ??
      (Array.isArray(item.attachments)
        ? item.attachments.length
        : (existing?.attachmentCount ?? 0)),
    updatedAt:
      typeof item.updatedAt === 'string'
        ? item.updatedAt
        : item.updatedAt === null
          ? null
          : (existing?.updatedAt ?? null),
    pending: existing?.pending ?? false,
    order: nextOrder,
  });
}

function maxItemOrder(records: CachedItem[]): number {
  return records.reduce((highest, record) => Math.max(highest, record.order ?? 0), 0) + 1;
}

function maxConstantOrder(records: CachedConstant[]): number {
  return records.reduce((highest, record) => Math.max(highest, record.order ?? 0), 0) + 1;
}

export async function cacheServerConstant(constant: Constants): Promise<void> {
  const session = currentSession();
  const orgId = session?.orgId ?? 'default';
  const existing = await constantGetInOrg(constant.id, orgId);
  const records = await constantsAll();
  const nextOrder = existing?.order ?? maxConstantOrder(records);
  await constantPut({
    id: constant.id,
    orgId,
    code: constant.code ?? constant.label,
    label: constant.label ?? '',
    icon: constant.icon ?? '',
    group: constant.group ?? '',
    sortOrder: constant.sortOrder ?? 0,
    parentId: constant.parentId ?? null,
    description: constant.description ?? '',
    dataType: constant.dataType ?? null,
    updatedAt:
      typeof constant.updatedAt === 'string'
        ? constant.updatedAt
        : constant.updatedAt === null
          ? null
          : (existing?.updatedAt ?? null),
    pending: existing?.pending ?? false,
    order: nextOrder,
  });
}

export async function patchCachedItem(id: number, patch: Partial<CachedItem>): Promise<void> {
  const orgId = currentSession()?.orgId;
  const record = await itemGet(id);
  if (!record || (orgId !== undefined && record.orgId !== orgId)) return;
  await itemPut({ ...record, ...patch });
}

export async function patchCachedItemsParent(
  ids: number[],
  parentId: number | null,
): Promise<void> {
  const orgId = currentSession()?.orgId;
  const records = await itemsAll();
  const wanted = new Set(ids);
  for (const record of records) {
    if (orgId !== undefined && record.orgId !== orgId) continue;
    if (wanted.has(record.id)) await itemPut({ ...record, parentId, updatedAt: undefined });
  }
}

export async function removeCachedItem(id: number): Promise<void> {
  const orgId = currentSession()?.orgId;
  const record = await itemGet(id);
  if (record && (orgId === undefined || record.orgId === orgId)) await itemDelete(id);
}

export async function removeCachedConstant(id: number): Promise<void> {
  const orgId = currentSession()?.orgId;
  const record = await constantGet(id);
  if (record && (orgId === undefined || record.orgId === orgId)) await constantDelete(id);
}

import { api, isNetworkError } from './api';
import type { Attachment } from './attachment';
import {
  OfflineDataError,
  cacheServerItem,
  isBrowserOnline,
  markServerReachable,
  markServerUnreachable,
  newIntentId,
  patchCachedItem,
  patchCachedItemsParent,
  queueDetachChild,
  queueItemCreate,
  queueItemDelete,
  queueItemUpdate,
  queueMoveChildren,
  readItemFromCache,
  readItemsFromCache,
  removeCachedItem,
  saveItemsSnapshot,
} from '../offline';

export interface Item {
  id: number;
  label: string;
  icon: string;
  children: Item[];
  parentId?: number | null | undefined;
  attributes?: string | undefined;
  parent?: Item | undefined;
  attachments?: Attachment[] | undefined;
  attachmentCount?: number | undefined;
  updatedAt?: string | null | undefined;
  pending?: boolean | undefined;
}

export interface ItemReponse {
  tree: Item[];
  panels: Item[];
}

export interface Attributes {
  code: string;
  value: string;
}

export interface FlattenedItem {
  id: number;
  label: string;
  hierarchicalLabel: string;
  depth: number;
  originalItem: Item;
}

export interface MoveChildrenResult {
  moved: number;
}

async function cacheSafely(action: () => Promise<void>): Promise<void> {
  try {
    await action();
  } catch {
    return;
  }
}

export const itemsService = {
  async getAll(): Promise<ItemReponse> {
    if (!isBrowserOnline()) {
      markServerUnreachable();
      return readItemsFromCache();
    }
    try {
      const response = await api.get<ItemReponse>('/item');
      markServerReachable();
      await cacheSafely(() => saveItemsSnapshot(response));
      return response;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return readItemsFromCache();
      }
      throw error;
    }
  },

  async getById(id: number): Promise<Item> {
    if (id < 0 || !isBrowserOnline()) {
      markServerUnreachable();
      const cached = await readItemFromCache(id);
      if (!cached) throw new OfflineDataError();
      return cached;
    }
    try {
      const item = await api.get<Item>(`/item/${id}`);
      markServerReachable();
      await cacheSafely(() => cacheServerItem(item));
      return item;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        const cached = await readItemFromCache(id);
        if (cached) return cached;
        throw new OfflineDataError();
      }
      throw error;
    }
  },

  async create(item: Item): Promise<Item> {
    if (!isBrowserOnline() || (item.parentId ?? 0) < 0) return queueItemCreate(item);
    const intentId = newIntentId();
    try {
      const created = await api.post<Item>('/item', item, {
        headers: { 'Idempotency-Key': intentId },
      });
      markServerReachable();
      await cacheSafely(() => cacheServerItem(created));
      return created;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueItemCreate(item, intentId);
      }
      throw error;
    }
  },

  async update(id: number, item: Item): Promise<Item> {
    if (id < 0 || !isBrowserOnline()) return queueItemUpdate(id, item);
    try {
      const updated = await api.put<Item | undefined>(`/item/${id}`, item);
      markServerReachable();
      if (updated && typeof updated.id === 'number') {
        await cacheSafely(() => cacheServerItem(updated));
      } else {
        await cacheSafely(() =>
          patchCachedItem(id, {
            label: item.label,
            icon: item.icon ?? '',
            parentId: item.parentId ?? null,
            attributes: item.attributes ?? null,
            updatedAt: undefined,
          }),
        );
      }
      return updated as Item;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueItemUpdate(id, item);
      }
      throw error;
    }
  },

  async delete(id: number): Promise<void> {
    if (id < 0 || !isBrowserOnline()) return queueItemDelete(id);
    try {
      await api.delete<void>(`/item/${id}`);
      markServerReachable();
      await cacheSafely(() => removeCachedItem(id));
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueItemDelete(id);
      }
      throw error;
    }
  },

  async attachChildren(parentId: number, ids: number[]): Promise<MoveChildrenResult> {
    if (!isBrowserOnline() || parentId < 0 || ids.some((id) => id < 0)) {
      return queueMoveChildren(parentId, ids);
    }
    try {
      const result = await api.post<MoveChildrenResult>(`/item/${parentId}/children`, { ids });
      markServerReachable();
      await cacheSafely(() => patchCachedItemsParent(ids, parentId));
      return result;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueMoveChildren(parentId, ids);
      }
      throw error;
    }
  },

  async detachChild(parentId: number, childId: number): Promise<void> {
    if (parentId < 0 || childId < 0 || !isBrowserOnline()) {
      return queueDetachChild(parentId, childId);
    }
    try {
      await api.delete<void>(`/item/${parentId}/children/${childId}`);
      markServerReachable();
      await cacheSafely(() => patchCachedItemsParent([childId], null));
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueDetachChild(parentId, childId);
      }
      throw error;
    }
  },

  findItem(nodes: Item[], id: number): Item | undefined {
    for (const node of nodes) {
      if (node.id === id) return node;
      const found = itemsService.findItem(node.children ?? [], id);
      if (found) return found;
    }
    return undefined;
  },

  rootCandidates(tree: Item[], setId: number): Item[] {
    return tree.filter((node) => node.id !== setId);
  },

  flattenItems(items: Item[], parentPath: string = '', depth: number = 0): FlattenedItem[] {
    const result: FlattenedItem[] = [];

    const sortedItems = items.toSorted((a, b) => a.label.localeCompare(b.label));

    for (const constant of sortedItems) {
      const hierarchicalLabel = parentPath ? `${parentPath}/${constant.label}` : constant.label;

      result.push({
        id: constant.id,
        label: constant.label,
        hierarchicalLabel,
        depth,
        originalItem: constant,
      });

      if (constant.children && constant.children.length > 0) {
        const childResults = itemsService.flattenItems(
          constant.children,
          hierarchicalLabel,
          depth + 1,
        );
        result.push(...childResults);
      }
    }

    return result;
  },
};

import { api } from './api';
import type { Attachment } from './attachment';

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

export const itemsService = {
  getAll(): Promise<ItemReponse> {
    return api.get<ItemReponse>('/item');
  },

  getById(id: number): Promise<Item> {
    return api.get<Item>(`/item/${id}`);
  },

  create(item: Item): Promise<Item> {
    return api.post<Item>('/item', item);
  },

  update(id: number, item: Item): Promise<Item> {
    return api.put<Item>(`/item/${id}`, item);
  },

  delete(id: number): Promise<void> {
    return api.delete<void>(`/item/${id}`);
  },

  attachChildren(parentId: number, ids: number[]): Promise<MoveChildrenResult> {
    return api.post<MoveChildrenResult>(`/item/${parentId}/children`, { ids });
  },

  detachChild(parentId: number, childId: number): Promise<void> {
    return api.delete<void>(`/item/${parentId}/children/${childId}`);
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

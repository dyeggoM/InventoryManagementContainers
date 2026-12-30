import { api, isNetworkError } from './api';
import {
  OfflineDataError,
  cacheServerConstant,
  isBrowserOnline,
  markServerReachable,
  markServerUnreachable,
  newIntentId,
  queueConstantCreate,
  readConstantsByGroupFromCache,
  readConstantsFromCache,
  removeCachedConstant,
  saveConstantsSnapshot,
} from '../offline';

export interface Constants {
  id: number;
  code?: string | null | undefined;
  label: string;
  icon: string;
  children: Constants[];
  sortOrder: number;
  group?: string | undefined;
  parentId?: number | null | undefined;
  description?: string | undefined;
  dataType?: string | null | undefined;
  updatedAt?: string | null | undefined;
  pending?: boolean | undefined;
  parent?: Constants | undefined;
}

export interface CatalogueEntry {
  code: string;
  label: string;
}

export function codeOf(constant: Constants): string {
  return (constant.code ?? '').trim() || constant.label;
}

export function entryOf(constant: Constants): CatalogueEntry {
  return { code: codeOf(constant), label: constant.label || codeOf(constant) };
}

export interface ConstantsReponse {
  tree: Constants[];
  panels: Constants[];
}

export interface FlattenedConstant {
  id: number;
  label: string;
  hierarchicalLabel: string;
  depth: number;
  originalConstant: Constants;
}

async function cacheSafely(action: () => Promise<void>): Promise<void> {
  try {
    await action();
  } catch {
    return;
  }
}

export const constantsService = {
  async getAll(): Promise<ConstantsReponse> {
    if (!isBrowserOnline()) {
      markServerUnreachable();
      return readConstantsFromCache();
    }
    try {
      const response = await api.get<ConstantsReponse>('/constants');
      markServerReachable();
      await cacheSafely(() => saveConstantsSnapshot(response));
      return response;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return readConstantsFromCache();
      }
      throw error;
    }
  },

  async getById(id: number): Promise<Constants> {
    if (!isBrowserOnline()) {
      markServerUnreachable();
      const response = await readConstantsFromCache();
      const found = response.panels.find((row) => row.id === id);
      if (!found) throw new OfflineDataError();
      return found;
    }
    try {
      const constant = await api.get<Constants>(`/constants/${id}`);
      markServerReachable();
      await cacheSafely(() => cacheServerConstant(constant));
      return constant;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        const response = await readConstantsFromCache();
        const found = response.panels.find((row) => row.id === id);
        if (found) return found;
        throw new OfflineDataError();
      }
      throw error;
    }
  },

  async getByGroup(group: string): Promise<Constants[]> {
    if (!isBrowserOnline()) {
      markServerUnreachable();
      return readConstantsByGroupFromCache(group);
    }
    try {
      const rows = await api.get<Constants[]>(`/constants/group/${group}`);
      markServerReachable();
      return rows;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return readConstantsByGroupFromCache(group);
      }
      throw error;
    }
  },

  async create(constant: Constants): Promise<Constants> {
    if (!isBrowserOnline() || (constant.parentId ?? 0) < 0) return queueConstantCreate(constant);
    const intentId = newIntentId();
    try {
      const created = await api.post<Constants>('/constants', constant, {
        headers: { 'Idempotency-Key': intentId },
      });
      markServerReachable();
      await cacheSafely(() => cacheServerConstant(created));
      return created;
    } catch (error) {
      if (isNetworkError(error)) {
        markServerUnreachable();
        return queueConstantCreate(constant, intentId);
      }
      throw error;
    }
  },

  async update(id: number, constant: Constants): Promise<Constants> {
    const updated = await api.put<Constants>(`/constants/${id}`, constant);
    markServerReachable();
    await cacheSafely(() => cacheServerConstant(updated));
    return updated;
  },

  async delete(id: number): Promise<void> {
    await api.delete<void>(`/constants/${id}`);
    markServerReachable();
    await cacheSafely(() => removeCachedConstant(id));
  },

  flattenConstants(
    constants: Constants[],
    parentPath: string = '',
    depth: number = 0,
  ): FlattenedConstant[] {
    const result: FlattenedConstant[] = [];

    const sortedConstants = constants.toSorted((a, b) => a.sortOrder - b.sortOrder);

    for (const constant of sortedConstants) {
      const hierarchicalLabel = parentPath ? `${parentPath}/${constant.label}` : constant.label;

      result.push({
        id: constant.id,
        label: constant.label,
        hierarchicalLabel,
        depth,
        originalConstant: constant,
      });

      if (constant.children && constant.children.length > 0) {
        const childResults = constantsService.flattenConstants(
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

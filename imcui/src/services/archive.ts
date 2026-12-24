import { api } from './api';
import { asText } from './utilities';

export interface ArchiveEntry {
  archiveId: number;
  itemId: number;
  label: string;
  icon: string;
  parentId: number | null;
  attributes: string | null;
  isActive: boolean;
  createdAt: string | null;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
  deletedAtUtc: string | null;
  deletedById: string | null;
  deletedBy: string | null;
  attachmentsJson: string | null;
  restoredAtUtc: string | null;
  restoredById: string | null;
}

export interface ArchiveQuery {
  page?: number;
  pageSize?: number;
  from?: string | null;
  to?: string | null;
  actor?: string | null;
  label?: string | null;
}

export interface ArchivePage {
  items: ArchiveEntry[];
  page: number;
  pageSize: number;
  total: number | null;
  hasMore?: boolean | undefined;
}

export interface RestoredItem {
  id: number;
  label: string;
  icon?: string;
  parentId?: number | null;
}

export function buildArchiveQuery(query: ArchiveQuery): string {
  const params = new URLSearchParams();
  const assign = (key: string, value: string | number | null | undefined) => {
    if (value === null || value === undefined) return;
    const text = String(value).trim();
    if (text) params.set(key, text);
  };

  assign('page', query.page);
  assign('pageSize', query.pageSize);
  assign('from', query.from);
  assign('to', query.to);
  assign('actor', query.actor);
  assign('label', query.label);

  const text = params.toString();
  return text ? `?${text}` : '';
}

function toEntry(raw: Record<string, unknown>): ArchiveEntry {
  const number = (value: unknown): number =>
    typeof value === 'number' && Number.isFinite(value) ? value : Number(asText(value)) || 0;
  const text = (value: unknown): string | null => {
    const result = asText(value);
    return result ? result : null;
  };

  return {
    archiveId: number(raw.archiveId),
    itemId: number(raw.itemId),
    label: asText(raw.label),
    icon: asText(raw.icon),
    parentId: typeof raw.parentId === 'number' ? raw.parentId : null,
    attributes: text(raw.attributes),
    isActive: raw.isActive === true,
    createdAt: text(raw.createdAt),
    createdBy: text(raw.createdBy),
    updatedAt: text(raw.updatedAt),
    updatedBy: text(raw.updatedBy),
    deletedAtUtc: text(raw.deletedAtUtc),
    deletedById: text(raw.deletedById),
    deletedBy: text(raw.deletedBy),
    attachmentsJson: text(raw.attachmentsJson),
    restoredAtUtc: text(raw.restoredAtUtc),
    restoredById: text(raw.restoredById),
  };
}

export const archiveService = {
  async list(query: ArchiveQuery = {}): Promise<ArchivePage> {
    const page = query.page ?? 1;
    const pageSize = query.pageSize ?? 25;
    const response = await api.get<ArchivePage>(
      `/item/archive${buildArchiveQuery({ ...query, page, pageSize })}`,
    );
    const items = (response?.items ?? []).map((row) =>
      toEntry(row as unknown as Record<string, unknown>),
    );
    return {
      items,
      page: response?.page ?? page,
      pageSize: response?.pageSize ?? pageSize,
      total:
        typeof response?.total === 'number' && Number.isFinite(response.total)
          ? response.total
          : null,
      hasMore: (response as { hasMore?: boolean })?.hasMore,
    };
  },

  restore(itemId: number): Promise<RestoredItem> {
    return api.patch<RestoredItem>(`/item/${itemId}/activate`);
  },
};

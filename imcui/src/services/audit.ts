import { api } from './api';
import { asText } from './utilities';

export interface AuditEntry {
  id: string | number;
  occurredAtUtc: string;
  actorEmail: string;
  action: string;
  entity: string;
  entityId?: string | number | null;
  before?: unknown;
  after?: unknown;
}

export interface AuditQuery {
  actor?: string | null;
  entity?: string | null;
  action?: string | null;
  from?: string | null;
  to?: string | null;
  page?: number;
  pageSize?: number;
}

export interface AuditPage {
  items: AuditEntry[];
  total: number | null;
  page: number;
  pageSize: number;
  hasMore?: boolean | undefined;
}

export function buildAuditQuery(query: AuditQuery): string {
  const params = new URLSearchParams();
  const assign = (key: string, value: string | number | null | undefined) => {
    if (value === null || value === undefined) return;
    const text = String(value).trim();
    if (text) params.set(key, text);
  };

  assign('actor', query.actor);
  assign('entity', query.entity);
  assign('action', query.action);
  assign('from', query.from);
  assign('to', query.to);
  if (query.page !== undefined) assign('page', query.page);
  if (query.pageSize !== undefined) assign('pageSize', query.pageSize);

  const text = params.toString();
  return text ? `?${text}` : '';
}

function toEntry(raw: Record<string, unknown>): AuditEntry {
  const id = raw.id;
  const entityId = raw.entityId;
  return {
    id: typeof id === 'string' || typeof id === 'number' ? id : '',
    occurredAtUtc: asText(raw.occurredAtUtc) || asText(raw.timestampUtc),
    actorEmail: asText(raw.actorEmail) || asText(raw.actor),
    action: asText(raw.action),
    entity: asText(raw.entity),
    entityId: typeof entityId === 'string' || typeof entityId === 'number' ? entityId : null,
    before: raw.before ?? null,
    after: raw.after ?? null,
  };
}

function totalOf(response: unknown): number | null {
  const source = response as { total?: unknown; totalCount?: unknown } | null;
  for (const candidate of [source?.totalCount, source?.total]) {
    if (typeof candidate === 'number' && Number.isFinite(candidate)) return candidate;
  }
  return null;
}

export const auditService = {
  async search(query: AuditQuery = {}): Promise<AuditPage> {
    const page = query.page ?? 1;
    const pageSize = query.pageSize ?? 25;
    const response = await api.get<AuditPage | AuditEntry[]>(`/audit${buildAuditQuery(query)}`);
    if (Array.isArray(response)) {
      return {
        items: response.map((row) => toEntry(row as unknown as Record<string, unknown>)),
        total: response.length,
        page,
        pageSize,
      };
    }
    const items = (response?.items ?? []).map((row) =>
      toEntry(row as unknown as Record<string, unknown>),
    );
    return {
      items,
      total: totalOf(response),
      page: response?.page ?? page,
      pageSize: response?.pageSize ?? pageSize,
      hasMore: (response as { hasMore?: boolean })?.hasMore,
    };
  },
};

function csvCell(value: unknown): string {
  if (value === null || value === undefined) return '';
  const text = typeof value === 'string' ? value : JSON.stringify(value);
  return `"${(text ?? '').replace(/"/g, '""')}"`;
}

export function auditToCsv(entries: readonly AuditEntry[]): string {
  const header = [
    'id',
    'occurredAtUtc',
    'actorEmail',
    'action',
    'entity',
    'entityId',
    'before',
    'after',
  ];
  const lines = [header.join(',')];
  for (const entry of entries) {
    lines.push(
      [
        csvCell(entry.id),
        csvCell(entry.occurredAtUtc),
        csvCell(entry.actorEmail),
        csvCell(entry.action),
        csvCell(entry.entity),
        csvCell(entry.entityId),
        csvCell(entry.before),
        csvCell(entry.after),
      ].join(','),
    );
  }
  return lines.join('\r\n');
}

export function formatAuditPayload(value: unknown): string {
  if (value === null || value === undefined) return '—';
  if (typeof value === 'string') {
    try {
      return JSON.stringify(JSON.parse(value), null, 2);
    } catch {
      return value;
    }
  }
  try {
    return JSON.stringify(value, null, 2) ?? '[unserializable]';
  } catch {
    return '[unserializable]';
  }
}

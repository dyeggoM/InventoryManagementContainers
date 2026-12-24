import { api } from './api';
import { asText } from './utilities';

export type ImportStatus = 'green' | 'yellow' | 'red';

const STATUSES: readonly ImportStatus[] = ['green', 'yellow', 'red'];

export interface ImportItem {
  key: string;
  label: string;
  code: string | null;
  brand: string | null;
  reference: string | null;
  serial: string | null;
  notes: string | null;
  dimensions: string | null;
  status: ImportStatus;
  reasons: string[];
  row: number;
  source?: string | null;
  raw?: Record<string, string> | null;
}

export interface ImportCorrection {
  source?: string | undefined;
  row: number;
  label?: string;
  code?: string;
  subcategory?: string;
  brand?: string;
  reference?: string;
  serial?: string;
  notes?: string;
  dimensions?: string;
  attributes?: Record<string, string>;
}

export interface ImportSuggestion {
  label: string;
  category: string;
  percent: number;
}

export interface ImportGroup {
  name: string;
  status: ImportStatus;
  note?: string | null;
  suggestion?: ImportSuggestion | null;
  green: number;
  yellow: number;
  red: number;
  items: ImportItem[];
}

export interface ImportSheet {
  name: string;
  status: ImportStatus;
  green: number;
  yellow: number;
  red: number;
  skippedSections: number;
  groups: ImportGroup[];
}

export interface ImportSummary {
  rows: number;
  sections: number;
  green: number;
  yellow: number;
  red: number;
  importable: number;
  skipped: number;
}

export interface ImportIssue {
  sheet: string;
  row: number;
  level: string;
  message: string;
}

export interface ImportPreview {
  sheets: ImportSheet[];
  summary: ImportSummary;
  issues: ImportIssue[];
  normalizations: string[];
  sourceHeaders: Record<string, string[]>;
  correctionIssues: string[];
}

export interface ImportRequest {
  includeYellow?: boolean;
  skipCodes?: string[];
  corrections?: ImportCorrection[];
}

export interface ImportOutcome {
  createdSheets: number;
  createdGroups: number;
  createdItems: number;
  skippedRed: number;
  skippedYellow: number;
  skippedExisting: number;
  includeYellow: boolean;
  corrected: number;
  correctionIssues: string[];
}

function toStatus(value: unknown): ImportStatus {
  const text = asText(value).trim().toLowerCase();
  return STATUSES.find((status) => status === text) ?? 'red';
}

function toNumber(value: unknown): number {
  if (typeof value === 'number' && Number.isFinite(value)) return value;
  const parsed = Number(asText(value));
  return Number.isFinite(parsed) ? parsed : 0;
}

function toNullableText(value: unknown): string | null {
  const text = asText(value).trim();
  return text ? text : null;
}

function toReasons(value: unknown): string[] {
  if (!Array.isArray(value)) return [];
  return value.map((reason) => asText(reason).trim()).filter((reason) => reason.length > 0);
}

function toStringList(value: unknown): string[] {
  if (!Array.isArray(value)) return [];
  return value.map((entry) => asText(entry).trim()).filter((entry) => entry.length > 0);
}

function toRawCells(value: unknown): Record<string, string> | null {
  if (!value || typeof value !== 'object' || Array.isArray(value)) return null;
  const cells: Record<string, string> = {};
  for (const [header, cell] of Object.entries(value as Record<string, unknown>)) {
    const text = asText(cell);
    if (header.trim().length > 0) cells[header] = text;
  }
  return Object.keys(cells).length > 0 ? cells : null;
}

function toHeaders(value: unknown): Record<string, string[]> {
  const headers: Record<string, string[]> = {};
  for (const [sheet, list] of Object.entries(record(value))) {
    const columns = toStringList(list);
    if (columns.length > 0) headers[sheet] = columns;
  }
  return headers;
}

function record(value: unknown): Record<string, unknown> {
  return value && typeof value === 'object' ? (value as Record<string, unknown>) : {};
}

function array(value: unknown): unknown[] {
  return Array.isArray(value) ? value : [];
}

function toItem(raw: unknown, sheet: string, used: Set<string>): ImportItem {
  const source = record(raw);
  const row = toNumber(source.row);
  const base = `${sheet}#${row}`;
  let key = base;
  for (let suffix = 2; used.has(key); suffix += 1) key = `${base}~${suffix}`;
  used.add(key);

  return {
    key,
    label: asText(source.label).trim(),
    code: toNullableText(source.code),
    brand: toNullableText(source.brand),
    reference: toNullableText(source.reference),
    serial: toNullableText(source.serial),
    notes: toNullableText(source.notes),
    dimensions: toNullableText(source.dimensions),
    status: toStatus(source.status),
    reasons: toReasons(source.reasons),
    row,
    source: toNullableText(source.source),
    raw: toRawCells(source.raw),
  };
}

function toGroup(raw: unknown, sheet: string, used: Set<string>): ImportGroup {
  const source = record(raw);
  return {
    name: asText(source.name).trim(),
    status: toStatus(source.status),
    note: toNullableText(source.note),
    suggestion: toSuggestion(source.suggestion),
    green: toNumber(source.green),
    yellow: toNumber(source.yellow),
    red: toNumber(source.red),
    items: array(source.items).map((item) => toItem(item, sheet, used)),
  };
}

function toSuggestion(value: unknown): ImportSuggestion | null {
  if (!value || typeof value !== 'object' || Array.isArray(value)) return null;
  const source = record(value);
  const label = toNullableText(source.label);
  if (!label) return null;
  return {
    label,
    category: toNullableText(source.category) ?? '',
    percent: Math.min(100, Math.max(0, Math.round(toNumber(source.percent)))),
  };
}

function toSheet(raw: unknown): ImportSheet {
  const source = record(raw);
  const name = asText(source.name).trim();
  const used = new Set<string>();
  return {
    name,
    status: toStatus(source.status),
    green: toNumber(source.green),
    yellow: toNumber(source.yellow),
    red: toNumber(source.red),
    skippedSections: toNumber(source.skippedSections),
    groups: array(source.groups).map((group) => toGroup(group, name, used)),
  };
}

function toSummary(raw: unknown): ImportSummary {
  const source = record(raw);
  return {
    rows: toNumber(source.rows),
    sections: toNumber(source.sections),
    green: toNumber(source.green),
    yellow: toNumber(source.yellow),
    red: toNumber(source.red),
    importable: toNumber(source.importable),
    skipped: toNumber(source.skipped),
  };
}

function toIssue(raw: unknown): ImportIssue {
  const source = record(raw);
  return {
    sheet: asText(source.sheet).trim(),
    row: toNumber(source.row),
    level: asText(source.level).trim(),
    message: asText(source.message).trim(),
  };
}

export function toPreview(raw: unknown): ImportPreview {
  const source = record(raw);
  return {
    sheets: array(source.sheets).map(toSheet),
    summary: toSummary(source.summary),
    issues: array(source.issues).map(toIssue),
    normalizations: array(source.normalizations)
      .map((entry) => asText(entry).trim())
      .filter((entry) => entry.length > 0),
    sourceHeaders: toHeaders(source.sourceHeaders),
    correctionIssues: toStringList(source.correctionIssues),
  };
}

export function toOutcome(raw: unknown): ImportOutcome {
  const source = record(raw);
  return {
    createdSheets: toNumber(source.createdSheets),
    createdGroups: toNumber(source.createdGroups),
    createdItems: toNumber(source.createdItems),
    skippedRed: toNumber(source.skippedRed),
    skippedYellow: toNumber(source.skippedYellow),
    skippedExisting: toNumber(source.skippedExisting),
    includeYellow: source.includeYellow === true,
    corrected: toNumber(source.corrected),
    correctionIssues: toStringList(source.correctionIssues),
  };
}

function fileForm(file: File): FormData {
  const form = new FormData();
  form.append('file', file, file.name);
  return form;
}

const CORRECTION_FIELDS = [
  'label',
  'code',
  'subcategory',
  'brand',
  'reference',
  'serial',
  'notes',
  'dimensions',
] as const;

export function toCorrectionPayload(
  corrections: readonly ImportCorrection[],
): Record<string, unknown>[] {
  const payload: Record<string, unknown>[] = [];
  const seen = new Set<string>();

  for (const correction of corrections) {
    const row = Math.trunc(Number(correction.row));
    if (!Number.isFinite(row) || row < 1) continue;

    const source = (correction.source ?? '').trim();
    const key = `${source.toLowerCase()}|${row}`;
    if (seen.has(key)) continue;
    seen.add(key);

    const entry: Record<string, unknown> = {};
    if (source) entry.source = source;
    entry.row = row;
    for (const field of CORRECTION_FIELDS) {
      const value = (correction[field] ?? '').trim();
      if (value) entry[field] = value;
    }

    const attributes: Record<string, string> = {};
    for (const [label, value] of Object.entries(correction.attributes ?? {})) {
      const name = label.trim();
      if (!name) continue;
      attributes[name] = (value ?? '').trim();
    }
    if (Object.keys(attributes).length > 0) entry.attributes = attributes;

    payload.push(entry);
  }

  return payload;
}

function appendCorrections(form: FormData, corrections: readonly ImportCorrection[]): void {
  const payload = toCorrectionPayload(corrections);
  if (payload.length === 0) return;
  form.append('corrections', JSON.stringify(payload));
}

export function buildPreviewForm(
  file: File,
  corrections: readonly ImportCorrection[] = [],
): FormData {
  const form = fileForm(file);
  appendCorrections(form, corrections);
  return form;
}

export function buildImportForm(file: File, request: ImportRequest = {}): FormData {
  const form = fileForm(file);
  form.append('includeYellow', request.includeYellow === false ? 'false' : 'true');

  const seen = new Set<string>();
  for (const raw of request.skipCodes ?? []) {
    const code = raw.trim();
    if (!code || seen.has(code.toLowerCase())) continue;
    seen.add(code.toLowerCase());
    form.append('skipCodes', code);
  }

  appendCorrections(form, request.corrections ?? []);
  return form;
}

const SUBCATEGORY_HEADERS = [
  'SUB CATEGORIA',
  'SUB CATEGORÍA',
  'SUBCATEGORIA',
  'CATEGORIA',
  'GRUPO',
] as const;

function normalizeHeader(value: string): string {
  return value
    .replace(/\uFEFF/g, '')
    .trim()
    .replace(/\s+/g, ' ')
    .toUpperCase();
}

const DESCRIPTION_HEADERS = [
  'DESCRIPCION',
  'DESCRIPCIÓN',
  'DESCRIPTION',
  'NOMBRE',
  'ELEMENTO',
] as const;

function rawCell(item: ImportItem, aliases: readonly string[]): string | undefined {
  const raw = item.raw;
  if (!raw) return undefined;
  const header = Object.keys(raw).find((column) => aliases.includes(normalizeHeader(column)));
  return header ? (raw[header] ?? '').trim() : undefined;
}

export function subcategoryFromRaw(item: ImportItem): string {
  return rawCell(item, SUBCATEGORY_HEADERS) ?? '';
}

export function descriptionFromRaw(item: ImportItem): string | null {
  return rawCell(item, DESCRIPTION_HEADERS) ?? null;
}

export const importService = {
  async preview(file: File, corrections: ImportCorrection[] = []): Promise<ImportPreview> {
    return toPreview(
      await api.postForm<unknown>('/import/preview', buildPreviewForm(file, corrections)),
    );
  },

  async run(file: File, request: ImportRequest = {}): Promise<ImportOutcome> {
    return toOutcome(await api.postForm<unknown>('/import', buildImportForm(file, request)));
  },
};

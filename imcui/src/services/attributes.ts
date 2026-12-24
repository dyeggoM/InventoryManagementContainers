import type { Attributes } from './items';

export function readAttributeMap(raw: string | null | undefined): Record<string, string> | null {
  if (!raw) return {};
  try {
    const parsed: unknown = JSON.parse(raw);
    return parsed && typeof parsed === 'object' ? (parsed as Record<string, string>) : null;
  } catch {
    return null;
  }
}

export function blankRows(codes: string[]): Attributes[] {
  return codes.map((code) => ({ code, value: '' }));
}

export function attributeRows(
  raw: string | null | undefined,
  codes: string[],
): { rows: Attributes[]; malformed: boolean } {
  const parsed = readAttributeMap(raw);
  if (!parsed) return { rows: blankRows(codes), malformed: true };

  const rows = codes.map((code) => ({ code, value: parsed[code] ?? '' }));
  const extra = Object.keys(parsed).filter((key) => !codes.includes(key));
  return {
    rows: [...rows, ...extra.map((code) => ({ code, value: parsed[code] ?? '' }))],
    malformed: false,
  };
}

export function attributesJson(rows: Attributes[]): string {
  const record: Record<string, string> = {};
  for (const row of rows) {
    const value = row.value ?? '';
    if (row.code && value !== '') record[row.code] = value;
  }
  return JSON.stringify(record);
}

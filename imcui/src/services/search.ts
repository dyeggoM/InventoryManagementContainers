import type { TreeEntry } from '../composables/useTreeEditor';

export interface MatchedPair {
  code: string;
  value: string;
}

function normalizeKey(value: string): string {
  return value
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .replace(/[^a-z0-9]/g, '');
}

export function attributeMatch(
  node: TreeEntry,
  needle: string,
  attributeLabel?: (code: string) => string,
): MatchedPair | null {
  if (!node.attributes) return null;

  let parsed: unknown;
  try {
    parsed = JSON.parse(node.attributes);
  } catch {
    return null;
  }

  if (!parsed || typeof parsed !== 'object') return null;

  const needleKey = normalizeKey(needle);
  const needleValue = needle.toLowerCase();
  for (const [code, raw] of Object.entries(parsed as Record<string, unknown>)) {
    const value =
      typeof raw === 'string'
        ? raw
        : typeof raw === 'number' || typeof raw === 'boolean'
          ? String(raw)
          : '';

    const label = attributeLabel?.(code) ?? '';
    const keyHit =
      needleKey.length > 0 &&
      (normalizeKey(code).includes(needleKey) || normalizeKey(label).includes(needleKey));
    if (keyHit || value.toLowerCase().includes(needleValue)) {
      return { code, value };
    }
  }

  return null;
}

export function filterTree(
  nodes: TreeEntry[],
  needle: string,
  attributeLabel?: (code: string) => string,
): TreeEntry[] {
  const result: TreeEntry[] = [];
  const needleValue = needle.toLowerCase();

  for (const node of nodes) {
    const children = filterTree(node.children ?? [], needle, attributeLabel);
    const byLabel = node.label.toLowerCase().includes(needleValue);
    const match = byLabel ? null : attributeMatch(node, needle, attributeLabel);

    if (byLabel || children.length > 0 || match) {
      result.push({ ...node, children, match, hit: byLabel || match !== null });
    }
  }

  return result;
}

export function countMatches(nodes: TreeEntry[]): number {
  return nodes.reduce(
    (total, node) => total + (node.hit ? 1 : 0) + countMatches(node.children ?? []),
    0,
  );
}

export function shortValue(value: string, max = 34): string {
  const text = value.replace(/\s+/g, ' ').trim();
  return text.length > max ? `${text.slice(0, max - 1)}…` : text;
}

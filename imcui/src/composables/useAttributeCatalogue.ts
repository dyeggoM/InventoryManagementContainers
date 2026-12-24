import { computed, ref } from 'vue';
import {
  constantsService,
  codeOf,
  entryOf,
  type CatalogueEntry,
  type Constants,
} from '@services/constants';
import { prettyLabel } from '../services/utilities';

const ATTRIBUTE_GROUP_CODE = 'Attribute';

export function useAttributeCatalogue(
  options: {
    onRefreshError?: (error: unknown) => void;
  } = {},
) {
  const attributes = ref<CatalogueEntry[]>([]);
  const types = ref<Record<string, string>>({});
  const lists = ref<Record<string, CatalogueEntry[]>>({});
  const nodes = ref<Constants[]>([]);
  const panels = ref<Constants[]>([]);

  const codesByLabel = computed(() => {
    const map = new Map<string, string>();
    for (const constant of panels.value) {
      if (constant.label && !map.has(constant.label)) map.set(constant.label, codeOf(constant));
    }
    return map;
  });

  const labelsByCode = computed(() => {
    const map = new Map<string, string>();
    for (const entry of attributes.value) map.set(entry.code, entry.label);
    for (const values of Object.values(lists.value)) {
      for (const entry of values) if (!map.has(entry.code)) map.set(entry.code, entry.label);
    }
    return map;
  });

  function groupCode(group: string | null | undefined): string {
    if (!group) return '';
    return codesByLabel.value.get(group) ?? group;
  }

  function labelOf(code: string): string {
    return labelsByCode.value.get(code) ?? (prettyLabel(code) || code);
  }

  function labelOfValue(attributeCode: string, valueCode: string): string {
    const entry = (lists.value[attributeCode] ?? []).find((value) => value.code === valueCode);
    return entry?.label ?? labelOf(valueCode);
  }

  async function load(): Promise<void> {
    const [attributeRows, all] = await Promise.all([
      constantsService.getByGroup(ATTRIBUTE_GROUP_CODE),
      constantsService.getAll(),
    ]);

    nodes.value = attributeRows ?? [];
    attributes.value = (attributeRows ?? [])
      .toSorted((a, b) => a.sortOrder - b.sortOrder)
      .map(entryOf);

    const dataTypes: Record<string, string> = {};
    for (const row of attributeRows ?? []) dataTypes[codeOf(row)] = row.dataType ?? 'Text';
    types.value = dataTypes;

    panels.value = all?.panels ?? [];

    const choices: Record<string, CatalogueEntry[]> = {};
    for (const constant of panels.value) {
      if (!constant.group || constant.parentId == null) continue;
      const key = groupCode(constant.group);
      (choices[key] ??= []).push(entryOf(constant));
    }
    for (const key of Object.keys(choices)) {
      choices[key] = (choices[key] ?? []).toSorted((a, b) => a.label.localeCompare(b.label));
    }
    lists.value = choices;
  }

  function nextSortOrder(parentId: number): number {
    const siblings = panels.value.filter((constant) => constant.parentId === parentId);
    return (
      siblings.reduce((highest, constant) => Math.max(highest, constant.sortOrder ?? 0), 0) + 1
    );
  }

  async function createValue(attributeCode: string, label: string): Promise<CatalogueEntry | null> {
    const node = nodes.value.find((constant) => codeOf(constant) === attributeCode);
    const trimmed = label.trim();
    if (!node || !trimmed) return null;

    const sibling = panels.value.find(
      (constant) => groupCode(constant.group) === attributeCode && constant.parentId != null,
    );
    const parentId = sibling?.parentId ?? node.id;

    let created: Constants;
    try {
      created = await constantsService.create({
        id: 0,
        label: trimmed,
        icon: '',
        children: [],
        sortOrder: nextSortOrder(parentId),
        group: attributeCode,
        parentId,
        description: '',
        parent: undefined,
      });
    } catch {
      return null;
    }

    await load().catch((error: unknown) => options.onRefreshError?.(error));
    return entryOf(created);
  }

  return { attributes, types, lists, load, createValue, labelOf, labelOfValue };
}

<template>
  <div class="attribute-editor">
    <div v-if="rows.length" class="attribute-head" aria-hidden="true">
      <span>Atributo</span>
      <span>Valor</span>
      <span aria-hidden="true"></span>
    </div>

    <div v-if="rows.length === 0" class="text-caption text-grey-7 q-mb-sm">
      Este ítem todavía no tiene atributos.
    </div>

    <div v-if="!readonly" class="row items-center q-gutter-x-sm q-mb-xs attribute-actions">
      <q-btn
        flat
        no-caps
        icon="add"
        label="Añadir atributo"
        color="primary"
        type="button"
        :disable="availableAttributes.length === 0"
        @click="add"
      />
      <q-btn
        flat
        no-caps
        icon="playlist_add"
        label="Añadir personalizado"
        color="primary"
        type="button"
        @click="addCustom"
      />
      <span
        class="text-caption text-grey-7"
        v-if="availableAttributes.length === 0 && attributes.length > 0"
      >
        ya están todos
      </span>
    </div>

    <div v-if="rows.length > 5" class="row items-center no-wrap q-mb-xs attribute-filter">
      <q-input
        v-model="filter"
        dense
        borderless
        placeholder="Filtrar atributos"
        aria-label="Filtrar atributos"
        class="col"
        input-class="text-caption"
        clearable
      >
        <template v-slot:prepend>
          <q-icon name="search" size="18px" />
        </template>
      </q-input>
      <span v-if="filter.trim()" class="text-caption text-grey-7 q-ml-sm">
        {{ visibleRows.length }} de {{ rows.length }}
      </span>
    </div>

    <div v-if="filter.trim() && visibleRows.length === 0" class="text-caption text-grey-7 q-mb-sm">
      Nada coincide con «{{ filter }}».
    </div>

    <div class="attribute-list">
      <div
        v-for="{ row, index } in visibleRows"
        :key="`${row.code}-${index}`"
        class="attribute-row"
        :class="{ 'attribute-row--wide': isLongText(row) }"
      >
        <q-input
          v-if="isCustom(row)"
          dense
          borderless
          hide-bottom-space
          :readonly="readonly"
          class="attribute-name attribute-name--custom"
          placeholder="Nombre del atributo"
          aria-label="Nombre del atributo"
          :model-value="row.code"
          :maxlength="40"
          @update:model-value="(value: string | number | null) => setCustomCode(index, value)"
        >
          <template v-slot:append>
            <q-icon name="edit_note" size="16px" class="attribute-name__hint" />
          </template>
        </q-input>
        <q-select
          v-else
          dense
          options-dense
          borderless
          hide-dropdown-icon
          :readonly="readonly"
          class="attribute-name"
          placeholder="Elige un atributo"
          aria-label="Nombre del atributo"
          :model-value="row.code"
          :options="labelOptions(index)"
          :display-value="attributeLabel(row)"
          option-label="label"
          option-value="value"
          emit-value
          map-options
          @update:model-value="(value: string) => setAttributeCode(index, value)"
        />
        <q-select
          v-if="listFor(row.code).length > 0"
          dense
          options-dense
          borderless
          hide-bottom-space
          use-input
          hide-selected
          fill-input
          :input-debounce="0"
          autocomplete="off"
          inputmode="search"
          :readonly="readonly"
          :loading="creatingIndex === index"
          :ref="(element: unknown) => bindValueSelect(index, element)"
          placeholder="—"
          :aria-label="valueName(row)"
          :model-value="row.value"
          :options="valueOptions(index)"
          option-label="label"
          option-value="code"
          emit-value
          map-options
          @update:model-value="(value: string) => setValue(row, value)"
          @filter="
            (value: string, update: (callback: () => void) => void) =>
              onValueFilter(index, value, update)
          "
          @popup-hide="clearValueFilter(index)"
        >
          <template v-slot:no-option>
            <q-item
              v-if="addCandidate(index)"
              clickable
              :disable="creatingIndex === index"
              class="attribute-add-option"
              @click="createFromList(index)"
            >
              <q-item-section avatar>
                <q-spinner v-if="creatingIndex === index" size="16px" color="primary" />
                <q-icon v-else name="add" size="18px" />
              </q-item-section>
              <q-item-section>
                Añadir «{{ addCandidate(index) }}» a «{{ attributeLabel(row) }}»
              </q-item-section>
            </q-item>
            <q-item v-else-if="valueFilterFor(index).trim()" class="attribute-no-match">
              <q-item-section class="text-caption text-grey-7">Sin coincidencias.</q-item-section>
            </q-item>
          </template>
          <template v-slot:after-options>
            <q-item
              v-if="addCandidate(index)"
              clickable
              :disable="creatingIndex === index"
              class="attribute-add-option"
              @click="createFromList(index)"
            >
              <q-item-section avatar>
                <q-spinner v-if="creatingIndex === index" size="16px" color="primary" />
                <q-icon v-else name="add" size="18px" />
              </q-item-section>
              <q-item-section>
                Añadir «{{ addCandidate(index) }}» a «{{ attributeLabel(row) }}»
              </q-item-section>
            </q-item>
          </template>
        </q-select>
        <q-input
          v-else
          dense
          borderless
          :readonly="readonly"
          :placeholder="isDate(row) ? '' : '—'"
          :aria-label="valueName(row)"
          :model-value="display(row, index)"
          :type="inputType(row)"
          :inputmode="isNumeric(row) ? 'decimal' : undefined"
          :autogrow="isLongText(row)"
          :maxlength="500"
          hide-bottom-space
          :input-class="isNumeric(row) && !isLongText(row) ? 'text-right' : ''"
          @focus="focusedIndex = index"
          @blur="focusedIndex = null"
          @update:model-value="(value: string | number | null) => onValue(row, index, value)"
        />
        <q-btn
          v-if="!readonly"
          icon="delete_outline"
          size="sm"
          color="grey-7"
          flat
          round
          dense
          type="button"
          class="attribute-remove"
          :aria-label="`Quitar el atributo ${attributeLabel(row) || 'sin nombre'}`"
          @click="remove(index)"
        />
        <div v-if="createError && createError.index === index" class="attribute-error" role="alert">
          {{ createError.message }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import type { Attributes } from '@services/items';
import type { CatalogueEntry } from '@services/constants';
import { prettyLabel, UI_LOCALE } from '../services/utilities';

const props = defineProps<{
  attributes: CatalogueEntry[];
  lists: Record<string, CatalogueEntry[]>;
  types?: Record<string, string | null | undefined>;
  readonly?: boolean;
  createValue?:
    ((attributeCode: string, label: string) => Promise<CatalogueEntry | null>) | undefined;
}>();

const rows = defineModel<Attributes[]>({ required: true });

const labelsByCode = computed(() => {
  const map = new Map<string, string>();
  for (const entry of props.attributes) map.set(entry.code, entry.label);
  for (const values of Object.values(props.lists)) {
    for (const entry of values) if (!map.has(entry.code)) map.set(entry.code, entry.label);
  }
  return map;
});

const focusedIndex = ref<number | null>(null);

const filter = ref('');

const valueFilters = ref<Record<number, string>>({});

const creatingIndex = ref<number | null>(null);

const createError = ref<{ index: number; message: string } | null>(null);

const valueSelects = new Map<number, ValueSelectHandle>();

interface ValueSelectHandle {
  updateInputValue?: (value: string, noFiltering?: boolean, internal?: boolean) => void;
  hidePopup?: () => void;
}

function attributeLabel(row: Attributes): string {
  return labelsByCode.value.get(row.code) ?? (prettyLabel(row.code) || row.code);
}

const visibleRows = computed(() => {
  const needle = filter.value.trim().toLowerCase();
  const pairs = rows.value.map((row, index) => ({ row, index }));
  if (!needle) return pairs;
  return pairs.filter(
    ({ row }) =>
      attributeLabel(row).toLowerCase().includes(needle) ||
      (row.value ?? '').toLowerCase().includes(needle) ||
      valueLabelOf(row, row.value).toLowerCase().includes(needle),
  );
});

const availableAttributes = computed(() =>
  props.attributes.filter((entry) => !rows.value.some((row) => row.code === entry.code)),
);

function isCustom(row: Attributes): boolean {
  return !props.attributes.some((entry) => entry.code === row.code);
}

function valueName(row: Attributes): string {
  return attributeLabel(row) || 'Valor';
}

function labelOptions(index: number): { label: string; value: string; disable?: boolean }[] {
  const own = rows.value[index]?.code;
  return props.attributes.map((entry) => ({
    label: entry.label,
    value: entry.code,
    disable: entry.code !== own && rows.value.some((row) => row.code === entry.code),
  }));
}

function listFor(code: string): CatalogueEntry[] {
  return props.lists[code] ?? [];
}

function valueLabelOf(row: Attributes, code: string): string {
  if (!code) return '';
  const entry = listFor(row.code).find((option) => option.code === code);
  return entry?.label ?? labelsByCode.value.get(code) ?? code;
}

function valueFilterFor(index: number): string {
  return valueFilters.value[index] ?? '';
}

function setValueFilter(index: number, value: string | null | undefined) {
  createError.value = null;
  valueFilters.value = { ...valueFilters.value, [index]: value == null ? '' : String(value) };
}

function onValueFilter(
  index: number,
  value: string | null | undefined,
  update: (callback: () => void) => void,
) {
  update(() => setValueFilter(index, value));
}

function bindValueSelect(index: number, element: unknown) {
  const handle = element as ValueSelectHandle | null;
  if (handle) valueSelects.set(index, handle);
  else valueSelects.delete(index);
}

function restoreValueInput(index: number, label: string) {
  const handle = valueSelects.get(index);
  if (!handle) return;
  handle.updateInputValue?.(label, true, true);
  handle.hidePopup?.();
}

function clearValueFilter(index: number) {
  if (valueFilters.value[index] === undefined) return;
  const { [index]: _dropped, ...rest } = valueFilters.value;
  void _dropped;
  valueFilters.value = rest;
}

function valueOptions(index: number): CatalogueEntry[] {
  const row = rows.value[index];
  if (!row) return [];
  const all = listFor(row.code);
  const needle = valueFilterFor(index).trim().toLowerCase();
  if (!needle) return all;
  return all.filter(
    (option) =>
      option.label.toLowerCase().includes(needle) || option.code.toLowerCase().includes(needle),
  );
}

function addCandidate(index: number): string | null {
  if (props.readonly || props.createValue === undefined) return null;
  const row = rows.value[index];
  if (!row) return null;
  const typed = valueFilterFor(index).trim();
  if (!typed) return null;
  const wanted = typed.toLowerCase();
  const existing = listFor(row.code).some(
    (option) =>
      option.label.trim().toLowerCase() === wanted || option.code.toLowerCase() === wanted,
  );
  return existing ? null : typed;
}

async function createFromList(index: number) {
  if (creatingIndex.value !== null) return;
  const create = props.createValue;
  const row = rows.value[index];
  const typed = addCandidate(index);
  if (!row || !typed || create === undefined) return;

  const previous = row.value;
  creatingIndex.value = index;
  createError.value = null;

  let created: CatalogueEntry | null;
  try {
    created = await create(row.code, typed);
  } catch {
    created = null;
  } finally {
    creatingIndex.value = null;
  }

  if (created) {
    row.value = created.code;
    clearValueFilter(index);
    valueSelects.get(index)?.hidePopup?.();
    return;
  }

  row.value = previous;
  createError.value = {
    index,
    message: `No se pudo añadir «${typed}» a «${attributeLabel(row)}».`,
  };
  clearValueFilter(index);
  restoreValueInput(index, valueLabelOf(row, previous));
}

function setAttributeCode(index: number, code: string) {
  const row = rows.value[index];
  if (!row) return;
  row.code = code;
  clearValueFilter(index);
  if (!listFor(code).some((option) => option.code === row.value)) row.value = '';
}

function setValue(row: Attributes, code: string) {
  row.value = code;
}

function display(row: Attributes, index: number): string {
  const value = row.value ?? '';
  if (focusedIndex.value === index) return value;
  return /^-?\d+$/.test(value.trim()) && value.trim().length > 3
    ? Number(value).toLocaleString(UI_LOCALE)
    : value;
}

function onValue(row: Attributes, index: number, value: string | number | null) {
  void index;
  const text = value == null ? '' : String(value);
  row.value = isNumeric(row) ? text.replace(/(?!^-)[^\d.,-]/g, '') : text;
}

function add() {
  const [next] = availableAttributes.value;
  if (next) rows.value.push({ code: next.code, value: '' });
}

function addCustom() {
  const row: Attributes = { code: '', value: '' };
  rows.value.push(row);
}

function setCustomCode(index: number, value: string | number | null) {
  const row = rows.value[index];
  if (!row) return;
  row.code = (value == null ? '' : String(value)).replace(/[^A-Za-z0-9 _-]/g, '');
}

function remove(index: number) {
  rows.value.splice(index, 1);
  valueFilters.value = {};
  valueSelects.clear();
  createError.value = null;
}

function typeOf(row: Attributes): string {
  return props.types?.[row.code] ?? 'Text';
}

function isNumeric(row: Attributes): boolean {
  const type = typeOf(row);
  return type === 'Money' || type === 'Number';
}

function isLongText(row: Attributes): boolean {
  if (typeOf(row) === 'LongText') return true;
  return isCustom(row) && ((row.value ?? '').length > 60 || (row.value ?? '').includes('\n'));
}

function isDate(row: Attributes): boolean {
  return typeOf(row) === 'Date';
}

function inputType(row: Attributes): 'textarea' | 'date' | 'text' {
  if (isLongText(row)) return 'textarea';
  if (isDate(row)) return 'date';
  return 'text';
}
</script>

<style scoped>
/* A grid, not Quasar columns: gutter margins made the third control wrap onto its own line. */
.attribute-head,
.attribute-row {
  display: grid;
  grid-template-columns: minmax(0, 2fr) minmax(0, 3fr) 40px;
  column-gap: 8px;
  align-items: center;
}

.attribute-head {
  margin-top: 6px;
  margin-bottom: 2px;
  font-size: 11px;
  font-weight: 600;
  letter-spacing: 0.08em;
  text-transform: uppercase;
  color: var(--imc-text-muted);
}

.attribute-list {
  display: grid;
  row-gap: 2px;
}

.attribute-row {
  border-bottom: 1px solid var(--imc-hairline);
  min-height: 44px;
}

.attribute-row :deep(.q-field__native),
.attribute-row :deep(.q-field__input) {
  font-size: 15px;
}

.attribute-name :deep(.q-field__native) {
  color: var(--imc-text-body);
  font-size: 14px;
}

.attribute-actions {
  min-height: 40px;
}

.attribute-actions :deep(.q-btn) {
  padding: 0 8px; /* a 40px row keeps the tap target without a dense 23px button */
}

.attribute-filter :deep(.q-field__native) {
  font-size: 13px;
}

/* A message about this row sits under the whole row, inside the same grid. */
.attribute-error {
  grid-column: 1 / -1;
  font-size: 11px;
  line-height: 1.3;
  color: var(--imc-danger-text);
  padding: 2px 0 4px;
}

/* The "add to Configuration" row reads as an action, not as another value of the list. */
.attribute-add-option {
  color: var(--q-primary);
}

.attribute-name--custom :deep(.q-field__native) {
  font-style: italic;
  color: var(--imc-text-body);
}

.attribute-name__hint {
  color: var(--imc-text-soft);
}

.attribute-remove {
  justify-self: end;
  margin-left: 2px;
}

/* Keep the row action away from the value's dropdown arrow. */
.attribute-row > :nth-child(3) {
  padding-left: 6px;
}

.attribute-row.attribute-row--wide {
  grid-template-columns: minmax(0, 1fr) 40px;
  align-items: start;
  padding-top: 6px;
  padding-bottom: 6px;
}

.attribute-row.attribute-row--wide > :nth-child(2) {
  grid-column: 1;
}

.attribute-row.attribute-row--wide > :nth-child(3) {
  grid-column: 2;
  grid-row: 1 / span 2;
  align-self: center;
}

@media (max-width: 599px) {
  .attribute-head,
  .attribute-row {
    grid-template-columns: minmax(0, 1fr) minmax(0, 1.2fr) 36px;
    column-gap: 6px;
  }
}
</style>

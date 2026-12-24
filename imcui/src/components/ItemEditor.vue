<template>
  <div class="imc-section">
    <div class="row items-center justify-between q-mb-xs">
      <div class="imc-section__title q-mb-none">{{ copy.details }}</div>
      <slot name="details-actions" />
    </div>
    <q-input
      :label="copy.name"
      v-model="label"
      :readonly="readonly"
      :rules="rules"
      :hint="copy.nameHint"
      class="item-editor__name"
    />
    <q-select
      :label="copy.parent"
      v-model="parent"
      :options="parentOptions"
      :display-value="parentIsEmpty ? copy.parentEmpty : undefined"
      :readonly="readonly"
      :hint="copy.parentHint"
      map-options
      emit-value
      :use-input="mode === 'group'"
      :new-value-mode="mode === 'group' ? 'add-unique' : undefined"
      class="q-mt-sm item-editor__parent"
    />
  </div>

  <div class="imc-section">
    <div class="imc-section__title">{{ copy.attributes }}</div>
    <attribute-editor
      v-model="attributes"
      :attributes="attributeEntries"
      :lists="attributeLists"
      :types="attributeTypes"
      :readonly="readonly"
      :create-value="createValue"
    />
  </div>
</template>

<script lang="ts">
export type ItemEditorMode = 'tree' | 'group';

export type ItemEditorOption = { label: string; value: string | number | null };

export type ItemEditorCopy = {
  details: string;
  name: string;
  nameHint: string | undefined;
  parent: string;
  parentHint: string | undefined;
  parentEmpty: string;
  attributes: string;
};
</script>

<script setup lang="ts">
import { computed } from 'vue';
import AttributeEditor from './AttributeEditor.vue';
import type { Attributes } from '@services/items';
import type { CatalogueEntry } from '@services/constants';

const props = withDefaults(
  defineProps<{
    mode?: ItemEditorMode;
    parentOptions?: ItemEditorOption[];
    labelRule?: (value: string) => boolean | string;
    attributeEntries: CatalogueEntry[];
    attributeLists?: Record<string, CatalogueEntry[]>;
    attributeTypes?: Record<string, string | null | undefined>;
    readonly?: boolean;
    createValue?:
      ((attributeCode: string, label: string) => Promise<CatalogueEntry | null>) | undefined;
    copy?: Partial<ItemEditorCopy>;
  }>(),
  {
    mode: 'tree',
    parentOptions: () => [],
    attributeLists: () => ({}),
    attributeTypes: () => ({}),
    readonly: false,
  },
);

const label = defineModel<string>('label', { required: true });
const parent = defineModel<string | number | null | undefined>('parent', { default: null });
const attributes = defineModel<Attributes[]>('attributes', { required: true });

const copy = computed<ItemEditorCopy>(() => ({
  details: props.copy?.details ?? 'Detalles',
  name: props.copy?.name ?? 'Nombre',
  nameHint: props.copy?.nameHint,
  parent: props.copy?.parent ?? 'Ítem padre',
  parentHint: props.copy?.parentHint,
  parentEmpty: props.copy?.parentEmpty ?? 'Sin padre',
  attributes: props.copy?.attributes ?? 'Atributos',
}));

const parentIsEmpty = computed(
  () => parent.value === null || parent.value === undefined || parent.value === '',
);

const rules = computed(() => (props.labelRule ? [props.labelRule] : undefined));
</script>

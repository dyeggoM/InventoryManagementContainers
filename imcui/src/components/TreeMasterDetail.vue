<template>
  <q-page class="imc-page">
    <q-linear-progress v-if="loading" indeterminate color="primary" />

    <q-banner v-if="readonly" dense class="bg-orange-1 text-orange-10">
      <template v-slot:avatar><q-icon name="visibility" /></template>
      Solo lectura: tu rol no permite crear, editar ni borrar.
    </q-banner>

    <q-splitter v-if="$q.screen.gt.sm" v-model="splitter">
      <template v-slot:before>
        <div ref="treePane" class="q-pa-md tree-pane imc-pane" :style="paneStyle">
          <div class="row items-center q-gutter-sm q-mb-md">
            <q-input
              v-if="tree.length > 0"
              v-model="query"
              dense
              outlined
              clearable
              placeholder="Buscar"
              :aria-label="`Buscar ${entityLabel.toLowerCase()}s`"
              class="col"
            >
              <template v-slot:prepend>
                <q-icon name="search" />
              </template>
            </q-input>
            <q-btn
              v-if="!readonly"
              outline
              no-caps
              icon="add"
              :label="newLabel"
              color="primary"
              @click="emit('create')"
            />
            <q-btn
              v-if="!readonly && secondaryActionLabel"
              outline
              no-caps
              icon="inventory_2"
              :label="secondaryActionLabel"
              color="primary"
              @click="emit('secondary-action')"
            />
          </div>

          <div v-if="!loading && tree.length === 0" class="imc-empty">
            <q-icon name="inventory_2" />
            <div class="text-subtitle1 q-mt-sm">{{ emptyMessage }}</div>
          </div>
          <template v-else>
            <div v-if="!visibleTree.length" class="text-grey-7 q-pa-sm">
              Nada coincide con «{{ query }}».
            </div>
            <template v-else>
              <div v-if="query" class="text-caption text-grey-7 q-mb-sm">
                {{ matchCount }} {{ matchCount === 1 ? 'coincidencia' : 'coincidencias' }}
              </div>

              <q-tree
                :key="treeVersion"
                :nodes="visibleTree"
                node-key="id"
                no-connectors
                icon="chevron_right"
                selected-color="primary"
                :selected="selected"
                v-model:expanded="expanded"
                class="imc-tree"
                @update:selected="onSelect"
              >
                <template v-slot:default-header="prop">
                  <div class="row items-center no-wrap imc-tree__row">
                    <q-icon
                      v-if="prop.node.icon"
                      :name="prop.node.icon"
                      size="18px"
                      class="q-mr-xs"
                    />
                    <div class="column imc-tree__text">
                      <span
                        class="ellipsis imc-tree__label"
                        :class="{ 'text-weight-medium': prop.node.children?.length }"
                        >{{ prop.node.label }}</span
                      >
                      <span v-if="prop.node.match" class="ellipsis imc-tree__match">
                        {{ labelFor(prop.node.match.code) }} ·
                        {{ shortValue(prop.node.match.value) }}
                      </span>
                    </div>
                    <q-icon
                      v-if="prop.node.pending"
                      name="cloud_upload"
                      size="16px"
                      class="imc-pending"
                      aria-label="Cambios pendientes"
                    />
                    <q-icon
                      v-if="prop.node.attachmentCount"
                      name="attach_file"
                      size="16px"
                      class="imc-attach"
                      aria-label="Tiene adjuntos"
                    />
                    <q-space />
                    <span
                      v-if="prop.node.children?.length && !expanded.includes(prop.node.id)"
                      class="imc-count"
                    >
                      {{ prop.node.children.length }}
                    </span>
                    <q-icon v-else name="chevron_right" size="18px" class="imc-chevron" />
                  </div>
                </template>
              </q-tree>
            </template>
          </template>
        </div>
      </template>

      <template v-slot:after>
        <div ref="detailPane" class="imc-pane imc-pane--detail" :style="paneStyle">
          <div v-if="selected < 0" class="imc-empty">
            <q-icon name="touch_app" />
            <div class="text-subtitle1 q-mt-sm">Selecciona un registro de la lista</div>
            <div class="text-caption q-mt-xs">o crea uno nuevo</div>
          </div>
          <q-tab-panels
            v-model="selected"
            animated
            transition-prev="jump-up"
            transition-next="jump-up"
          >
            <q-tab-panel v-for="panel in panels" :key="panel.id" :name="panel.id">
              <div class="row items-center justify-between q-mb-md">
                <div class="column">
                  <div class="text-h6">
                    {{ panel.id !== 0 ? entryLabel || `${entityLabel} #${panel.id}` : newLabel }}
                  </div>
                  <div v-if="panel.id > 0 || panel.id < 0" class="text-caption">
                    <span class="text-grey-7">{{ entityLabel }} #{{ panel.id }}</span>
                    <span v-if="panel.pending" class="text-orange-8 q-ml-sm">
                      · pendiente de sincronizar
                    </span>
                    <span v-if="dirty" class="text-orange-8 q-ml-sm">· cambios sin guardar</span>
                  </div>
                </div>
                <q-btn
                  v-if="panel.id !== 0 && !readonly"
                  flat
                  round
                  dense
                  icon="more_vert"
                  aria-label="Más acciones"
                >
                  <q-menu anchor="bottom right" self="top right" auto-close>
                    <q-list dense style="min-width: 200px">
                      <q-item clickable v-close-popup @click="emit('duplicate')">
                        <q-item-section avatar>
                          <q-icon name="content_copy" />
                        </q-item-section>
                        <q-item-section>Duplicar {{ entityLabel.toLowerCase() }}</q-item-section>
                      </q-item>
                      <q-separator v-if="canDelete" />
                      <q-item v-if="canDelete" clickable v-close-popup @click="emit('delete')">
                        <q-item-section avatar>
                          <q-icon name="delete_outline" color="negative" />
                        </q-item-section>
                        <q-item-section>Eliminar {{ entityLabel.toLowerCase() }}</q-item-section>
                      </q-item>
                    </q-list>
                  </q-menu>
                </q-btn>
              </div>
              <q-form @submit="emit('submit')" @reset="emit('reset')" class="q-gutter-md">
                <slot />
                <div v-if="!readonly" class="row q-gutter-sm q-mt-md">
                  <q-btn label="Guardar" type="submit" color="primary" :loading="saving" />
                  <q-btn label="Descartar" type="reset" color="grey-9" flat />
                </div>
              </q-form>
            </q-tab-panel>
          </q-tab-panels>
        </div>
      </template>
    </q-splitter>

    <div v-else class="q-pa-md tree-pane">
      <div v-if="tree.length > 0" class="q-mb-md">
        <q-input
          v-model="query"
          dense
          outlined
          clearable
          placeholder="Buscar"
          :aria-label="`Buscar ${entityLabel.toLowerCase()}s`"
        >
          <template v-slot:prepend>
            <q-icon name="search" />
          </template>
        </q-input>
      </div>

      <div v-if="!loading && tree.length === 0" class="imc-empty">
        <q-icon name="inventory_2" />
        <div class="text-subtitle1 q-mt-sm q-mb-md">{{ emptyMessage }}</div>
        <q-btn
          v-if="!readonly"
          unelevated
          no-caps
          color="primary"
          label="Crear el primer registro"
          icon="add"
          @click="emit('create')"
        />
      </div>
      <template v-else>
        <div v-if="!visibleTree.length" class="text-grey-7">Nada coincide con «{{ query }}».</div>
        <template v-else>
          <div v-if="query" class="text-caption text-grey-7 q-mb-sm">
            {{ matchCount }} {{ matchCount === 1 ? 'coincidencia' : 'coincidencias' }}
          </div>

          <q-tree
            :key="treeVersion"
            :nodes="visibleTree"
            node-key="id"
            no-connectors
            icon="chevron_right"
            selected-color="primary"
            :selected="selected"
            v-model:expanded="expanded"
            class="imc-tree"
            @update:selected="onSelect"
          >
            <template v-slot:default-header="prop">
              <div class="row items-center no-wrap imc-tree__row">
                <div class="column imc-tree__text">
                  <span
                    class="ellipsis imc-tree__label"
                    :class="{ 'text-weight-medium': prop.node.children?.length }"
                    >{{ prop.node.label }}</span
                  >
                  <span v-if="prop.node.match" class="ellipsis imc-tree__match">
                    {{ labelFor(prop.node.match.code) }} ·
                    {{ shortValue(prop.node.match.value) }}
                  </span>
                </div>
                <q-icon
                  v-if="prop.node.pending"
                  name="cloud_upload"
                  size="16px"
                  class="imc-pending"
                  aria-label="Cambios pendientes"
                />
                <q-icon
                  v-if="prop.node.attachmentCount"
                  name="attach_file"
                  size="16px"
                  class="imc-attach"
                  aria-label="Tiene adjuntos"
                />
                <q-space />
                <span
                  v-if="prop.node.children?.length && !expanded.includes(prop.node.id)"
                  class="imc-count"
                >
                  {{ prop.node.children.length }}
                </span>
                <q-icon v-else name="chevron_right" size="18px" class="imc-chevron" />
              </div>
            </template>
          </q-tree>
        </template>
      </template>

      <q-page-sticky v-if="!readonly" position="bottom-right" :offset="[16, 16]">
        <div class="column items-end q-gutter-sm">
          <q-btn
            v-if="secondaryActionLabel"
            round
            unelevated
            icon="inventory_2"
            color="primary"
            class="imc-fab-mini"
            :aria-label="secondaryActionLabel"
            @click="emit('secondary-action')"
          >
            <q-tooltip>{{ secondaryActionLabel }}</q-tooltip>
          </q-btn>
          <q-btn
            round
            unelevated
            no-caps
            icon="add"
            :label="newLabel"
            color="primary"
            class="imc-fab"
            :aria-label="newLabel"
            @click="emit('create')"
          />
        </div>
      </q-page-sticky>
    </div>

    <q-dialog
      v-model="dialog"
      :maximized="$q.screen.lt.md"
      :persistent="dirty"
      transition-show="slide-up"
      transition-hide="slide-down"
    >
      <q-card class="dialog-card column no-wrap">
        <q-toolbar class="dialog-header q-px-md">
          <q-toolbar-title class="text-subtitle1 text-weight-medium ellipsis">
            {{ entryId !== 0 ? entryLabel || `${entityLabel} #${entryId}` : newLabel }}
          </q-toolbar-title>
          <q-btn
            v-if="entryId !== 0 && !readonly"
            icon="more_vert"
            flat
            round
            dense
            aria-label="Más acciones"
            class="q-mr-xs"
          >
            <q-menu anchor="bottom right" self="top right" auto-close>
              <q-list dense style="min-width: 200px">
                <q-item clickable v-close-popup @click="emit('duplicate')">
                  <q-item-section avatar>
                    <q-icon name="content_copy" />
                  </q-item-section>
                  <q-item-section>Duplicar {{ entityLabel.toLowerCase() }}</q-item-section>
                </q-item>
                <q-separator v-if="canDelete" />
                <q-item v-if="canDelete" clickable v-close-popup @click="emit('delete')">
                  <q-item-section avatar>
                    <q-icon name="delete_outline" color="negative" />
                  </q-item-section>
                  <q-item-section>Eliminar {{ entityLabel.toLowerCase() }}</q-item-section>
                </q-item>
              </q-list>
            </q-menu>
          </q-btn>
          <q-btn icon="close" flat round dense aria-label="Cerrar" @click="requestClose" />
        </q-toolbar>

        <q-form @submit="emit('submit')" @reset="emit('reset')" class="col column no-wrap">
          <q-card-section class="col q-pt-md dialog-body">
            <slot />
          </q-card-section>

          <div class="dialog-actions row items-center q-px-md q-py-sm">
            <span v-if="dirty" class="text-caption imc-unsaved">Cambios sin guardar</span>
            <q-space />
            <div class="row items-center q-gutter-x-sm">
              <q-btn v-if="!readonly" label="Descartar" color="grey-9" flat type="reset" />
              <q-btn
                v-if="!readonly"
                label="Guardar"
                color="primary"
                type="submit"
                :loading="saving"
                class="q-px-lg"
              />
            </div>
          </div>
        </q-form>
      </q-card>
    </q-dialog>
  </q-page>
</template>

<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue';
import { useQuasar } from 'quasar';
import type { TreeEntry } from '../composables/useTreeEditor';
import { useFeedback } from '../composables/useFeedback';
import { prettyLabel } from '../services/utilities';
import { countMatches, filterTree, shortValue } from '../services/search';

const feedback = useFeedback();

const props = withDefaults(
  defineProps<{
    tree: TreeEntry[];
    panels: TreeEntry[];
    entryId: number;
    treeVersion: number;
    loading: boolean;
    saving: boolean;
    emptyMessage: string;
    entityLabel?: string;
    entryLabel?: string;
    dirty?: boolean;
    readonly?: boolean;
    canDelete?: boolean;
    secondaryActionLabel?: string;
    attributeLabel?: ((code: string) => string) | undefined;
    createLabel?: string;
  }>(),
  {
    entityLabel: 'Ítem',
    entryLabel: '',
    dirty: false,
    readonly: false,
    canDelete: true,
    secondaryActionLabel: '',
    createLabel: '',
    attributeLabel: undefined,
  },
);

const emit = defineEmits<{
  select: [id: number];
  create: [];
  submit: [];
  reset: [];
  delete: [];
  duplicate: [];
  close: [];
  'secondary-action': [];
}>();

const selected = defineModel<number>('selected', { required: true });

const q = useQuasar();
const treePane = ref<HTMLElement | null>(null);
const detailPane = ref<HTMLElement | null>(null);
const paneStyle = ref<Record<string, string>>({});

function measurePanes(): void {
  const top =
    detailPane.value?.getBoundingClientRect().top ?? treePane.value?.getBoundingClientRect().top;
  if (top === undefined) return;
  const available = Math.max(240, window.innerHeight - top - 8);
  paneStyle.value = { height: `${available}px` };
}

onMounted(async () => {
  await nextTick();
  measurePanes();
  window.addEventListener('resize', measurePanes);
});

onBeforeUnmount(() => window.removeEventListener('resize', measurePanes));

watch(
  () => q.screen.gt.sm,
  (desktop) => {
    if (desktop) void nextTick(measurePanes);
  },
);

watch(
  () => props.entryId,
  () => nextTick(() => detailPane.value?.scrollTo({ top: 0 })),
);

const expanded = defineModel<number[]>('expanded', { required: true });
const splitter = defineModel<number>('splitter', { default: 40 });
const dialog = defineModel<boolean>('dialog', { default: false });

const query = ref('');

const newLabel = computed(() => props.createLabel || `Nuevo ${props.entityLabel.toLowerCase()}`);

function collectIds(nodes: TreeEntry[], acc: number[] = []): number[] {
  for (const node of nodes) {
    if ((node.children ?? []).length > 0) {
      acc.push(node.id);
      collectIds(node.children ?? [], acc);
    }
  }
  return acc;
}

function labelFor(code: string): string {
  return props.attributeLabel ? props.attributeLabel(code) : prettyLabel(code);
}

const visibleTree = computed(() => {
  const needle = query.value.trim().toLowerCase();
  return needle ? filterTree(props.tree, needle, labelFor) : props.tree;
});

const matchCount = computed(() => countMatches(visibleTree.value));

watch(visibleTree, (nodes) => {
  if (query.value.trim()) expanded.value = collectIds(nodes);
});

async function onSelect(id: number | null) {
  if (typeof id !== 'number') return;
  if (id !== props.entryId && props.dirty) {
    const discard = await feedback.confirmDiscard('Este registro tiene cambios sin guardar.');
    if (!discard) {
      selected.value = props.entryId;
      return;
    }
    emit('reset');
  }
  selected.value = id;
  emit('select', id);
}

async function requestClose() {
  if (props.dirty) {
    const discard = await feedback.confirmDiscard('Este registro tiene cambios sin guardar.');
    if (!discard) return;
    emit('reset');
  }
  dialog.value = false;
  emit('close');
}
</script>

<style scoped>
/* The desktop panes scroll independently: the tree can be two hundred rows long and the form still
   opens at its own top, in view. `overscroll-behavior` stops the page from taking over at the edge. */
.imc-pane {
  overflow-y: auto;
  overscroll-behavior: contain;
}

.tree-pane :deep(.q-tree__node-header) {
  min-height: 44px; /* comfortable tap target */
  align-items: center;
}

.imc-tree__row {
  flex: 1 1 auto;
  min-width: 0;
}

.imc-tree__text {
  min-width: 0;
}

.imc-tree__label {
  font-size: 15px;
}

.imc-tree__match {
  font-size: 12px;
  line-height: 16px;
  color: var(--imc-text-muted);
}

.imc-count {
  min-width: 22px;
  padding: 0 6px;
  border-radius: 11px;
  background: var(--imc-surface-sunken);
  color: var(--imc-text-muted);
  font-size: 12px;
  line-height: 20px;
  text-align: center;
}

.imc-chevron {
  color: var(--imc-text-soft);
}

.imc-attach {
  color: var(--imc-text-soft);
  margin-left: 6px;
}

.imc-pending {
  color: var(--imc-warning-text);
  margin-left: 6px;
}

.imc-unsaved {
  color: var(--imc-warning-text);
  font-weight: 500;
}

/* Sibling rows get a hairline; a parent row is tinted so the groups read as blocks. */
.imc-tree :deep(.q-tree__node + .q-tree__node) {
  border-top: 1px solid var(--imc-border);
}

.imc-tree :deep(.q-tree__node--parent > .q-tree__node-header) {
  background: var(--imc-surface-raised);
}

.imc-fab {
  padding-left: 18px;
  padding-right: 22px;
}

/* The compact twin of the FAB: same colour, small enough that both sit in the corner at 390px. */
.imc-fab-mini {
  width: 40px;
  height: 40px;
  min-height: 40px;
}

.tree-pane :deep(.q-tree__arrow) {
  padding: 8px 4px; /* the chevron is a target too */
  color: var(--imc-text-soft);
}

.dialog-card {
  width: 100%;
  max-height: 100vh;
}

@media (min-width: 1024px) {
  .dialog-card {
    min-width: 460px;
    max-height: 85vh;
  }
}

.dialog-header {
  border-bottom: 1px solid var(--imc-hairline);
  padding-top: calc(4px + env(safe-area-inset-top));
}

.dialog-body {
  overflow-y: auto;
  padding-bottom: 32px; /* the last row must clear the fixed footer */
}

/* Save stays reachable on a phone, whatever the form length. */
.dialog-actions {
  border-top: 1px solid var(--imc-hairline);
  background: var(--imc-surface);
  padding-bottom: calc(10px + env(safe-area-inset-bottom));
}
</style>

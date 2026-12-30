<template>
  <q-dialog
    :model-value="modelValue"
    :maximized="$q?.screen?.lt?.sm ?? false"
    transition-show="slide-up"
    transition-hide="slide-down"
    @update:model-value="(value: boolean) => emit('update:modelValue', value)"
  >
    <q-card class="pending-card column no-wrap" lang="es">
      <q-toolbar class="pending-card__header q-px-md">
        <q-toolbar-title class="text-subtitle1 text-weight-medium">
          Cambios pendientes
          <span v-if="intents.length > 0" class="text-caption text-grey-7"
            >({{ intents.length }})</span
          >
        </q-toolbar-title>
        <q-btn icon="close" flat round dense aria-label="Cerrar" @click="close" />
      </q-toolbar>

      <q-banner v-if="pausedEmail" dense class="bg-orange-1 text-orange-10">
        Volvé a iniciar sesión como {{ pausedEmail }} para reenviar los cambios.
      </q-banner>

      <q-banner v-if="notice" dense class="bg-blue-1 text-blue-10">
        {{ notice }}
      </q-banner>

      <q-card-section class="col pending-card__body">
        <div v-if="intents.length === 0" class="text-grey-7 q-pa-sm">
          No hay cambios pendientes.
        </div>
        <div v-else class="pending-list">
          <div v-for="intent in intents" :key="intent.id" class="pending-row">
            <div class="pending-row__main">
              <div class="pending-row__title">
                <span class="text-body2 text-weight-medium">{{ intentSubject(intent) }}</span>
                <span class="pending-row__action text-caption text-grey-7">
                  {{ intentActionLabel(intent.kind) }}
                </span>
              </div>
              <div class="pending-row__meta">
                <span class="pending-state" :class="`pending-state--${intent.status}`">
                  {{ statusLabel(intent.status) }}
                </span>
                <span v-if="intent.error" class="text-caption text-negative">
                  {{ intent.error }}
                </span>
              </div>
            </div>

            <div class="pending-row__actions">
              <template v-if="intent.status === 'conflict'">
                <q-btn
                  flat
                  no-caps
                  dense
                  color="primary"
                  label="Sobrescribir con mis cambios"
                  @click="emit('resolve', intent.id, 'mine')"
                />
                <q-btn
                  flat
                  no-caps
                  dense
                  color="grey-8"
                  label="Quedarme con la versión del servidor"
                  @click="emit('resolve', intent.id, 'theirs')"
                />
                <q-btn
                  flat
                  no-caps
                  dense
                  color="primary"
                  label="Ver diferencias"
                  @click="toggle(intent.id)"
                />
              </template>
              <template v-else>
                <q-btn
                  flat
                  no-caps
                  dense
                  color="primary"
                  label="Reintentar"
                  @click="emit('retry', intent.id)"
                />
                <q-btn
                  flat
                  no-caps
                  dense
                  color="negative"
                  label="Descartar"
                  @click="emit('discard', intent.id)"
                />
              </template>
            </div>

            <div v-if="expanded[intent.id]" class="pending-diff">
              <div class="pending-diff__col">
                <div class="imc-section__title">Mis cambios</div>
                <div class="pending-diff__field">
                  Nombre: {{ localItemOfIntent(intent)?.label ?? '—' }}
                </div>
                <div
                  v-for="entry in attributesOf(localItemOfIntent(intent)?.attributes)"
                  :key="`mine-${entry.code}`"
                  class="pending-diff__field"
                >
                  {{ entry.code }}: {{ entry.value }}
                </div>
              </div>
              <div class="pending-diff__col">
                <div class="imc-section__title">Versión del servidor</div>
                <div class="pending-diff__field">Nombre: {{ intent.current?.label ?? '—' }}</div>
                <div
                  v-for="entry in attributesOf(intent.current?.attributes)"
                  :key="`theirs-${entry.code}`"
                  class="pending-diff__field"
                >
                  {{ entry.code }}: {{ entry.value }}
                </div>
              </div>
            </div>
          </div>
        </div>
      </q-card-section>

      <div v-if="intents.length > 0" class="pending-card__actions row items-center q-px-md q-py-sm">
        <q-btn flat no-caps dense color="negative" label="Vaciar cola" @click="emit('clear')" />
        <q-space />
        <q-btn
          flat
          no-caps
          dense
          color="primary"
          label="Sincronizar"
          :loading="syncing"
          @click="emit('sync')"
        />
      </div>
    </q-card>
  </q-dialog>
</template>

<script setup lang="ts">
import { reactive } from 'vue';
import { useQuasar } from 'quasar';
import { asText } from '../services/utilities';
import {
  intentActionLabel,
  intentSubject,
  localItemOfIntent,
  type IntentStatus,
  type OutboxIntent,
} from '../offline';

withDefaults(
  defineProps<{
    modelValue: boolean;
    intents: OutboxIntent[];
    pausedEmail?: string | null;
    notice?: string | null;
    syncing?: boolean;
  }>(),
  {
    pausedEmail: null,
    notice: null,
    syncing: false,
  },
);
const emit = defineEmits<{
  'update:modelValue': [value: boolean];
  retry: [id: string];
  discard: [id: string];
  resolve: [id: string, choice: 'mine' | 'theirs'];
  clear: [];
  sync: [];
}>();

const $q = useQuasar();
const expanded = reactive<Record<string, boolean>>({});

function toggle(id: string): void {
  expanded[id] = !expanded[id];
}

function close(): void {
  emit('update:modelValue', false);
}

function statusLabel(status: IntentStatus): string {
  if (status === 'conflict') return 'Conflicto';
  if (status === 'failed') return 'Error';
  return 'Pendiente';
}

function attributesOf(raw: string | null | undefined): { code: string; value: string }[] {
  if (!raw) return [];
  try {
    const parsed: unknown = JSON.parse(raw);
    if (!parsed || typeof parsed !== 'object') return [];
    return Object.entries(parsed as Record<string, unknown>).map(([code, value]) => ({
      code,
      value: asText(value),
    }));
  } catch {
    return [];
  }
}
</script>

<style scoped>
.pending-card {
  width: 100%;
  max-height: 100vh;
}

@media (min-width: 1024px) {
  .pending-card {
    min-width: 520px;
    max-height: 85vh;
  }
}

.pending-card__header {
  border-bottom: 1px solid var(--imc-hairline);
  padding-top: calc(4px + env(safe-area-inset-top));
}

.pending-card__body {
  overflow-y: auto;
  overscroll-behavior: contain;
}

.pending-card__actions {
  border-top: 1px solid var(--imc-hairline);
  background: var(--imc-surface);
  padding-bottom: calc(10px + env(safe-area-inset-bottom));
}

.pending-list {
  display: grid;
  row-gap: 6px;
}

.pending-row {
  padding: 10px 0;
  border-bottom: 1px solid var(--imc-hairline);
}

.pending-row:last-child {
  border-bottom: 0;
}

.pending-row__title {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: baseline;
}

.pending-row__meta {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  margin-top: 4px;
}

.pending-row__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
  margin-top: 6px;
}

.pending-state {
  padding: 1px 8px;
  border-radius: 10px;
  font-size: 12px;
  font-weight: 600;
  background: var(--imc-warning-bg);
  color: var(--imc-warning-text);
}

.pending-state--failed {
  background: var(--imc-danger-bg);
  color: var(--imc-danger-text);
}

.pending-state--conflict {
  background: rgba(156, 39, 176, 0.14);
  color: #7b1fa2;
}

.pending-diff {
  display: grid;
  grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
  gap: 12px;
  margin-top: 10px;
  padding: 10px;
  border-radius: 6px;
  background: var(--imc-surface-sunken);
}

.pending-diff__col {
  min-width: 0;
}

.pending-diff__field {
  font-size: 13px;
  overflow-wrap: anywhere;
}
</style>

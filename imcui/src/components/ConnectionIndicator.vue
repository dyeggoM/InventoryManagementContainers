<template>
  <button
    type="button"
    class="connection-indicator"
    :class="{
      'connection-indicator--offline': !online,
      'connection-indicator--pending': pendingCount > 0,
    }"
    :data-state="state"
    :aria-label="summary"
    @click="emit('open-pending')"
  >
    <q-icon :name="icon" size="18px" aria-hidden="true" />
    <span class="connection-indicator__text">{{ connectionLabel }}</span>
    <span v-if="pendingCount > 0" class="connection-indicator__pending">{{ pendingLabel }}</span>
  </button>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { formatTimestamp } from '../services/utilities';

const props = withDefaults(
  defineProps<{
    online: boolean;
    snapshotAt?: string | null;
    pendingCount?: number;
    pausedEmail?: string | null;
  }>(),
  {
    snapshotAt: null,
    pendingCount: 0,
    pausedEmail: null,
  },
);

const emit = defineEmits<{
  'open-pending': [];
}>();

const connectionLabel = computed(() => {
  if (props.pausedEmail) return `Volvé a iniciar sesión como ${props.pausedEmail}`;
  if (props.online) return 'En línea';
  if (props.snapshotAt) return `Sin conexión · datos del ${formatTimestamp(props.snapshotAt)}`;
  return 'Sin conexión · sin datos cargados';
});

const pendingLabel = computed(() =>
  props.pendingCount === 1 ? '1 cambio pendiente' : `${props.pendingCount} cambios pendientes`,
);

const state = computed(() => {
  if (props.pausedEmail) return 'paused';
  if (props.pendingCount > 0) return 'pending';
  return props.online ? 'online' : 'offline';
});

const icon = computed(() => {
  if (props.pausedEmail) return 'lock';
  if (props.pendingCount > 0) return 'cloud_upload';
  return props.online ? 'cloud_done' : 'cloud_off';
});

const summary = computed(() =>
  props.pendingCount > 0
    ? `${connectionLabel.value} · ${pendingLabel.value}`
    : connectionLabel.value,
);
</script>

<style scoped>
.connection-indicator {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  min-height: 36px;
  padding: 4px 10px;
  border: 0;
  border-radius: 18px;
  background: rgba(255, 255, 255, 0.14);
  color: inherit;
  font: inherit;
  font-size: 13px;
  cursor: pointer;
  max-width: 100%;
}

.connection-indicator--offline {
  background: rgba(255, 152, 0, 0.28);
}

.connection-indicator--pending {
  background: rgba(255, 193, 7, 0.3);
}

.connection-indicator__text {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.connection-indicator__pending {
  padding: 1px 8px;
  border-radius: 10px;
  background: rgba(0, 0, 0, 0.22);
  font-weight: 600;
  white-space: nowrap;
}
</style>

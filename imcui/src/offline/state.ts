import { computed, ref } from 'vue';
import { getStoredToken } from '../services/session';
import { currentSession } from './context';
import type { OutboxIntent } from './types';

export const online = ref(browserOnline());
export const serverReachable = ref(true);
export const snapshotAt = ref<string | null>(null);
export const queue = ref<OutboxIntent[]>([]);
export const paused = ref<{ email: string } | null>(null);
export const syncing = ref(false);
export const lastSyncError = ref<string | null>(null);
export const sessionNotice = ref<string | null>(null);

export function browserOnline(): boolean {
  if (typeof navigator === 'undefined') return true;
  return navigator.onLine !== false;
}

export function setOnline(value: boolean): void {
  online.value = value;
}

export function markServerReachable(): void {
  serverReachable.value = true;
  online.value = browserOnline();
}

export function markServerUnreachable(): void {
  serverReachable.value = false;
}

export function isOfflineNow(): boolean {
  if (!browserOnline()) return true;
  return !serverReachable.value;
}

export function resetTransientState(): void {
  online.value = browserOnline();
  serverReachable.value = true;
  snapshotAt.value = null;
  queue.value = [];
  paused.value = null;
  syncing.value = false;
  lastSyncError.value = null;
  sessionNotice.value = null;
}

export function belongsToSession(intent: OutboxIntent): boolean {
  const token = getStoredToken();
  const session = token ? currentSession() : null;
  if (!session) return true;
  return intent.orgId === session.orgId && intent.userId === session.userId;
}

export const visibleQueue = computed(() => queue.value.filter(belongsToSession));

export const pendingCount = computed(() => visibleQueue.value.length);

export const conflicts = computed(() =>
  visibleQueue.value.filter((intent) => intent.status === 'conflict'),
);

export const failedIntents = computed(() =>
  visibleQueue.value.filter((intent) => intent.status === 'failed'),
);

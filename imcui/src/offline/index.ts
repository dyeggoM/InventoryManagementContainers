import { currentSession } from './context';
import {
  clearOfflineData,
  closeDatabase,
  getMeta,
  outboxAll,
  outboxDelete,
  updateMeta,
} from './db';
import {
  clearQueue,
  discardIntent,
  queueConstantCreate,
  queueDetachChild,
  queueItemCreate,
  queueItemDelete,
  queueItemUpdate,
  queueMoveChildren,
  intentActionLabel,
  intentSubject,
  localItemOfIntent,
  newIntentId,
  recomputePendingFlags,
  refreshQueueFromDb,
  retryIntent,
} from './outbox';
import {
  OfflineDataError,
  cacheServerConstant,
  cacheServerItem,
  clearSessionSnapshot,
  loadOfflineMeta,
  patchCachedItem,
  patchCachedItemsParent,
  readCachedAttachments,
  readConstantsByGroupFromCache,
  readConstantsFromCache,
  readItemFromCache,
  readItemsFromCache,
  refreshSnapshot,
  removeCachedConstant,
  removeCachedItem,
  saveConstantsSnapshot,
  saveItemsSnapshot,
  updateCachedItemAttachments,
} from './snapshot';
import {
  browserOnline,
  conflicts,
  failedIntents,
  isOfflineNow,
  lastSyncError,
  markServerReachable,
  markServerUnreachable,
  online,
  paused,
  pendingCount,
  queue,
  resetTransientState,
  serverReachable,
  sessionNotice,
  setOnline,
  snapshotAt,
  syncing,
  visibleQueue,
} from './state';
import { resolveConflict, syncNow } from './sync';

export type {
  CachedConstant,
  CachedItem,
  IntentKind,
  IntentPayload,
  IntentStatus,
  MetaRecord,
  OutboxIntent,
} from './types';

export {
  cacheServerConstant,
  cacheServerItem,
  clearOfflineData,
  clearQueue,
  clearSessionSnapshot,
  closeDatabase,
  conflicts,
  discardIntent,
  failedIntents,
  getMeta,
  intentActionLabel,
  intentSubject,
  isOfflineNow,
  lastSyncError,
  localItemOfIntent,
  markServerReachable,
  markServerUnreachable,
  newIntentId,
  OfflineDataError,
  online,
  patchCachedItem,
  patchCachedItemsParent,
  paused,
  pendingCount,
  queue,
  queueConstantCreate,
  queueDetachChild,
  queueItemCreate,
  queueItemDelete,
  queueItemUpdate,
  queueMoveChildren,
  readCachedAttachments,
  readConstantsByGroupFromCache,
  readConstantsFromCache,
  readItemFromCache,
  readItemsFromCache,
  recomputePendingFlags,
  refreshQueueFromDb,
  refreshSnapshot,
  removeCachedConstant,
  removeCachedItem,
  resetTransientState,
  resolveConflict,
  retryIntent,
  saveConstantsSnapshot,
  saveItemsSnapshot,
  serverReachable,
  sessionNotice,
  setOnline,
  snapshotAt,
  syncNow,
  syncing,
  updateCachedItemAttachments,
  updateMeta,
  visibleQueue,
};

export function isOffline(): boolean {
  return isOfflineNow();
}

export { discardIntent as discard, retryIntent as retry };

export function isBrowserOnline(): boolean {
  return browserOnline();
}

let initialized = false;

export async function loadOfflineState(): Promise<void> {
  if (typeof indexedDB === 'undefined') return;
  try {
    await loadOfflineMeta();
    const meta = await getMeta();
    paused.value = meta?.pausedEmail ? { email: meta.pausedEmail } : null;
    await refreshQueueFromDb();
  } catch {
    return;
  }
}

export async function onSessionChanged(): Promise<void> {
  if (typeof indexedDB === 'undefined') return;
  try {
    const session = currentSession();
    const meta = await getMeta();
    if (!session) {
      if (meta?.snapshotAt || (meta?.orgId ?? meta?.userId)) await clearSessionSnapshot();
    } else if (meta && (meta.orgId !== session.orgId || meta.userId !== session.userId)) {
      await clearSessionSnapshot();
    }
    if (session) {
      const intents = await outboxAll();
      const foreign = intents.filter(
        (intent) => intent.orgId !== session.orgId || intent.userId !== session.userId,
      );
      if (foreign.length > 0) {
        for (const intent of foreign) await outboxDelete(intent.id);
        sessionNotice.value =
          foreign.length === 1
            ? 'Se descartó 1 cambio pendiente de otra cuenta.'
            : `Se descartaron ${foreign.length} cambios pendientes de otra cuenta.`;
      }
    }
    await loadOfflineMeta();
    if (meta?.pausedEmail) {
      paused.value = null;
      await updateMeta({ pausedEmail: null });
    }
    await refreshQueueFromDb();
    if (browserOnline() && pendingCount.value > 0) void syncNow();
  } catch {
    return;
  }
}

export function initOffline(): void {
  if (initialized || typeof window === 'undefined') return;
  initialized = true;
  online.value = browserOnline();
  window.addEventListener('online', () => {
    online.value = true;
    markServerReachable();
    void syncNow();
  });
  window.addEventListener('offline', () => {
    online.value = false;
  });
  document.addEventListener('visibilitychange', () => {
    if (document.visibilityState === 'visible') void syncNow();
  });
  window.addEventListener('focus', () => {
    void syncNow();
  });
  void loadOfflineState().then(() => {
    if (browserOnline() && pendingCount.value > 0) void syncNow();
  });
}

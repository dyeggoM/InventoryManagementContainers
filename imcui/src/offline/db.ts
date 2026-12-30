import type { CachedConstant, CachedItem, MetaRecord, OutboxIntent } from './types';

const DB_NAME = 'imc-offline';
const DB_VERSION = 1;

let dbPromise: Promise<IDBDatabase> | null = null;

export function hasIndexedDb(): boolean {
  return typeof indexedDB !== 'undefined' && indexedDB !== null;
}

function openDb(): Promise<IDBDatabase> {
  if (!hasIndexedDb()) {
    return Promise.reject(new Error('IndexedDB no está disponible.'));
  }
  if (!dbPromise) {
    dbPromise = new Promise<IDBDatabase>((resolve, reject) => {
      const request = indexedDB.open(DB_NAME, DB_VERSION);
      request.onupgradeneeded = () => {
        const db = request.result;
        if (!db.objectStoreNames.contains('meta')) db.createObjectStore('meta', { keyPath: 'id' });
        if (!db.objectStoreNames.contains('items'))
          db.createObjectStore('items', { keyPath: 'id' });
        if (!db.objectStoreNames.contains('constants')) {
          db.createObjectStore('constants', { keyPath: 'id' });
        }
        if (!db.objectStoreNames.contains('outbox')) {
          const outbox = db.createObjectStore('outbox', { keyPath: 'seq', autoIncrement: true });
          outbox.createIndex('id', 'id', { unique: true });
        }
      };
      request.onsuccess = () => resolve(request.result);
      request.onerror = () => {
        dbPromise = null;
        reject(request.error ?? new Error('No se pudo abrir IndexedDB.'));
      };
      request.onblocked = () => {
        dbPromise = null;
        reject(new Error('IndexedDB está bloqueado por otra pestaña.'));
      };
    });
  }
  return dbPromise;
}

function requestResult<T>(request: IDBRequest<T>): Promise<T> {
  return new Promise((resolve, reject) => {
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error ?? new Error('Error de IndexedDB.'));
  });
}

function transactionDone(transaction: IDBTransaction): Promise<void> {
  return new Promise((resolve, reject) => {
    transaction.oncomplete = () => resolve();
    transaction.onerror = () => reject(transaction.error ?? new Error('Error de IndexedDB.'));
    transaction.onabort = () => reject(transaction.error ?? new Error('Transacción cancelada.'));
  });
}

async function withStore<T>(
  storeName: string,
  mode: IDBTransactionMode,
  action: (store: IDBObjectStore) => Promise<T>,
): Promise<T> {
  const db = await openDb();
  const transaction = db.transaction(storeName, mode);
  const store = transaction.objectStore(storeName);
  const result = await action(store);
  await transactionDone(transaction);
  return result;
}

async function withStores<T>(
  storeNames: string[],
  mode: IDBTransactionMode,
  action: (stores: Record<string, IDBObjectStore>) => Promise<T>,
): Promise<T> {
  const db = await openDb();
  const transaction = db.transaction(storeNames, mode);
  const stores: Record<string, IDBObjectStore> = {};
  for (const name of storeNames) stores[name] = transaction.objectStore(name);
  const result = await action(stores);
  await transactionDone(transaction);
  return result;
}

export async function getMeta(): Promise<MetaRecord | undefined> {
  return withStore('meta', 'readonly', (store) =>
    requestResult(store.get('current') as IDBRequest<MetaRecord | undefined>),
  );
}

export async function putMeta(meta: MetaRecord): Promise<void> {
  await withStore('meta', 'readwrite', async (store) => {
    await requestResult(store.put({ ...meta, id: 'current' }));
  });
}

export async function updateMeta(patch: Partial<MetaRecord>): Promise<MetaRecord> {
  const current = (await getMeta()) ?? { id: 'current' };
  const next: MetaRecord = { ...current, ...patch, id: 'current' };
  await putMeta(next);
  return next;
}

export async function allocateTempCounter(): Promise<number> {
  return withStores(['meta'], 'readwrite', async (stores) => {
    const store = stores.meta!;
    const current = (await requestResult(
      store.get('current') as IDBRequest<MetaRecord | undefined>,
    )) ?? { id: 'current' };
    const next = (current.tempCounter ?? 0) - 1;
    await requestResult(store.put({ ...current, id: 'current', tempCounter: next }));
    return next;
  });
}

export async function itemsAll(): Promise<CachedItem[]> {
  return withStore('items', 'readonly', (store) =>
    requestResult(store.getAll() as IDBRequest<CachedItem[]>),
  );
}

export async function itemGet(id: number): Promise<CachedItem | undefined> {
  return withStore('items', 'readonly', (store) =>
    requestResult(store.get(id) as IDBRequest<CachedItem | undefined>),
  );
}

export async function itemGetInOrg(id: number, orgId: string): Promise<CachedItem | undefined> {
  const record = await itemGet(id);
  return record && record.orgId === orgId ? record : undefined;
}

export async function itemPut(record: CachedItem): Promise<void> {
  await withStore('items', 'readwrite', async (store) => {
    await requestResult(store.put(record));
  });
}

export async function itemDelete(id: number): Promise<void> {
  await withStore('items', 'readwrite', async (store) => {
    await requestResult(store.delete(id));
  });
}

export async function itemsReplace(records: CachedItem[]): Promise<void> {
  await withStores(['items'], 'readwrite', async (stores) => {
    const store = stores.items!;
    await requestResult(store.clear());
    for (const record of records) await requestResult(store.put(record));
  });
}

export async function constantsAll(): Promise<CachedConstant[]> {
  return withStore('constants', 'readonly', (store) =>
    requestResult(store.getAll() as IDBRequest<CachedConstant[]>),
  );
}

export async function constantGet(id: number): Promise<CachedConstant | undefined> {
  return withStore('constants', 'readonly', (store) =>
    requestResult(store.get(id) as IDBRequest<CachedConstant | undefined>),
  );
}

export async function constantGetInOrg(
  id: number,
  orgId: string,
): Promise<CachedConstant | undefined> {
  const record = await constantGet(id);
  return record && record.orgId === orgId ? record : undefined;
}

export async function constantPut(record: CachedConstant): Promise<void> {
  await withStore('constants', 'readwrite', async (store) => {
    await requestResult(store.put(record));
  });
}

export async function constantDelete(id: number): Promise<void> {
  await withStore('constants', 'readwrite', async (store) => {
    await requestResult(store.delete(id));
  });
}

export async function constantsReplace(records: CachedConstant[]): Promise<void> {
  await withStores(['constants'], 'readwrite', async (stores) => {
    const store = stores.constants!;
    await requestResult(store.clear());
    for (const record of records) await requestResult(store.put(record));
  });
}

export async function outboxAll(): Promise<OutboxIntent[]> {
  const rows = await withStore('outbox', 'readonly', (store) =>
    requestResult(store.getAll() as IDBRequest<OutboxIntent[]>),
  );
  return rows.toSorted((left, right) => (left.seq ?? 0) - (right.seq ?? 0));
}

export async function outboxAdd(intent: OutboxIntent): Promise<OutboxIntent> {
  return withStores(['outbox'], 'readwrite', async (stores) => {
    const store = stores.outbox!;
    const seq = await requestResult(store.add(intent));
    return { ...intent, seq: Number(seq) };
  });
}

export async function outboxGet(id: string): Promise<OutboxIntent | undefined> {
  return withStore('outbox', 'readonly', async (store) => {
    const index = store.index('id');
    return requestResult(index.get(id) as IDBRequest<OutboxIntent | undefined>);
  });
}

export async function outboxPut(intent: OutboxIntent): Promise<void> {
  await withStore('outbox', 'readwrite', async (store) => {
    const index = store.index('id');
    const existing = await requestResult(
      index.get(intent.id) as IDBRequest<OutboxIntent | undefined>,
    );
    if (!existing) return;
    await requestResult(store.put({ ...intent, seq: existing.seq }));
  });
}

export async function outboxDelete(id: string): Promise<void> {
  await withStore('outbox', 'readwrite', async (store) => {
    const index = store.index('id');
    const row = await requestResult(index.get(id) as IDBRequest<OutboxIntent | undefined>);
    if (row?.seq !== undefined) await requestResult(store.delete(row.seq));
  });
}

export async function outboxClear(): Promise<void> {
  await withStore('outbox', 'readwrite', async (store) => {
    await requestResult(store.clear());
  });
}

export async function clearOfflineData(): Promise<void> {
  if (!hasIndexedDb()) return;
  await withStores(['meta', 'items', 'constants', 'outbox'], 'readwrite', async (stores) => {
    for (const store of Object.values(stores)) await requestResult(store.clear());
  });
}

export async function acquireSyncLease(
  owner: string,
  now: number,
  durationMs: number,
): Promise<boolean> {
  return withStore('meta', 'readwrite', async (store) => {
    const current = (await requestResult(
      store.get('current') as IDBRequest<MetaRecord | undefined>,
    )) ?? {
      id: 'current' as const,
    };
    const lease = current.syncLease;
    if (lease && lease.owner !== owner && lease.expiresAt > now) return false;
    await requestResult(
      store.put({ ...current, id: 'current', syncLease: { owner, expiresAt: now + durationMs } }),
    );
    return true;
  });
}

export async function renewSyncLease(
  owner: string,
  now: number,
  durationMs: number,
): Promise<void> {
  await withStore('meta', 'readwrite', async (store) => {
    const current = await requestResult(store.get('current') as IDBRequest<MetaRecord | undefined>);
    if (!current || current.syncLease?.owner !== owner) return;
    await requestResult(
      store.put({ ...current, id: 'current', syncLease: { owner, expiresAt: now + durationMs } }),
    );
  });
}

export async function releaseSyncLease(owner: string): Promise<void> {
  await withStore('meta', 'readwrite', async (store) => {
    const current = await requestResult(store.get('current') as IDBRequest<MetaRecord | undefined>);
    if (!current || current.syncLease?.owner !== owner) return;
    await requestResult(store.put({ ...current, id: 'current', syncLease: undefined }));
  });
}

export function closeDatabase(): void {
  if (!dbPromise) return;
  void dbPromise.then((db) => db.close()).catch(() => undefined);
  dbPromise = null;
}

import 'fake-indexeddb/auto';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { ACCESS_TOKEN_KEY } from '../services/session';
import { setLoginRedirect } from '../services/api';
import { attachmentsService } from '../services/attachment';
import { constantsService } from '../services/constants';
import { itemsService, type Item } from '../services/items';
import {
  clearOfflineData,
  conflicts,
  discardIntent,
  isOffline,
  paused,
  pendingCount,
  queue,
  refreshSnapshot,
  resolveConflict,
  resetTransientState,
  saveItemsSnapshot,
  sessionNotice,
  snapshotAt,
  syncNow,
  onSessionChanged,
} from './index';
import {
  acquireSyncLease,
  constantsAll,
  getMeta,
  itemGet,
  itemPut,
  itemsAll,
  outboxAll,
  outboxDelete,
  outboxGet,
  outboxPut,
  updateMeta,
} from './db';
import { assertCanQueue } from './context';

interface FetchCall {
  url: string;
  method: string;
  headers: Record<string, string>;
  body: unknown;
}

function jsonResponse(body: unknown, status = 200): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    statusText: status === 204 ? 'No Content' : String(status),
    json: () => (status === 204 ? Promise.reject(new Error('no body')) : Promise.resolve(body)),
  } as unknown as Response;
}

function captureFetch(handler: (call: FetchCall) => Response | Promise<Response>): FetchCall[] {
  const calls: FetchCall[] = [];
  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: string, init?: RequestInit) => {
      const url = String(input);
      const method = init?.method ?? 'GET';
      const headers = { ...((init?.headers as Record<string, string> | undefined) ?? {}) };
      let body: unknown;
      if (typeof init?.body === 'string' && init.body.length > 0) {
        try {
          body = JSON.parse(init.body);
        } catch {
          body = init.body;
        }
      }
      const call = { url, method, headers, body };
      calls.push(call);
      return handler(call);
    }),
  );
  return calls;
}

function makeToken(claims: Record<string, unknown>): string {
  const encode = (value: object) =>
    btoa(JSON.stringify(value)).replace(/\+/g, '-').replaceAll('/', '_').replace(/=+$/, '');
  return `${encode({ alg: 'HS256', typ: 'JWT' })}.${encode(claims)}.signature`;
}

function setToken(claims: Record<string, unknown> = {}): void {
  const token = makeToken({
    sub: 'u-1',
    email: 'alice@imc.test',
    role: ['admin'],
    org: '7',
    exp: Math.floor(Date.now() / 1000) + 3600,
    ...claims,
  });
  localStorage.setItem(ACCESS_TOKEN_KEY, token);
}

function setOnline(value: boolean): void {
  Object.defineProperty(window.navigator, 'onLine', { value, configurable: true });
}

const UPDATED_5 = '2026-01-01T10:00:00.1234567Z';
const UPDATED_6 = '2026-01-01T10:00:01.1234567Z';
const UPDATED_C = '2026-01-01T11:00:00.1234567Z';
const UPDATED_REFRESH = '2026-05-01T00:00:00.0000000Z';

function itemDto(overrides: Partial<Item> = {}): Item {
  return {
    id: 0,
    label: '',
    icon: '',
    children: [],
    parentId: null,
    attributes: '{}',
    attachments: [],
    attachmentCount: 0,
    updatedAt: UPDATED_5,
    ...overrides,
  };
}

function itemsResponse() {
  const piece = itemDto({ id: 6, label: 'Piece', parentId: 5, updatedAt: UPDATED_6 });
  const set = itemDto({
    id: 5,
    label: 'Set',
    attributes: '{"Type":"Set"}',
    attachments: [{ id: 9, itemId: 5, type: 'Photo', fileName: 'a.jpg', filePath: 'files/a.jpg' }],
    attachmentCount: 1,
    updatedAt: UPDATED_5,
    children: [piece],
  });
  return {
    tree: [set],
    panels: [
      { ...set, children: [] },
      { ...piece, children: [] },
    ],
  };
}

function constantsResponse() {
  const typeDef = {
    id: 10,
    code: 'Type',
    label: 'Tipo',
    icon: '',
    children: [],
    sortOrder: 1,
    group: 'Attribute',
    parentId: null,
    description: '',
    dataType: 'Text',
    updatedAt: UPDATED_C,
  };
  const typeSet = {
    id: 11,
    code: 'Set',
    label: 'Conjunto',
    icon: '',
    children: [],
    sortOrder: 1,
    group: 'Type',
    parentId: 10,
    description: '',
    dataType: null,
    updatedAt: UPDATED_C,
  };
  const photo = {
    id: 12,
    code: 'Photo',
    label: 'Foto',
    icon: '',
    children: [],
    sortOrder: 1,
    group: 'AttachmentType',
    parentId: 10,
    description: '',
    dataType: null,
    updatedAt: UPDATED_C,
  };
  return {
    tree: [{ ...typeDef, children: [] }],
    panels: [typeDef, typeSet, photo],
  };
}

function blankItem(overrides: Partial<Item> = {}): Item {
  return {
    id: 0,
    label: '',
    icon: '',
    children: [],
    parentId: null,
    attributes: '{}',
    attachments: [],
    parent: undefined,
    ...overrides,
  };
}

async function seedSnapshot(): Promise<void> {
  setToken();
  captureFetch((call) => {
    if (call.url.endsWith('/api/item')) return jsonResponse(itemsResponse());
    if (call.url.endsWith('/api/constants')) return jsonResponse(constantsResponse());
    throw new Error(`unexpected ${call.url}`);
  });
  await refreshSnapshot();
}

function routeSnapshotAnd(handler: (call: FetchCall) => Response | Promise<Response>): FetchCall[] {
  return captureFetch((call) => {
    if (call.url.endsWith('/api/item') && call.method === 'GET') {
      return jsonResponse(itemsResponse());
    }
    if (call.url.endsWith('/api/constants') && call.method === 'GET') {
      return jsonResponse(constantsResponse());
    }
    return handler(call);
  });
}

describe('offline snapshot and reads', () => {
  beforeEach(async () => {
    localStorage.clear();
    vi.unstubAllGlobals();
    setLoginRedirect(() => undefined);
    setOnline(true);
    await clearOfflineData();
    resetTransientState();
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    setOnline(true);
  });

  it('saves the snapshot online and reconstructs the same tree and catalogue offline', async () => {
    await seedSnapshot();
    expect(snapshotAt.value).not.toBeNull();

    setOnline(false);
    const items = await itemsService.getAll();
    expect(items.tree.map((node) => node.label)).toEqual(['Set']);
    expect(items.tree[0]!.children.map((node) => node.label)).toEqual(['Piece']);
    expect(items.tree[0]!.updatedAt).toBe(UPDATED_5);
    expect(items.tree[0]!.attachments).toHaveLength(1);
    expect(items.panels.map((node) => node.id).toSorted((a, b) => a - b)).toEqual([5, 6]);

    const constants = await constantsService.getAll();
    expect(constants.panels.find((row) => row.code === 'Type')?.label).toBe('Tipo');
    const group = await constantsService.getByGroup('AttachmentType');
    expect(group.map((row) => row.code)).toEqual(['Photo']);

    const attachments = await attachmentsService.getAllByItemId(5);
    expect(attachments.map((row) => row.fileName)).toEqual(['a.jpg']);
  });

  it('falls back to the cache when fetch is rejected although the browser says online', async () => {
    await seedSnapshot();
    captureFetch(() => {
      throw new TypeError('Failed to fetch');
    });

    const items = await itemsService.getAll();

    expect(items.tree[0]!.label).toBe('Set');
    expect(isOffline()).toBe(true);
  });

  it('reports a clear message when offline without a snapshot', async () => {
    setToken();
    setOnline(false);

    await expect(itemsService.getAll()).rejects.toThrow(/sin conexión y sin datos cargados/i);
  });
});

describe('offline outbox and replay', () => {
  beforeEach(async () => {
    localStorage.clear();
    vi.unstubAllGlobals();
    setLoginRedirect(() => undefined);
    setOnline(true);
    await clearOfflineData();
    resetTransientState();
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    setOnline(true);
  });

  it('creates offline with negative ids and replays with idempotency, remapping children', async () => {
    await seedSnapshot();
    setOnline(false);

    const created = await itemsService.create(blankItem({ label: 'Offline set', parentId: 5 }));
    expect(created.id).toBeLessThan(0);
    expect(created.pending).toBe(true);

    const child = await itemsService.create(
      blankItem({ label: 'Offline child', parentId: created.id }),
    );
    expect(child.id).toBeLessThan(0);
    expect(child.id).not.toBe(created.id);

    const intents = await outboxAll();
    expect(intents).toHaveLength(2);
    const firstKey = intents[0]!.id;
    const secondKey = intents[1]!.id;
    expect(pendingCount.value).toBe(2);

    setOnline(true);
    let nextId = 101;
    const calls = routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/item') && call.method === 'POST') {
        const body = call.body as Item;
        return jsonResponse({
          ...body,
          id: nextId++,
          children: [],
          updatedAt: '2026-02-01T00:00:00.0000000Z',
        });
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(2);
    expect(calls[0]!.headers['Idempotency-Key']).toBe(firstKey);
    expect(calls[1]!.headers['Idempotency-Key']).toBe(secondKey);
    expect((calls[0]!.body as Item).parentId).toBe(5);
    expect((calls[1]!.body as Item).parentId).toBe(101);

    expect(await outboxAll()).toHaveLength(0);
    expect(pendingCount.value).toBe(0);
    const records = await itemsAll();
    expect(records.find((row) => row.id === 101)?.label).toBe('Offline set');
    expect(records.find((row) => row.id === 102)?.parentId).toBe(101);
    expect(records.every((row) => row.pending === false)).toBe(true);
    expect(records.some((row) => row.id < 0)).toBe(false);
  });

  it('sends expectedUpdatedAt when replaying an offline update', async () => {
    await seedSnapshot();
    setOnline(false);

    await itemsService.update(5, {
      ...itemsResponse().panels[0]!,
      label: 'Renamed offline',
    });
    const intent = (await outboxAll())[0]!;
    expect(intent.expectedUpdatedAt).toBe(UPDATED_5);

    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        return jsonResponse(
          itemDto({
            id: 5,
            label: 'Renamed offline',
            attributes: '{"Type":"Set"}',
            attachments: [],
            attachmentCount: 0,
            updatedAt: UPDATED_REFRESH,
          }),
        );
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(2);
    expect(calls[0]!.url).toContain(`expectedUpdatedAt=${encodeURIComponent(UPDATED_5)}`);
    expect((calls[0]!.body as Item).label).toBe('Renamed offline');
    expect(calls[1]!.url).toMatch(/\/api\/item\/5$/);
    expect(await outboxAll()).toHaveLength(0);
    const cached = await itemGet(5);
    expect(cached?.label).toBe('Renamed offline');
    expect(cached?.updatedAt).toBe(UPDATED_REFRESH);
    expect(cached?.attachments).toHaveLength(1);
    expect(cached?.pending).toBe(false);
  });

  it('replays a create, then its update and its attach with the real id and propagated version', async () => {
    await seedSnapshot();
    setOnline(false);

    const temp = await itemsService.create(blankItem({ label: 'Temp item' }));
    await itemsService.update(temp.id, { ...temp, label: 'Temp edited' });
    const attached = await itemsService.attachChildren(5, [temp.id]);
    expect(attached.moved).toBe(1);

    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/item') && call.method === 'POST') {
        const body = call.body as Item;
        return jsonResponse({
          ...body,
          id: 101,
          children: [],
          updatedAt: '2026-03-01T00:00:00.0000000Z',
        });
      }
      if (call.url.includes('/api/item/101') && call.method === 'PUT') {
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/101') && call.method === 'GET') {
        return jsonResponse(itemDto({ id: 101, label: 'Temp edited', updatedAt: UPDATED_REFRESH }));
      }
      if (call.url.includes('/api/item/5/children') && call.method === 'POST') {
        return jsonResponse({ moved: 1 });
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(4);
    expect(calls[0]!.url).toMatch(/\/api\/item$/);
    expect(calls[1]!.url).toContain(
      `/api/item/101?expectedUpdatedAt=${encodeURIComponent('2026-03-01T00:00:00.0000000Z')}`,
    );
    expect(calls[1]!.headers['Idempotency-Key']).toBeUndefined();
    expect(calls[2]!.url).toMatch(/\/api\/item\/101$/);
    expect(calls[3]!.url).toContain(
      `/api/item/5/children?expectedUpdatedAt=${encodeURIComponent(UPDATED_5)}`,
    );
    expect(calls[3]!.body).toEqual({ ids: [101] });
    expect(await outboxAll()).toHaveLength(0);
  });

  it('keeps a 409 with current as a conflict and lets the user pick the server version', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Mine' });
    setOnline(true);

    const serverItem = itemDto({
      id: 5,
      label: 'Server version',
      attributes: '{"Type":"Set"}',
      updatedAt: '2026-04-01T00:00:00.0000000Z',
    });
    const calls = routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(
          {
            status: 409,
            title: 'Stale version',
            detail: 'The row changed',
            current: serverItem,
          },
          409,
        );
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(1);
    const intents = await outboxAll();
    expect(intents).toHaveLength(1);
    expect(intents[0]!.status).toBe('conflict');
    expect(intents[0]!.current?.label).toBe('Server version');
    expect(conflicts.value).toHaveLength(1);
    expect(pendingCount.value).toBe(1);

    await resolveConflict(intents[0]!.id, 'theirs');

    expect(await outboxAll()).toHaveLength(0);
    expect(conflicts.value).toHaveLength(0);
    const cached = await itemGet(5);
    expect(cached?.label).toBe('Server version');
    expect(cached?.updatedAt).toBe('2026-04-01T00:00:00.0000000Z');
    expect(cached?.pending).toBe(false);
  });

  it('resends a conflict with the current server version when the user chooses mine', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Mine wins' });
    setOnline(true);

    const serverItem = itemDto({
      id: 5,
      label: 'Server version',
      updatedAt: '2026-04-02T00:00:00.0000000Z',
    });
    let phase = 0;
    const calls = routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        phase += 1;
        if (phase === 1) {
          return jsonResponse(
            { status: 409, title: 'Stale version', detail: 'changed', current: serverItem },
            409,
          );
        }
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        return jsonResponse(itemDto({ id: 5, label: 'Mine wins', updatedAt: UPDATED_REFRESH }));
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();
    const conflict = (await outboxAll())[0]!;
    expect(conflict.status).toBe('conflict');

    await resolveConflict(conflict.id, 'mine');

    expect(calls).toHaveLength(3);
    expect(calls[1]!.url).toContain(
      `expectedUpdatedAt=${encodeURIComponent('2026-04-02T00:00:00.0000000Z')}`,
    );
    expect((calls[1]!.body as Item).label).toBe('Mine wins');
    expect(calls[2]!.url).toMatch(/\/api\/item\/5$/);
    expect(await outboxAll()).toHaveLength(0);
    expect((await itemGet(5))?.label).toBe('Mine wins');
    expect((await itemGet(5))?.updatedAt).toBe(UPDATED_REFRESH);
  });

  it('refreshes the token once on 401 and retries the same intention', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'After refresh' });
    setOnline(true);

    const fresh = makeToken({
      sub: 'u-1',
      email: 'alice@imc.test',
      role: ['admin'],
      org: '7',
      exp: Math.floor(Date.now() / 1000) + 3600,
    });
    let putCount = 0;
    const calls = routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/auth/refresh') && call.method === 'POST') {
        return jsonResponse({ access_token: fresh });
      }
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        putCount += 1;
        if (putCount === 1) return jsonResponse({ title: 'Unauthorized' }, 401);
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        return jsonResponse(itemDto({ id: 5, label: 'After refresh', updatedAt: UPDATED_REFRESH }));
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls.map((call) => `${call.method} ${new URL(call.url).pathname}`)).toEqual([
      'PUT /api/item/5',
      'POST /api/auth/refresh',
      'PUT /api/item/5',
      'GET /api/item/5',
    ]);
    expect(calls[2]!.headers.Authorization).toBe(`Bearer ${fresh}`);
    expect(await outboxAll()).toHaveLength(0);
    expect(localStorage.getItem(ACCESS_TOKEN_KEY)).toBe(fresh);
  });

  it('pauses the queue with the account email when the refresh fails', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Paused' });
    setOnline(true);

    routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/auth/refresh') && call.method === 'POST') {
        return jsonResponse({ title: 'Unauthorized' }, 401);
      }
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse({ title: 'Unauthorized' }, 401);
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(paused.value?.email).toBe('alice@imc.test');
    const intents = await outboxAll();
    expect(intents).toHaveLength(1);
    expect(intents[0]!.status).toBe('pending');
  });

  it('marks another 4xx as failed and stops its dependent intentions', async () => {
    await seedSnapshot();
    setOnline(false);
    const temp = await itemsService.create(blankItem({ label: 'Rejected' }));
    await itemsService.update(temp.id, { ...temp, label: 'Rejected edit' });
    setOnline(true);

    const calls = routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/item') && call.method === 'POST') {
        return jsonResponse({ title: 'Bad Request', detail: 'Label is not allowed' }, 400);
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(1);
    const intents = await outboxAll();
    expect(intents).toHaveLength(2);
    expect(intents[0]!.status).toBe('failed');
    expect(intents[0]!.error).toContain('Label is not allowed');
    expect(intents[1]!.status).toBe('pending');

    await discardIntent(intents[0]!.id);

    expect(await outboxAll()).toHaveLength(0);
    expect(await itemGet(temp.id)).toBeUndefined();
    expect(await itemGet(5)).toBeDefined();
  });

  it('refuses to queue a lector write and an impersonated write', async () => {
    setToken({ role: ['lector'] });
    setOnline(false);
    await expect(itemsService.create(blankItem({ label: 'No' }))).rejects.toThrow(
      /rol no permite/i,
    );
    expect(queue.value).toHaveLength(0);

    setToken({ role: ['admin'], act: 'actor-1', scope: 'read' });
    await expect(itemsService.create(blankItem({ label: 'No' }))).rejects.toThrow(/suplantas/i);
    expect(queue.value).toHaveLength(0);
    expect(await outboxAll()).toHaveLength(0);
  });

  it('queues and replays a constant creation with a temporary id', async () => {
    await seedSnapshot();
    setOnline(false);

    const created = await constantsService.create({
      id: 0,
      label: 'Nueva marca',
      icon: '',
      children: [],
      sortOrder: 2,
      group: 'Attribute',
      parentId: 10,
      description: '',
      dataType: 'Text',
      parent: undefined,
    });
    expect(created.id).toBeLessThan(0);
    expect(created.pending).toBe(true);
    const intent = (await outboxAll())[0]!;

    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      if (call.url.endsWith('/api/constants') && call.method === 'POST') {
        const body = call.body as Record<string, unknown>;
        return jsonResponse({ ...body, id: 77, code: 'Nueva marca', updatedAt: 'C9' });
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(calls).toHaveLength(1);
    expect(calls[0]!.headers['Idempotency-Key']).toBe(intent.id);
    expect(await outboxAll()).toHaveLength(0);
    const records = await constantsAll();
    expect(records.some((row) => row.id === 77 && row.label === 'Nueva marca')).toBe(true);
    expect(records.some((row) => row.id < 0)).toBe(false);
    expect((await outboxGet(intent.id))?.status).toBeUndefined();
  });
});

describe('offline audit findings', () => {
  beforeEach(async () => {
    localStorage.clear();
    vi.unstubAllGlobals();
    setLoginRedirect(() => undefined);
    setOnline(true);
    await clearOfflineData();
    resetTransientState();
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    setOnline(true);
  });

  it('does not serve the cache of another organization and discards its queue', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.create(blankItem({ label: 'Org 7 pending' }));
    expect(await outboxAll()).toHaveLength(1);

    setToken({ sub: 'u-2', email: 'bob@imc.test', org: '8' });
    await expect(itemsService.getAll()).rejects.toThrow(/sin conexión y sin datos cargados/i);

    expect(await itemsAll()).toHaveLength(0);
    expect(await constantsAll()).toHaveLength(0);
    const meta = await getMeta();
    expect(meta?.snapshotAt ?? null).toBeNull();
    expect(meta?.orgId).toBeUndefined();
    await expect(attachmentsService.getAllByItemId(5)).rejects.toThrow(/sin conexión/i);

    await onSessionChanged();
    expect(await outboxAll()).toHaveLength(0);
    expect(sessionNotice.value).toMatch(/otra cuenta/i);
  });

  it('keeps the pending queue for the same account after signing out', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.create(blankItem({ label: 'Keep me' }));
    localStorage.clear();
    await onSessionChanged();
    expect(await outboxAll()).toHaveLength(1);
    expect(await itemsAll()).toHaveLength(0);

    setToken();
    await onSessionChanged();
    expect(await outboxAll()).toHaveLength(1);
    expect(sessionNotice.value).toBeNull();
  });

  it('reuses the idempotency key when an online item create falls back to the queue', async () => {
    setToken();
    let posts = 0;
    const calls = captureFetch((call) => {
      if (call.url.endsWith('/api/item') && call.method === 'POST') {
        posts += 1;
        if (posts === 1) throw new TypeError('Failed to fetch');
        const body = call.body as Item;
        return jsonResponse({
          ...body,
          id: 501,
          children: [],
          updatedAt: '2026-06-01T00:00:00.0000000Z',
        });
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    const created = await itemsService.create(blankItem({ label: 'Retry me' }));
    expect(created.id).toBeLessThan(0);
    const firstKey = calls[0]!.headers['Idempotency-Key'];
    expect(typeof firstKey).toBe('string');
    const intents = await outboxAll();
    expect(intents).toHaveLength(1);
    expect(intents[0]!.id).toBe(firstKey);

    await syncNow();

    expect(calls).toHaveLength(2);
    expect(calls[1]!.headers['Idempotency-Key']).toBe(firstKey);
    expect(await outboxAll()).toHaveLength(0);
  });

  it('reuses the idempotency key when an online constant create falls back to the queue', async () => {
    setToken();
    let posts = 0;
    const calls = captureFetch((call) => {
      if (call.url.endsWith('/api/constants') && call.method === 'POST') {
        posts += 1;
        if (posts === 1) throw new TypeError('Failed to fetch');
        const body = call.body as Record<string, unknown>;
        return jsonResponse({
          ...body,
          id: 88,
          code: 'Nueva',
          updatedAt: '2026-06-02T00:00:00.0000000Z',
        });
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    const created = await constantsService.create({
      id: 0,
      label: 'Nueva',
      icon: '',
      children: [],
      sortOrder: 2,
      group: 'Attribute',
      parentId: 10,
      description: '',
      dataType: 'Text',
      parent: undefined,
    });
    expect(created.id).toBeLessThan(0);
    const firstKey = calls[0]!.headers['Idempotency-Key'];
    const intent = (await outboxAll())[0]!;
    expect(intent.id).toBe(firstKey);

    await syncNow();

    expect(calls).toHaveLength(2);
    expect(calls[1]!.headers['Idempotency-Key']).toBe(firstKey);
    expect(await outboxAll()).toHaveLength(0);
  });

  it('keeps cached attachments when a snapshot arrives with empty attachment lists', async () => {
    await seedSnapshot();
    expect((await itemGet(5))?.attachments).toHaveLength(1);

    const stripped = itemsResponse();
    stripped.panels = stripped.panels.map((row) => ({
      ...row,
      attachments: [],
      attachmentCount: 0,
    }));
    stripped.tree = stripped.tree.map((row) => ({
      ...row,
      attachments: [],
      attachmentCount: 0,
      children: [],
    }));
    await saveItemsSnapshot(stripped);

    const cached = await itemGet(5);
    expect(cached?.attachments).toHaveLength(1);
    expect(cached?.attachmentCount).toBe(1);
  });

  it('keeps cached attachments when a conflict resolves with the server version', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Mine' });
    setOnline(true);
    const serverItem = itemDto({
      id: 5,
      label: 'Server',
      attributes: '{"Type":"Set"}',
      attachments: [],
      attachmentCount: 0,
      updatedAt: '2026-04-05T00:00:00.0000000Z',
    });
    routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(
          { status: 409, title: 'Stale version', detail: 'changed', current: serverItem },
          409,
        );
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();
    const conflict = (await outboxAll())[0]!;
    expect(conflict.status).toBe('conflict');

    await resolveConflict(conflict.id, 'theirs');

    const cached = await itemGet(5);
    expect(cached?.label).toBe('Server');
    expect(cached?.attachments).toHaveLength(1);
    expect(cached?.attachmentCount).toBe(1);
    expect(cached?.updatedAt).toBe('2026-04-05T00:00:00.0000000Z');
    expect(cached?.pending).toBe(false);
  });

  it('refreshes the version after a 204 update and propagates it to the next queued edit', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'First edit' });
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Second edit' });
    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        return jsonResponse(
          itemDto({
            id: 5,
            label: 'Edited',
            attributes: '{"Type":"Set"}',
            updatedAt: UPDATED_REFRESH,
          }),
        );
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    const puts = calls.filter((call) => call.method === 'PUT');
    expect(puts).toHaveLength(2);
    expect(puts[0]!.url).toContain(`expectedUpdatedAt=${encodeURIComponent(UPDATED_5)}`);
    expect(puts[1]!.url).toContain(`expectedUpdatedAt=${encodeURIComponent(UPDATED_REFRESH)}`);
    expect((await itemGet(5))?.updatedAt).toBe(UPDATED_REFRESH);
    expect(await outboxAll()).toHaveLength(0);
  });

  it('stops without failing the intention when the version refresh fails by network', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Offline edit' });
    setOnline(true);
    routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        throw new TypeError('Failed to fetch');
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    const intents = await outboxAll();
    expect(intents).toHaveLength(1);
    expect(intents[0]!.status).toBe('pending');
    expect(intents[0]!.expectedUpdatedAt).toBe(UPDATED_5);
  });

  it('does not resend intentions while another tab holds the sync lease', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Once' });
    await acquireSyncLease('other-tab', Date.now(), 60_000);
    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(undefined, 204);
      }
      if (call.url.endsWith('/api/item/5') && call.method === 'GET') {
        return jsonResponse(itemDto({ id: 5, label: 'Once', updatedAt: UPDATED_REFRESH }));
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();
    expect(calls).toHaveLength(0);
    expect(await outboxAll()).toHaveLength(1);

    await updateMeta({ syncLease: { owner: 'other-tab', expiresAt: Date.now() - 1 } });
    await syncNow();
    expect(calls.filter((call) => call.method === 'PUT')).toHaveLength(1);
    expect(await outboxAll()).toHaveLength(0);
  });

  it('skips the sync when navigator.locks refuses the lock', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Locked' });
    setOnline(true);
    const calls = routeSnapshotAnd((call) => {
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });
    Object.defineProperty(window.navigator, 'locks', {
      value: {
        request: async (
          _name: string,
          _options: unknown,
          callback: (lock: unknown) => Promise<void>,
        ) => callback(null),
      },
      configurable: true,
    });
    try {
      await syncNow();
      expect(calls).toHaveLength(0);
      expect(await outboxAll()).toHaveLength(1);
    } finally {
      Reflect.deleteProperty(window.navigator, 'locks');
    }
  });

  it('does not resurrect an intention deleted by another tab', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, { ...itemsResponse().panels[0]!, label: 'Gone' });
    const intent = (await outboxAll())[0]!;
    await outboxDelete(intent.id);
    await outboxPut({ ...intent, status: 'failed', error: 'late writer' });
    expect(await outboxAll()).toHaveLength(0);
  });

  it('refuses to queue a delete or an activate for an operador', async () => {
    await seedSnapshot();
    setToken({ role: ['operador'] });
    setOnline(false);
    await expect(itemsService.delete(5)).rejects.toThrow(/no permite/i);
    expect(() => assertCanQueue('item.activate')).toThrow(/no permite/i);
    expect(await outboxAll()).toHaveLength(0);
    expect((await itemGet(5))?.label).toBe('Set');

    setToken({ role: ['admin'] });
    await itemsService.delete(5);
    expect(await outboxAll()).toHaveLength(1);
  });

  it('treats a delete replay that answers 404 as applied', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.delete(5);
    expect(await outboxAll()).toHaveLength(1);
    setOnline(true);
    routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'DELETE') {
        return jsonResponse({ title: 'Not Found' }, 404);
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(await outboxAll()).toHaveLength(0);
    expect(await itemGet(5)).toBeUndefined();
  });

  it('treats a 409 whose current matches the sent update as applied', async () => {
    await seedSnapshot();
    setOnline(false);
    await itemsService.update(5, {
      ...itemsResponse().panels[0]!,
      label: 'Same',
      attributes: '{"Type":"Set"}',
    });
    setOnline(true);
    const current = itemDto({
      id: 5,
      label: 'Same',
      attributes: '{"Type": "Set"}',
      attachments: itemsResponse().panels[0]!.attachments,
      attachmentCount: 1,
      updatedAt: UPDATED_REFRESH,
    });
    routeSnapshotAnd((call) => {
      if (call.url.includes('/api/item/5') && call.method === 'PUT') {
        return jsonResponse(
          { status: 409, title: 'Stale version', detail: 'changed', current },
          409,
        );
      }
      throw new Error(`unexpected ${call.method} ${call.url}`);
    });

    await syncNow();

    expect(await outboxAll()).toHaveLength(0);
    const cached = await itemGet(5);
    expect(cached?.updatedAt).toBe(UPDATED_REFRESH);
    expect(cached?.pending).toBe(false);
  });

  it('refuses a move that would create a cycle without queueing it', async () => {
    await seedSnapshot();
    setOnline(false);
    await expect(itemsService.attachChildren(6, [5])).rejects.toThrow(/ciclo/i);
    expect(await outboxAll()).toHaveLength(0);
    expect((await itemGet(5))?.parentId).toBeNull();
    expect((await itemGet(6))?.parentId).toBe(5);
  });

  it('keeps orphaned nodes as roots when a cached cycle leaves no root', async () => {
    await seedSnapshot();
    const five = (await itemGet(5))!;
    const six = (await itemGet(6))!;
    await itemPut({ ...five, parentId: 6 });
    await itemPut({ ...six, parentId: 5 });
    setOnline(false);

    const items = await itemsService.getAll();

    const treeIds = items.tree
      .flatMap((node) => [node.id, ...node.children.map((child) => child.id)])
      .toSorted((left, right) => left - right);
    expect(treeIds).toEqual([5, 6]);
    expect(items.panels.map((node) => node.id).toSorted((left, right) => left - right)).toEqual([
      5, 6,
    ]);
  });
});

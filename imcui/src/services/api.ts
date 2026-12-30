import { clearStoredToken, getStoredToken, storeToken } from './session';

const configuredBaseUrl = (import.meta.env.QCLI_API_URL ?? '').trim();
export const API_BASE_URL = configuredBaseUrl || `http://${window.location.hostname}:5173/api`;

export class ApiError extends Error {
  constructor(
    public status: number,
    public statusText: string,
    public data?: unknown,
    message?: string,
  ) {
    super(message ?? `API Error ${status}: ${statusText}`);
    this.name = 'ApiError';
  }
}

export function isApiPending(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404;
}

export function isNetworkError(error: unknown): boolean {
  return (error instanceof ApiError && error.status === 0) || error instanceof TypeError;
}

function serverMessage(data: unknown): string | undefined {
  if (!data || typeof data !== 'object') return undefined;
  const record = data as Record<string, unknown>;
  for (const key of ['detail', 'message', 'title', 'error']) {
    const value = record[key];
    if (typeof value === 'string' && value.trim()) return value;
    if (Array.isArray(value) && value.length) return value.map(String).join('; ');
  }
  return undefined;
}

export function getErrorMessage(error: unknown): string {
  if (error instanceof ApiError) return error.message;
  if (error instanceof Error) return error.message;
  return String(error);
}

function isAuthEndpoint(endpoint: string): boolean {
  return endpoint.startsWith('/auth/');
}

export type SessionEvent = { type: 'refreshed'; token: string } | { type: 'expired' };

type SessionListener = (event: SessionEvent) => void;
const sessionListeners = new Set<SessionListener>();

export function onSessionEvent(listener: SessionListener): () => void {
  sessionListeners.add(listener);
  return () => {
    sessionListeners.delete(listener);
  };
}

function emitSessionEvent(event: SessionEvent): void {
  for (const listener of [...sessionListeners]) listener(event);
}

let loginRedirect: (returnTo?: string) => void = defaultLoginRedirect;

export function setLoginRedirect(handler: (returnTo?: string) => void): void {
  loginRedirect = handler;
}

function currentPath(): string {
  const hash = typeof window === 'undefined' ? '' : window.location.hash.replace(/^#/, '');
  return hash && !hash.startsWith('/login') ? hash : '';
}

function defaultLoginRedirect(returnTo?: string): void {
  if (typeof window === 'undefined') return;
  if (window.location.hash.startsWith('#/login')) return;
  const query = returnTo ? `?redirect=${encodeURIComponent(returnTo)}` : '';
  try {
    window.location.assign(`${window.location.pathname}${window.location.search}#/login${query}`);
  } catch {
    return;
  }
}

function expireSession(): void {
  clearStoredToken();
  emitSessionEvent({ type: 'expired' });
  loginRedirect(currentPath());
}

let refreshInFlight: Promise<string | null> | null = null;

export function refreshAccessToken(): Promise<string | null> {
  if (!refreshInFlight) {
    refreshInFlight = performRefresh().finally(() => {
      refreshInFlight = null;
    });
  }
  return refreshInFlight;
}

async function performRefresh(): Promise<string | null> {
  try {
    const response = await fetch(`${API_BASE_URL}/auth/refresh`, {
      method: 'POST',
      credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
    });
    if (!response.ok) return null;

    const data = (await response.json()) as { access_token?: string } | null;
    const token = data?.access_token;
    if (!token) return null;

    storeToken(token);
    emitSessionEvent({ type: 'refreshed', token });
    return token;
  } catch {
    return null;
  }
}

async function send(
  endpoint: string,
  options: RequestInit,
  isFormData: boolean,
): Promise<Response> {
  const token = getStoredToken();
  try {
    return await fetch(`${API_BASE_URL}${endpoint}`, {
      ...options,
      credentials: 'include',
      headers: {
        ...(isFormData ? {} : { 'Content-Type': 'application/json' }),
        ...(token ? { Authorization: `Bearer ${token}` } : {}),
        ...options.headers,
      },
    });
  } catch {
    throw new ApiError(
      0,
      'Sin conexión',
      undefined,
      `No se puede conectar con la API en ${API_BASE_URL}`,
    );
  }
}

async function sendWithSession(
  endpoint: string,
  options: RequestInit,
  isFormData: boolean,
): Promise<Response> {
  let response = await send(endpoint, options, isFormData);

  if (response.status === 401 && !isAuthEndpoint(endpoint)) {
    const refreshed = await refreshAccessToken();
    if (refreshed) response = await send(endpoint, options, isFormData);
    if (!refreshed || response.status === 401) {
      expireSession();
      throw new ApiError(
        response.status,
        response.statusText,
        undefined,
        'Tu sesión expiró. Inicia sesión de nuevo.',
      );
    }
  }

  if (!response.ok) {
    let data: unknown;
    try {
      data = await response.json();
    } catch {
      data = undefined;
    }

    throw new ApiError(response.status, response.statusText, data, serverMessage(data));
  }

  return response;
}

async function request<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
  const isFormData = typeof FormData !== 'undefined' && options.body instanceof FormData;
  const response = await sendWithSession(endpoint, options, isFormData);

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

async function requestBlob(endpoint: string, options: RequestInit): Promise<Blob> {
  const response = await sendWithSession(endpoint, options, false);
  return response.blob();
}

export const api = {
  get<T>(endpoint: string, options?: RequestInit): Promise<T> {
    return request<T>(endpoint, {
      ...options,
      method: 'GET',
    });
  },

  getBlob(endpoint: string, options?: RequestInit): Promise<Blob> {
    return requestBlob(endpoint, {
      ...options,
      method: 'GET',
    });
  },

  postForm<T>(endpoint: string, form: FormData): Promise<T> {
    return request<T>(endpoint, { method: 'POST', body: form, headers: {} });
  },

  post<T>(endpoint: string, body?: unknown, options?: RequestInit): Promise<T> {
    const requestOptions: RequestInit = {
      ...options,
      method: 'POST',
    };

    if (body !== undefined) {
      requestOptions.body = JSON.stringify(body);
    }

    return request<T>(endpoint, requestOptions);
  },

  put<T>(endpoint: string, body?: unknown, options?: RequestInit): Promise<T> {
    const requestOptions: RequestInit = {
      ...options,
      method: 'PUT',
    };

    if (body !== undefined) {
      requestOptions.body = JSON.stringify(body);
    }

    return request<T>(endpoint, requestOptions);
  },

  patch<T>(endpoint: string, body?: unknown, options?: RequestInit): Promise<T> {
    const requestOptions: RequestInit = {
      ...options,
      method: 'PATCH',
    };

    if (body !== undefined) {
      requestOptions.body = JSON.stringify(body);
    }

    return request<T>(endpoint, requestOptions);
  },

  delete<T>(endpoint: string, options?: RequestInit): Promise<T> {
    return request<T>(endpoint, {
      ...options,
      method: 'DELETE',
    });
  },
};

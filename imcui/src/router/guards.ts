import { ADMIN_ROLES, hasAnyRole } from '../services/roles';

export const LOGIN_PATH = '/login';
export const DEFAULT_PATH = '/inventory';

export interface GuardContext {
  path: string;
  isAuthenticated: boolean;
  roles: readonly string[];
  fallback?: string;
}

export interface GuardDecision {
  allowed: boolean;
  redirect?: string;
}

const RESTRICTED: readonly { prefix: string; roles: readonly string[] }[] = [
  { prefix: '/dashboard', roles: ADMIN_ROLES },
  { prefix: '/configuration', roles: ADMIN_ROLES },
];

function normalizePath(path: string): string {
  const withoutQuery = path.split('?')[0] ?? '';
  if (withoutQuery.length > 1 && withoutQuery.endsWith('/')) {
    return withoutQuery.replace(/\/+$/, '') || '/';
  }
  return withoutQuery || '/';
}

export function isPublic(path: string): boolean {
  return normalizePath(path) === LOGIN_PATH;
}

export function requiredRoles(path: string): readonly string[] | null {
  const clean = normalizePath(path);
  const match = RESTRICTED.find(
    (entry) => clean === entry.prefix || clean.startsWith(`${entry.prefix}/`),
  );
  return match?.roles ?? null;
}

export function loginRedirect(path: string): string {
  const clean = normalizePath(path);
  if (isPublic(clean) || clean === '/') return LOGIN_PATH;
  return `${LOGIN_PATH}?redirect=${encodeURIComponent(clean)}`;
}

export function resolveNavigation(context: GuardContext): GuardDecision {
  const path = normalizePath(context.path);
  const fallback = context.fallback ?? DEFAULT_PATH;

  if (isPublic(path)) {
    return context.isAuthenticated ? { allowed: false, redirect: fallback } : { allowed: true };
  }

  if (!context.isAuthenticated) {
    return { allowed: false, redirect: loginRedirect(path) };
  }

  const needed = requiredRoles(path);
  if (needed && !hasAnyRole(context.roles, needed)) {
    return { allowed: false, redirect: fallback };
  }

  return { allowed: true };
}

export function safeRedirectTarget(value: unknown, fallback = DEFAULT_PATH): string {
  const raw = Array.isArray(value) ? value[0] : value;
  if (typeof raw !== 'string' || !raw.startsWith('/') || raw.startsWith('//')) return fallback;
  return isPublic(raw) ? fallback : raw;
}

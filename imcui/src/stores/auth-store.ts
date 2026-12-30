import { acceptHMRUpdate, defineStore } from 'pinia';
import { computed, ref } from 'vue';
import { onSessionChanged } from '../offline';
import { ApiError, api, getErrorMessage, onSessionEvent } from '../services/api';
import {
  ADMIN_ROLES,
  WRITE_ROLES,
  hasAnyRole,
  impersonatableRoles,
  isRole,
  type Role,
} from '../services/roles';
import {
  decodeAccessToken,
  decodeTokenPayload,
  getStoredToken,
  isTokenExpired,
  storeToken,
  type SessionUser,
} from '../services/session';
import { usersService } from '../services/users';

interface TokenResponse {
  access_token: string;
  expires_at_utc?: string;
}

const IMPERSONATION_KEY = 'imc_role_impersonation';

interface StoredImpersonation {
  role: Role;
  actor: { id: string; email: string } | null;
  originalToken: string | null;
}

function readStoredImpersonation(): StoredImpersonation | null {
  try {
    const raw =
      typeof localStorage === 'undefined' ? null : localStorage.getItem(IMPERSONATION_KEY);
    if (!raw) return null;
    const parsed: unknown = JSON.parse(raw);
    if (!parsed || typeof parsed !== 'object') return null;
    const record = parsed as Record<string, unknown>;
    const role = record.role;
    const originalToken = record.originalToken;
    if (typeof role !== 'string' || !isRole(role)) return null;
    const actor = record.actor as StoredImpersonation['actor'];
    return {
      role,
      actor: actor ?? null,
      originalToken: typeof originalToken === 'string' ? originalToken : null,
    };
  } catch {
    return null;
  }
}

function writeStoredImpersonation(value: StoredImpersonation | null): void {
  try {
    if (typeof localStorage === 'undefined') return;
    if (value?.originalToken) localStorage.setItem(IMPERSONATION_KEY, JSON.stringify(value));
    else localStorage.removeItem(IMPERSONATION_KEY);
  } catch {
    return;
  }
}

function isImpersonationToken(token: string): boolean {
  const claim = decodeTokenPayload(token)?.act;
  return typeof claim === 'string' && claim.length > 0;
}

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(getStoredToken());
  const user = ref<SessionUser | null>(token.value ? decodeAccessToken(token.value) : null);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const stored = readStoredImpersonation();
  const borrowedRole =
    token.value !== null && isImpersonationToken(token.value)
      ? (stored?.role ?? user.value?.roles[0] ?? null)
      : null;
  const borrowed: StoredImpersonation | null = borrowedRole
    ? {
        role: borrowedRole,
        actor: stored?.actor ?? null,
        originalToken: stored?.originalToken ?? null,
      }
    : null;
  const impersonatedRole = ref<Role | null>(borrowed?.role ?? null);
  const impersonatedBy = ref<{ id: string; email: string } | null>(borrowed?.actor ?? null);
  const impersonationOriginalToken = ref<string | null>(borrowed?.originalToken ?? null);

  const roles = computed<Role[]>(() => user.value?.roles ?? []);
  const email = computed(() => user.value?.email ?? '');
  const displayName = computed(() => user.value?.name || user.value?.email || '');
  const isAuthenticated = computed(() => token.value !== null && user.value !== null);
  const tokenExpired = computed(() => (token.value ? isTokenExpired(token.value) : true));

  const isImpersonating = computed(() => impersonatedRole.value !== null);
  const impersonationNotice = computed(() =>
    impersonatedRole.value ? `Suplantando: rol ${impersonatedRole.value}` : null,
  );
  const impersonatable = computed<Role[]>(() =>
    isImpersonating.value ? [] : impersonatableRoles(roles.value),
  );
  const canImpersonate = computed(() => impersonatable.value.length > 0);

  const isSuperadmin = computed(() => roles.value.includes('superadmin'));
  const isAdmin = computed(() => hasAnyRole(roles.value, ADMIN_ROLES));
  const isReader = computed(() => roles.value.includes('lector'));

  const canWrite = computed(() => !isImpersonating.value && hasAnyRole(roles.value, WRITE_ROLES));
  const canManageConfiguration = computed(
    () => !isImpersonating.value && hasAnyRole(roles.value, ADMIN_ROLES),
  );
  const canManageUsers = computed(() => !isImpersonating.value && isSuperadmin.value);

  function clearImpersonation(): void {
    impersonatedRole.value = null;
    impersonatedBy.value = null;
    impersonationOriginalToken.value = null;
    writeStoredImpersonation(null);
  }

  function applyToken(value: string | null): void {
    token.value = value;
    user.value = value ? decodeAccessToken(value) : null;
    storeToken(value);
    if (!value) clearImpersonation();
    else void onSessionChanged();
  }

  function hasRole(...wanted: string[]): boolean {
    return hasAnyRole(roles.value, wanted);
  }

  async function login(emailAddress: string, password: string): Promise<boolean> {
    loading.value = true;
    error.value = null;
    try {
      const response = await api.post<TokenResponse>(
        '/auth/login',
        {
          email: emailAddress,
          password,
        },
        { credentials: 'include' },
      );
      if (!response?.access_token) {
        error.value = 'La API no devolvió un token de acceso.';
        return false;
      }
      applyToken(response.access_token);
      return true;
    } catch (caught) {
      error.value =
        caught instanceof ApiError && caught.status === 401
          ? 'Correo o contraseña incorrectos.'
          : getErrorMessage(caught);
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function refresh(): Promise<boolean> {
    try {
      const response = await api.post<TokenResponse>('/auth/refresh', undefined, {
        credentials: 'include',
      });
      if (!response?.access_token) {
        applyToken(null);
        return false;
      }
      applyToken(response.access_token);
      return true;
    } catch {
      applyToken(null);
      return false;
    }
  }

  async function logout(): Promise<void> {
    try {
      await api.post<void>('/auth/logout', undefined, { credentials: 'include' });
    } catch {
      return;
    }
  }

  async function signOut(): Promise<void> {
    await logout();
    applyToken(null);
  }

  async function impersonate(role: Role): Promise<boolean> {
    error.value = null;
    if (isImpersonating.value) {
      error.value = 'Ya estás suplantando un rol: sal de esa suplantación antes de entrar en otra.';
      return false;
    }
    if (!impersonatable.value.includes(role)) {
      error.value = 'Solo puedes entrar como un rol estrictamente por debajo del tuyo.';
      return false;
    }
    const original = token.value;
    if (!original) {
      error.value = 'No hay una sesión que suplantar.';
      return false;
    }
    loading.value = true;
    try {
      const session = await usersService.impersonate(role);
      if (!session.access_token) {
        error.value = 'La API no devolvió un token de suplantación.';
        return false;
      }
      impersonatedRole.value = session.role;
      impersonatedBy.value = session.impersonated_by ?? null;
      impersonationOriginalToken.value = original;
      writeStoredImpersonation({
        role: session.role,
        actor: impersonatedBy.value,
        originalToken: original,
      });
      applyToken(session.access_token);
      return true;
    } catch (caught) {
      error.value = getErrorMessage(caught);
      return false;
    } finally {
      loading.value = false;
    }
  }

  async function stopImpersonation(): Promise<void> {
    const original = impersonationOriginalToken.value;
    let handedBack: string | null;
    loading.value = true;
    try {
      const response = await api.post<TokenResponse>('/auth/stop-impersonation');
      handedBack = response?.access_token ?? null;
    } catch {
      handedBack = null;
    } finally {
      loading.value = false;
    }
    clearImpersonation();
    applyToken(handedBack ?? original ?? null);
  }

  onSessionEvent((event) => {
    if (event.type === 'refreshed') {
      if (isImpersonating.value) clearImpersonation();
      applyToken(event.token);
    } else applyToken(null);
  });

  return {
    token,
    user,
    impersonatedRole,
    impersonatedBy,
    loading,
    error,
    roles,
    email,
    displayName,
    isAuthenticated,
    tokenExpired,
    isImpersonating,
    impersonationNotice,
    impersonatable,
    canImpersonate,
    isSuperadmin,
    isAdmin,
    isReader,
    canWrite,
    canManageConfiguration,
    canManageUsers,
    hasRole,
    login,
    refresh,
    logout,
    signOut,
    impersonate,
    stopImpersonation,
  };
});

if (import.meta.hot) {
  import.meta.hot.accept(acceptHMRUpdate(useAuthStore, import.meta.hot));
}

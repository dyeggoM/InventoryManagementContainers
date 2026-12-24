import { api } from './api';
import { normalizeRoles, type Role } from './roles';
import { asText } from './utilities';

export interface ManagedUser {
  id: string;
  email: string;
  roles: Role[];
  isActive: boolean;
  lastAccessUtc?: string | null;
}

export interface CreateUserRequest {
  email: string;
  password?: string;
  roles: Role[];
}

export interface CreatedUser extends ManagedUser {
  initialPassword: string | null;
}

export interface ImpersonationSession {
  access_token: string;
  expires_at_utc?: string | null;
  role: Role;
  scope: string;
  impersonated_by?: { id: string; email: string } | null;
}

export interface PasswordResetResult {
  initialPassword: string | null;
}

interface UserListResponse {
  items?: ManagedUser[];
}

function toUser(raw: Record<string, unknown>): ManagedUser {
  const id = raw.id;
  const lastAccess =
    typeof raw.lastAccessUtc === 'string'
      ? raw.lastAccessUtc
      : typeof raw.lastLoginUtc === 'string'
        ? raw.lastLoginUtc
        : null;
  return {
    id: typeof id === 'string' ? id : asText(id),
    email: asText(raw.email),
    roles: normalizeRoles(Array.isArray(raw.roles) ? raw.roles.map((role) => asText(role)) : []),
    isActive: raw.isActive === undefined ? true : Boolean(raw.isActive),
    lastAccessUtc: lastAccess,
  };
}

function initialPasswordOf(raw: Record<string, unknown>): string | null {
  const value = raw.initialPassword;
  return typeof value === 'string' && value.length > 0 ? value : null;
}

export const usersService = {
  async list(): Promise<ManagedUser[]> {
    const response = await api.get<ManagedUser[] | UserListResponse>('/users');
    const rows = Array.isArray(response) ? response : (response?.items ?? []);
    return rows.map((row) => toUser(row as unknown as Record<string, unknown>));
  },

  async create(request: CreateUserRequest): Promise<CreatedUser> {
    const created = await api.post<Record<string, unknown>>('/users', request);
    return { ...toUser(created), initialPassword: initialPasswordOf(created) };
  },

  updateRoles(id: string, roles: Role[]): Promise<ManagedUser> {
    return api.put<ManagedUser>(`/users/${encodeURIComponent(id)}/roles`, { roles });
  },

  async resetPassword(id: string, password?: string): Promise<PasswordResetResult> {
    const body = password ? { password } : {};
    const response = await api.post<Record<string, unknown>>(
      `/users/${encodeURIComponent(id)}/password`,
      body,
    );
    return { initialPassword: initialPasswordOf(response ?? {}) };
  },

  async impersonate(role: Role): Promise<ImpersonationSession> {
    const response = await api.post<Record<string, unknown>>('/users/impersonate', { role });
    const returnedRole = normalizeRoles([asText(response?.role)])[0] ?? role;
    return {
      access_token: asText(response?.access_token),
      expires_at_utc: typeof response?.expires_at_utc === 'string' ? response.expires_at_utc : null,
      role: returnedRole,
      scope: asText(response?.scope),
      impersonated_by:
        response?.impersonated_by && typeof response.impersonated_by === 'object'
          ? (response.impersonated_by as { id: string; email: string })
          : null,
    };
  },

  deactivate(id: string): Promise<void> {
    return api.delete<void>(`/users/${encodeURIComponent(id)}`);
  },
};

import { ADMIN_ROLES, WRITE_ROLES, hasAnyRole, type Role } from '../services/roles';
import { asText } from '../services/utilities';
import {
  decodeAccessToken,
  decodeTokenPayload,
  getStoredToken,
  type SessionUser,
} from '../services/session';
import type { IntentKind } from './types';

export interface OfflineSession {
  token: string;
  orgId: string;
  userId: string;
  email: string;
  user: SessionUser | null;
  roles: Role[];
  impersonating: boolean;
  canWrite: boolean;
  canManageConfiguration: boolean;
}

export function currentSession(): OfflineSession | null {
  const token = getStoredToken();
  if (!token) return null;
  const payload = decodeTokenPayload(token);
  const user = decodeAccessToken(token) ?? { id: '', email: '', name: '', roles: [] };
  const roles: Role[] = user.roles;
  const impersonating = typeof payload?.act === 'string' && payload.act.length > 0;
  const orgClaim = payload?.org;
  const orgId =
    typeof orgClaim === 'string' || typeof orgClaim === 'number' ? String(orgClaim) : 'default';
  const userId = user.id || asText(payload?.sub ?? payload?.nameid) || 'unknown';
  const email = user.email || (typeof payload?.email === 'string' ? payload.email : '');
  const canWrite = !impersonating && hasAnyRole(roles, WRITE_ROLES);
  return {
    token,
    orgId,
    userId,
    email,
    user,
    roles,
    impersonating,
    canWrite,
    canManageConfiguration: !impersonating && hasAnyRole(roles, ADMIN_ROLES),
  };
}

export function requireSession(): OfflineSession {
  const session = currentSession();
  if (!session) throw new Error('No hay una sesión activa.');
  return session;
}

function requiresAdmin(kind: IntentKind): boolean {
  return kind === 'constant.create' || kind === 'item.delete' || kind === 'item.activate';
}

export function canQueue(kind: IntentKind): boolean {
  const session = currentSession();
  if (!session) return false;
  if (session.impersonating) return false;
  if (requiresAdmin(kind)) return session.canManageConfiguration;
  return session.canWrite;
}

export function assertCanQueue(kind: IntentKind): OfflineSession {
  const session = requireSession();
  if (session.impersonating) {
    throw new Error('No se puede guardar mientras suplantas un rol.');
  }
  if (requiresAdmin(kind)) {
    if (!session.canManageConfiguration) {
      throw new Error(
        kind === 'constant.create'
          ? 'Tu rol no permite administrar la configuración sin conexión.'
          : 'Tu rol no permite administrar los ítems sin conexión.',
      );
    }
    return session;
  }
  if (!session.canWrite) {
    throw new Error('Tu rol no permite escribir sin conexión.');
  }
  return session;
}

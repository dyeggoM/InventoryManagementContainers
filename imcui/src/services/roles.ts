export const ROLES = ['superadmin', 'admin', 'operador', 'lector'] as const;

export type Role = (typeof ROLES)[number];

export const ROLE_LABELS: Record<Role, string> = {
  superadmin: 'Superadministrador',
  admin: 'Administrador',
  operador: 'Operador',
  lector: 'Lector',
};

export const READ_ROLES: readonly Role[] = ROLES;
export const WRITE_ROLES: readonly Role[] = ['superadmin', 'admin', 'operador'];
export const ADMIN_ROLES: readonly Role[] = ['superadmin', 'admin'];
export const SUPERADMIN_ROLES: readonly Role[] = ['superadmin'];

export const ROLE_HIERARCHY: readonly Role[] = ['superadmin', 'admin', 'operador', 'lector'];

export function impersonatableRoles(callerRoles: readonly Role[]): Role[] {
  const own = ROLE_HIERARCHY.find((role) => callerRoles.includes(role));
  if (!own) return [];
  return ROLE_HIERARCHY.slice(ROLE_HIERARCHY.indexOf(own) + 1).filter(
    (role) => role !== 'superadmin',
  );
}

export function isRole(value: string): value is Role {
  return (ROLES as readonly string[]).includes(value);
}

export function normalizeRoles(raw: readonly string[] | undefined | null): Role[] {
  const seen = new Set<Role>();
  for (const value of raw ?? []) {
    const role = String(value).trim().toLowerCase();
    if (isRole(role)) seen.add(role);
  }
  return ROLES.filter((role) => seen.has(role));
}

export function roleLabel(role: string): string {
  const normalized = role.toLowerCase();
  return isRole(normalized) ? ROLE_LABELS[normalized] : role;
}

export function hasAnyRole(roles: readonly string[], wanted: readonly string[]): boolean {
  return wanted.some((role) => roles.includes(role));
}

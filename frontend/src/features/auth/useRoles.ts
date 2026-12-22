import { useSelector } from 'react-redux';
import type { RootState } from '../../app/store';
import { decodeRoles } from './jwt';

export const ALL_ROLES = ['User', 'Expert', 'VenueManager', 'Moderator', 'ContentManager', 'Admin', 'SuperAdmin'] as const;
export type Role = (typeof ALL_ROLES)[number];

export function useRoles(): Role[] {
  const accessToken = useSelector((s: RootState) => s.auth.accessToken);
  return decodeRoles(accessToken) as Role[];
}

export function useHasAnyRole(roles: Role[]): boolean {
  const myRoles = useRoles();
  return roles.some((r) => myRoles.includes(r));
}

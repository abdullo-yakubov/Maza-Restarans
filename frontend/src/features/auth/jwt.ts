// The backend writes role claims using the long ClaimTypes.Role URI as the JWT claim key
// (see Maza.Infrastructure/Auth/JwtTokenService.cs), not a short "role" claim — so role
// extraction has to match on a key that *contains* "role" rather than an exact key name.
export function decodeRoles(accessToken: string | null): string[] {
  if (!accessToken) return [];
  try {
    const payloadSegment = accessToken.split('.')[1];
    const json = JSON.parse(atob(payloadSegment.replace(/-/g, '+').replace(/_/g, '/')));
    const roleKey = Object.keys(json).find((k) => k.toLowerCase().includes('role'));
    if (!roleKey) return [];
    const value = json[roleKey];
    return Array.isArray(value) ? value : [value];
  } catch {
    return [];
  }
}

export function hasAnyRole(accessToken: string | null, roles: string[]): boolean {
  const userRoles = decodeRoles(accessToken);
  return roles.some((r) => userRoles.includes(r));
}

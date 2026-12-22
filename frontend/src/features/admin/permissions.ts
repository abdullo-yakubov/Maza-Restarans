import type { Role } from '../auth/useRoles';

// Mirrors the ASP.NET authorization policies in Program.cs so the UI never
// shows actions the backend would reject with 403.
export const ADMIN_POLICY_ROLES = {
  Admin: ['Admin', 'SuperAdmin'] as Role[],
  ModerationAccess: ['Moderator', 'Admin', 'SuperAdmin'] as Role[],
  ContentManagement: ['ContentManager', 'Admin', 'SuperAdmin'] as Role[],
};

export const ADMIN_TABS = [
  { to: 'users', key: 'admin.tabs.users', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'venues', key: 'admin.tabs.venues', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'moderation', key: 'admin.tabs.moderation', roles: ADMIN_POLICY_ROLES.ModerationAccess },
  { to: 'reviews', key: 'admin.tabs.reviews', roles: ADMIN_POLICY_ROLES.ModerationAccess },
  { to: 'dictionaries', key: 'admin.tabs.dictionaries', roles: ADMIN_POLICY_ROLES.ContentManagement },
  { to: 'collections', key: 'admin.tabs.collections', roles: ADMIN_POLICY_ROLES.ContentManagement },
  { to: 'banners', key: 'admin.tabs.banners', roles: ADMIN_POLICY_ROLES.ContentManagement },
  { to: 'billing', key: 'admin.tabs.billing', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'experts', key: 'admin.tabs.experts', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'translations', key: 'admin.tabs.translations', roles: ADMIN_POLICY_ROLES.ContentManagement },
  { to: 'feature-flags', key: 'admin.tabs.flags', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'audit-log', key: 'admin.tabs.audit', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'stats', key: 'admin.tabs.stats', roles: ADMIN_POLICY_ROLES.Admin },
  { to: 'analytics', key: 'admin.tabs.analytics', roles: ADMIN_POLICY_ROLES.Admin },
] as const;

import { NavLink, Navigate, Outlet, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { ADMIN_TABS } from '../../features/admin/permissions';
import { useRoles } from '../../features/auth/useRoles';

export default function AdminLayout() {
  const { t } = useTranslation();
  const myRoles = useRoles();
  const location = useLocation();
  const visibleTabs = ADMIN_TABS.filter((tab) => tab.roles.some((r) => myRoles.includes(r)));

  if (location.pathname === '/admin' && visibleTabs.length > 0) {
    return <Navigate to={`/admin/${visibleTabs[0].to}`} replace />;
  }

  return (
    <div className="mx-auto max-w-5xl p-4">
      <h1 className="mb-3 text-xl font-semibold">{t('admin.title')}</h1>
      <nav className="mb-4 flex flex-wrap gap-1 border-b pb-2 text-sm" aria-label={t('admin.title')}>
        {visibleTabs.map((tab) => (
          <NavLink
            key={tab.to}
            to={`/admin/${tab.to}`}
            className={({ isActive }) => `rounded px-3 py-1.5 ${isActive ? 'bg-purple-600 text-white' : 'text-gray-600 hover:bg-gray-100'}`}
          >
            {t(tab.key)}
          </NavLink>
        ))}
      </nav>
      <Outlet />
    </div>
  );
}

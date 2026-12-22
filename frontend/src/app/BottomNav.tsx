import { NavLink, useLocation } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

const TABS = [
  { to: '/search', icon: '🔍', key: 'nav.search' },
  { to: '/map', icon: '🗺️', key: 'nav.map' },
  { to: '/favorites', icon: '❤️', key: 'nav.favorites' },
  { to: '/profile', icon: '👤', key: 'nav.profile' },
] as const;

const HIDDEN_ON = ['/auth', '/onboarding'];

export default function BottomNav() {
  const { t } = useTranslation();
  const location = useLocation();

  if (HIDDEN_ON.some((p) => location.pathname.startsWith(p))) {
    return null;
  }

  return (
    <nav
      aria-label={t('nav.label')}
      className="fixed inset-x-0 bottom-0 z-40 flex border-t border-[var(--color-border)] bg-[var(--color-surface)] shadow-warm-md md:hidden"
      style={{ paddingBottom: 'env(safe-area-inset-bottom)' }}
    >
      {TABS.map((tab) => (
        <NavLink
          key={tab.to}
          to={tab.to}
          aria-label={t(tab.key)}
          className={({ isActive }) =>
            `flex flex-1 flex-col items-center gap-0.5 py-2 text-xs ${
              isActive ? 'text-saffron-700 dark:text-saffron-300' : 'text-[var(--color-text-muted)]'
            }`
          }
        >
          <span aria-hidden="true" className="text-lg">{tab.icon}</span>
          <span>{t(tab.key)}</span>
        </NavLink>
      ))}
    </nav>
  );
}

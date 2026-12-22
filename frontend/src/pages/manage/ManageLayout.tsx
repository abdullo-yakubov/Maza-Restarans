import { NavLink, Outlet, useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';

const TABS = [
  { to: '', key: 'manage.tabs.dashboard' },
  { to: 'profile', key: 'manage.tabs.profile' },
  { to: 'menu', key: 'manage.tabs.menu' },
  { to: 'media', key: 'manage.tabs.media' },
  { to: 'hours', key: 'manage.tabs.hours' },
  { to: 'reviews', key: 'manage.tabs.reviews' },
  { to: 'vacancies', key: 'manage.tabs.vacancies' },
  { to: 'promotion', key: 'manage.tabs.promotion' },
  { to: 'bookings', key: 'manage.tabs.bookings' },
  { to: 'banquets', key: 'manage.tabs.banquets' },
];

export default function ManageLayout() {
  const { t } = useTranslation();
  const { venueId } = useParams<{ venueId: string }>();

  return (
    <div className="mx-auto max-w-3xl p-4">
      <nav className="mb-4 flex flex-wrap gap-1 border-b pb-2 text-sm" aria-label={t('manage.pickerTitle')}>
        {TABS.map((tab) => (
          <NavLink
            key={tab.to}
            to={`/manage/${venueId}/${tab.to}`}
            end={tab.to === ''}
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

import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetManageStatsQuery, useUpdateManageOccupancyMutation } from '../../features/manage/manageApi';

const OCCUPANCY_OPTIONS = ['free', 'busy', 'full'] as const;

function KpiCard({ label, value }: { label: string; value: number | string }) {
  return (
    <div className="rounded border p-3 text-center">
      <div className="text-2xl font-semibold">{value}</div>
      <div className="text-xs text-gray-500">{label}</div>
    </div>
  );
}

const RANGE_OPTIONS = [7, 30] as const;

export default function ManageDashboardPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const [days, setDays] = useState<7 | 30>(30);
  const { data, isLoading } = useGetManageStatsQuery({ id: venueId, days });
  const [updateOccupancy, { isLoading: isUpdatingOccupancy }] = useUpdateManageOccupancyMutation();

  if (isLoading || !data) return <div>{t('common.loading')}</div>;

  const maxViews = Math.max(1, ...data.series.map((p) => p.views));

  return (
    <div>
      <div className="mb-4 flex items-center gap-2">
        <span className="text-xs text-gray-500">{t('manage.occupancy.label')}</span>
        {OCCUPANCY_OPTIONS.map((status) => (
          <button
            key={status}
            type="button"
            disabled={isUpdatingOccupancy}
            onClick={() => updateOccupancy({ id: venueId, status })}
            className="rounded-pill border px-3 py-1.5 text-xs font-medium border-[var(--color-border)] text-[var(--color-text-muted)] hover:border-saffron-500"
          >
            {t(`search.occupancy.${status}`)}
          </button>
        ))}
      </div>

      <div className="mb-4 flex gap-2">
        {RANGE_OPTIONS.map((d) => (
          <button
            key={d}
            type="button"
            onClick={() => setDays(d)}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
              days === d ? 'border-lapis-700 bg-lapis-700 text-cream-50' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            {d === 7 ? t('manage.stats.last7') : t('manage.stats.last30')}
          </button>
        ))}
      </div>

      <div className="mb-4 grid grid-cols-2 gap-2 sm:grid-cols-6">
        <KpiCard label={t('manage.stats.views')} value={data.totalViews} />
        <KpiCard label={t('manage.stats.calls')} value={data.totalCalls} />
        <KpiCard label={t('manage.stats.routes')} value={data.totalRoutes} />
        <KpiCard label={t('manage.stats.clicks')} value={data.totalClicks} />
        <KpiCard label={t('manage.stats.bookings')} value={data.totalBookings} />
        <KpiCard label={t('manage.stats.conversionRate')} value={`${data.conversionRate}%`} />
      </div>

      <h2 className="mb-2 text-sm font-medium text-gray-600">{t('manage.stats.viewsByDay')}</h2>
      <div className="flex h-32 items-end gap-1" role="img" aria-label={t('manage.stats.viewsByDay')}>
        {data.series.map((p) => (
          <div
            key={p.date}
            title={`${p.date}: ${p.views}`}
            className="flex-1 rounded-t bg-purple-500"
            style={{ height: `${(p.views / maxViews) * 100}%`, minHeight: 2 }}
          />
        ))}
      </div>
    </div>
  );
}

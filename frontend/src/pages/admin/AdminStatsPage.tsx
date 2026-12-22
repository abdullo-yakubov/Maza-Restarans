import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetAdminStatsOverviewQuery, type TopVenue } from '../../features/admin/adminApi';

function Stat({ label, value }: { label: string; value: number }) {
  return (
    <div className="rounded border p-3 text-center">
      <div className="text-2xl font-semibold">{value}</div>
      <div className="text-xs text-gray-500">{label}</div>
    </div>
  );
}

function BarChart({ items, valueKey, formatValue }: { items: TopVenue[]; valueKey: 'views' | 'ratingOverall'; formatValue?: (v: number) => string }) {
  const max = Math.max(1, ...items.map((i) => i[valueKey]));
  return (
    <div className="space-y-1.5">
      {items.map((item) => (
        <div key={item.id} className="flex items-center gap-2 text-sm">
          <span className="w-32 shrink-0 truncate" title={item.name}>
            {item.name}
          </span>
          <div className="h-3 flex-1 rounded bg-gray-100">
            <div
              className="h-3 rounded bg-purple-500"
              style={{ width: `${(item[valueKey] / max) * 100}%` }}
            />
          </div>
          <span className="w-12 shrink-0 text-right text-xs text-gray-600">
            {formatValue ? formatValue(item[valueKey]) : item[valueKey]}
          </span>
        </div>
      ))}
      {items.length === 0 && <p className="text-sm text-gray-500">—</p>}
    </div>
  );
}

export default function AdminStatsPage() {
  const { t } = useTranslation();
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const { data, isLoading } = useGetAdminStatsOverviewQuery({ from: from || undefined, to: to || undefined });

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-end gap-2">
        <label className="text-xs text-gray-500">
          {t('admin.stats.from')}
          <input type="date" className="ml-1 rounded border px-2 py-1 text-sm" value={from} onChange={(e) => setFrom(e.target.value)} />
        </label>
        <label className="text-xs text-gray-500">
          {t('admin.stats.to')}
          <input type="date" className="ml-1 rounded border px-2 py-1 text-sm" value={to} onChange={(e) => setTo(e.target.value)} />
        </label>
      </div>

      {isLoading || !data ? (
        <div>{t('common.loading')}</div>
      ) : (
        <>
          <div className="mb-4 grid grid-cols-2 gap-2 sm:grid-cols-4">
            <Stat label={`${t('admin.stats.users')} (всего)`} value={data.totalUsers} />
            <Stat label={`${t('admin.stats.users')} (активные)`} value={data.activeUsers} />
            <Stat label={`${t('admin.stats.users')} (новые)`} value={data.newUsersInPeriod} />
            <Stat label={`${t('admin.stats.venues')} (всего)`} value={data.totalVenues} />
            <Stat label={`${t('admin.stats.venues')} (опубликовано)`} value={data.publishedVenues} />
            <Stat label={`${t('admin.stats.venues')} (проверено)`} value={data.verifiedVenues} />
            <Stat label={`${t('admin.stats.reviews')} (всего)`} value={data.totalReviews} />
            <Stat label={`${t('admin.stats.reviews')} (на модерации)`} value={data.pendingReviews} />
          </div>

          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.stats.topByViews')}</h2>
          <div className="mb-4">
            <BarChart items={data.topByViews} valueKey="views" />
          </div>

          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.stats.topByRating')}</h2>
          <BarChart items={data.topByRating} valueKey="ratingOverall" formatValue={(v) => v.toFixed(1)} />
        </>
      )}
    </div>
  );
}

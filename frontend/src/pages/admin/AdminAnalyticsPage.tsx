import { useMemo, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetAnalyticsFunnelQuery, useGetAnalyticsOverviewQuery, type TopVenueEvent } from '../../features/admin/adminApi';

function Stat({ label, value }: { label: string; value: number }) {
  return (
    <div className="rounded border p-3 text-center">
      <div className="text-2xl font-semibold">{value}</div>
      <div className="text-xs text-gray-500">{label}</div>
    </div>
  );
}

function HorizontalBar({ label, value, max, formatValue }: { label: string; value: number; max: number; formatValue?: (v: number) => string }) {
  return (
    <div className="flex items-center gap-2 text-sm">
      <span className="w-32 shrink-0 truncate" title={label}>
        {label}
      </span>
      <div className="h-3 flex-1 rounded bg-gray-100">
        <div className="h-3 rounded bg-purple-500" style={{ width: `${max === 0 ? 0 : (value / max) * 100}%` }} />
      </div>
      <span className="w-16 shrink-0 text-right text-xs text-gray-600">{formatValue ? formatValue(value) : value}</span>
    </div>
  );
}

function TopVenuesList({ items }: { items: TopVenueEvent[] }) {
  const max = Math.max(1, ...items.map((i) => i.count));
  return (
    <div className="space-y-1.5">
      {items.map((item) => (
        <HorizontalBar key={item.venueId} label={item.venueName} value={item.count} max={max} />
      ))}
      {items.length === 0 && <p className="text-sm text-gray-500">—</p>}
    </div>
  );
}

export default function AdminAnalyticsPage() {
  const { t } = useTranslation();
  const [from, setFrom] = useState('');
  const [to, setTo] = useState('');
  const params = { from: from || undefined, to: to || undefined };

  const { data: funnel, isLoading: funnelLoading } = useGetAnalyticsFunnelQuery(params);
  const { data: overview, isLoading: overviewLoading } = useGetAnalyticsOverviewQuery(params);

  const dailyTotals = useMemo(() => {
    if (!overview) return [];
    const byDate = new Map<string, number>();
    for (const point of overview.dailySeries) {
      byDate.set(point.date, (byDate.get(point.date) ?? 0) + point.count);
    }
    return Array.from(byDate.entries())
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([date, count]) => ({ date, count }));
  }, [overview]);

  const maxFunnelCount = funnel ? Math.max(1, ...funnel.steps.map((s) => s.sessionCount)) : 1;
  const maxDailyCount = Math.max(1, ...dailyTotals.map((d) => d.count));

  return (
    <div>
      <div className="mb-4 flex flex-wrap items-end gap-2">
        <label className="text-xs text-gray-500">
          {t('admin.analytics.from')}
          <input type="date" className="ml-1 rounded border px-2 py-1 text-sm" value={from} onChange={(e) => setFrom(e.target.value)} />
        </label>
        <label className="text-xs text-gray-500">
          {t('admin.analytics.to')}
          <input type="date" className="ml-1 rounded border px-2 py-1 text-sm" value={to} onChange={(e) => setTo(e.target.value)} />
        </label>
      </div>

      <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.analytics.funnel')}</h2>
      {funnelLoading || !funnel ? (
        <div>{t('common.loading')}</div>
      ) : (
        <div className="mb-4 space-y-2">
          {funnel.steps.map((step) => (
            <div key={step.eventType} className="flex items-center gap-3 text-sm">
              <span className="w-28 shrink-0 capitalize">{step.eventType}</span>
              <div className="h-4 flex-1 rounded bg-gray-100">
                <div className="h-4 rounded bg-purple-500" style={{ width: `${(step.sessionCount / maxFunnelCount) * 100}%` }} />
              </div>
              <span className="w-16 shrink-0 text-right text-xs text-gray-600">{step.sessionCount}</span>
              <span className="w-32 shrink-0 text-right text-xs text-gray-500">
                {(step.conversionFromPrevious * 100).toFixed(0)}% {t('admin.analytics.fromPrevious')}
              </span>
            </div>
          ))}
          {funnel.steps.length === 0 && <p className="text-sm text-gray-500">—</p>}
        </div>
      )}

      {overviewLoading || !overview ? (
        <div>{t('common.loading')}</div>
      ) : (
        <>
          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.analytics.eventsByType')}</h2>
          <div className="mb-4 grid grid-cols-2 gap-2 sm:grid-cols-5">
            {overview.totalsByType.map((e) => (
              <Stat key={e.eventType} label={e.eventType} value={e.count} />
            ))}
            {overview.totalsByType.length === 0 && <p className="text-sm text-gray-500">—</p>}
          </div>

          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.analytics.dailyTrend')}</h2>
          <div className="mb-4 space-y-1">
            {dailyTotals.map((d) => (
              <HorizontalBar key={d.date} label={d.date} value={d.count} max={maxDailyCount} />
            ))}
            {dailyTotals.length === 0 && <p className="text-sm text-gray-500">—</p>}
          </div>

          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.analytics.topVenuesByViews')}</h2>
          <div className="mb-4">
            <TopVenuesList items={overview.topVenuesByViews} />
          </div>

          <h2 className="mb-2 text-sm font-medium text-gray-600">{t('admin.analytics.topVenuesByBookings')}</h2>
          <TopVenuesList items={overview.topVenuesByBookings} />
        </>
      )}
    </div>
  );
}

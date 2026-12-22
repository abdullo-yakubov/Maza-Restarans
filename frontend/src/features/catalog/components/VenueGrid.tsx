import { useEffect, useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import { motion } from 'framer-motion';
import type { VenueListItem } from '../venuesApi';
import { FEATURE_ICONS } from '../catalogReference';
import VenueCard from './VenueCard';
import VenueCardSkeleton from './VenueCardSkeleton';
import EmptyState from './EmptyState';
import { IkatDivider } from '../../../shared/ui/IkatDivider';

function VenueCardCompact({ venue }: { venue: VenueListItem }) {
  const { t } = useTranslation();
  return (
    <Link
      to={`/venue/${venue.id}`}
      className="flex gap-3 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-2.5 shadow-warm-sm transition-shadow hover:shadow-warm-md"
    >
      <img
        src={venue.coverUrl ?? 'https://placehold.co/120x90?text=Maza'}
        alt={venue.name}
        loading="lazy"
        className="h-[90px] w-[120px] flex-shrink-0 rounded-card object-cover"
      />
      <div className="flex min-w-0 flex-1 flex-col justify-center gap-1">
        <div className="flex items-center gap-1.5 text-xs">
          <span className="font-semibold uppercase text-lapis-700 dark:text-saffron-300">{t(`categories.${venue.categoryCode}`)}</span>
          <span className={venue.openNow ? 'text-halal' : 'text-pomegranate-500'}>
            {venue.openNow ? t('search.open') : t('search.closed')}
          </span>
        </div>
        <h3 className="font-display truncate text-base font-semibold leading-tight">{venue.name}</h3>
        <p className="text-sm text-[var(--color-text-muted)]">
          ★ {venue.ratingOverall.toFixed(1)} ({venue.reviewsCount})
          {venue.distanceMeters != null && ` · ${venue.distanceMeters < 1000 ? `${Math.round(venue.distanceMeters)} м` : `${(venue.distanceMeters / 1000).toFixed(1)} км`}`}
        </p>
        <p className="flex items-center gap-1.5 text-sm text-[var(--color-text-muted)]">
          {venue.priceLevel != null && <span>{'₸'.repeat(venue.priceLevel)}</span>}
          {venue.featureCodes.slice(0, 3).map((f) => <span key={f}>{FEATURE_ICONS[f] ?? ''}</span>)}
        </p>
      </div>
    </Link>
  );
}

export default function VenueGrid({
  items,
  totalCount,
  isLoading,
  isFetching,
  hasMore,
  onLoadMore,
  onResetFilters,
}: {
  items: VenueListItem[] | undefined;
  totalCount: number | undefined;
  isLoading: boolean;
  isFetching: boolean;
  hasMore: boolean;
  onLoadMore: () => void;
  onResetFilters: () => void;
}) {
  const { t } = useTranslation();
  const [viewMode, setViewMode] = useState<'list' | 'grid'>('list');
  const sentinelRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (!sentinelRef.current || !hasMore || isFetching) return;
    const observer = new IntersectionObserver((entries) => {
      if (entries[0]?.isIntersecting) onLoadMore();
    });
    observer.observe(sentinelRef.current);
    return () => observer.disconnect();
  }, [hasMore, isFetching, onLoadMore]);

  if (isLoading) {
    return (
      <div className="space-y-3">
        {Array.from({ length: 4 }).map((_, i) => (
          <VenueCardSkeleton key={i} />
        ))}
      </div>
    );
  }

  if (!items || items.length === 0) {
    return <EmptyState onReset={onResetFilters} />;
  }

  return (
    <div>
      <div className="mb-3 flex items-center justify-between">
        <p className="text-sm text-[var(--color-text-muted)]">{t('search.resultsCount', { count: totalCount ?? items.length })}</p>
        <div className="flex gap-1">
          <button
            type="button"
            onClick={() => setViewMode('list')}
            aria-label={t('search.viewList')}
            className={`hidden h-8 w-8 items-center justify-center rounded-card border md:flex ${viewMode === 'list' ? 'border-lapis-700 bg-lapis-700 text-cream-50' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'}`}
          >
            ≡
          </button>
          <button
            type="button"
            onClick={() => setViewMode('grid')}
            aria-label={t('search.viewGrid')}
            className={`hidden h-8 w-8 items-center justify-center rounded-card border md:flex ${viewMode === 'grid' ? 'border-lapis-700 bg-lapis-700 text-cream-50' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'}`}
          >
            ⊞
          </button>
          <Link
            to="/map"
            aria-label={t('search.viewMap')}
            className="flex h-8 items-center gap-1 rounded-card border border-[var(--color-border)] px-2.5 text-xs font-semibold text-[var(--color-text-muted)]"
          >
            🗺️ {t('search.viewMap')}
          </Link>
        </div>
      </div>

      <div className={viewMode === 'grid' ? 'grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3' : 'space-y-3 md:space-y-3'}>
        {items.map((v, i) => (
          <motion.div
            key={v.id}
            initial={{ opacity: 0, y: 16 }}
            whileInView={{ opacity: 1, y: 0 }}
            viewport={{ once: true, margin: '-5%' }}
            transition={{ delay: Math.min(i, 6) * 0.05, duration: 0.3 }}
          >
            {viewMode === 'grid' ? <VenueCard venue={v} /> : <VenueCardCompact venue={v} />}
          </motion.div>
        ))}
      </div>

      {hasMore && (
        <div ref={sentinelRef} className="py-4">
          {isFetching && <VenueCardSkeleton />}
        </div>
      )}

      {!hasMore && (
        <div className="flex flex-col items-center gap-2 py-8 text-center">
          <IkatDivider />
          <p className="text-sm text-[var(--color-text-muted)]">{t('search.endOfResults', { count: totalCount ?? items.length })}</p>
        </div>
      )}
    </div>
  );
}

import { useTranslation } from 'react-i18next';
import type { VenueDetail } from '../venuesApi';
import { CATEGORY_COLORS, FEATURE_ICONS } from '../catalogReference';
import { Badge } from '../../../shared/ui/badge';

export default function VenueHeader({ venue }: { venue: VenueDetail }) {
  const { t } = useTranslation();
  const categoryClass = CATEGORY_COLORS[venue.categoryCode] ?? CATEGORY_COLORS.restaurant;

  return (
    <div className="space-y-3 p-4">
      <div className="flex flex-wrap items-center gap-2">
        <span className={`rounded-pill px-2.5 py-1 text-xs font-semibold uppercase tracking-wide ${categoryClass}`}>
          {t(`categories.${venue.categoryCode}`)}
        </span>
        <span className="inline-flex items-center gap-1.5 text-sm font-medium">
          <span className={`h-1.5 w-1.5 rounded-full ${venue.openNow ? 'bg-halal' : 'bg-pomegranate-500'}`} />
          <span className={venue.openNow ? 'text-halal' : 'text-pomegranate-500'}>
            {venue.openNow ? t('search.open') : t('search.closed')}
          </span>
        </span>
      </div>

      <div className="flex items-center gap-2">
        <h1 className="font-display text-[28px] font-semibold leading-tight text-lapis-900 dark:text-cream-50 md:text-[36px]">
          {venue.name}
        </h1>
      </div>

      {venue.isVerified && (
        <Badge variant="default" className="bg-lapis-100 text-lapis-700 dark:bg-lapis-700/25 dark:text-lapis-100">
          ✓ {t('search.verified')}
        </Badge>
      )}

      <div className="flex flex-wrap items-center gap-2 text-sm">
        <span className="inline-flex items-center gap-1 font-semibold text-saffron-700 dark:text-saffron-300">
          <span aria-hidden="true">★</span> {venue.ratingOverall.toFixed(1)}
        </span>
        <span className="text-[var(--color-text-muted)]">({venue.reviewsCount} {t('venue.reviews').toLowerCase()})</span>
      </div>

      <div className="flex flex-wrap items-center gap-2 text-sm text-[var(--color-text-muted)]">
        {venue.cuisines.length > 0 && <span>{venue.cuisines.map((c) => c.nameRu).join(', ')}</span>}
        {venue.priceLevel != null && (
          <>
            <span aria-hidden="true">·</span>
            <span>{'₸'.repeat(venue.priceLevel)}</span>
          </>
        )}
        {venue.avgCheck != null && (
          <>
            <span aria-hidden="true">·</span>
            <span>~{venue.avgCheck} {t('venue.avgCheck').toLowerCase()}</span>
          </>
        )}
      </div>

      {venue.features.length > 0 && (
        <div className="flex items-center gap-2 overflow-x-auto pb-1">
          {venue.isHalal && (
            <span className="flex flex-shrink-0 items-center gap-1 rounded-pill bg-halal/10 px-3 py-1.5 text-xs font-semibold text-halal dark:bg-halal/20">
              🅗 {t('search.halal')}
            </span>
          )}
          {venue.features.map((f) => (
            <span
              key={f.code}
              className="flex flex-shrink-0 items-center gap-1 rounded-pill border border-[var(--color-border)] px-3 py-1.5 text-xs font-medium text-[var(--color-text-muted)]"
            >
              {FEATURE_ICONS[f.code] ?? ''} {t(`features.${f.code}`)}
            </span>
          ))}
        </div>
      )}
    </div>
  );
}

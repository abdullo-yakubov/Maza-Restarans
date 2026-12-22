import { Link } from 'react-router-dom';
import type { VenueListItem } from '../../../features/catalog/venuesApi';
import { useTranslation } from 'react-i18next';

export default function VenueCardInline({ venue }: { venue: VenueListItem }) {
  const { t } = useTranslation();

  const priceString = venue.priceLevel ? '$'.repeat(venue.priceLevel) : '';
  const distanceString = venue.distanceMeters
    ? venue.distanceMeters >= 1000
      ? `${(venue.distanceMeters / 1000).toFixed(1)} км`
      : `${venue.distanceMeters} м`
    : null;

  return (
    <Link
      to={`/venue/${venue.id}`}
      className="flex items-center gap-3 overflow-hidden rounded-xl border border-lapis-100/50 bg-[var(--color-surface)] p-2 shadow-warm-sm transition-all hover:border-lapis-300 hover:shadow-warm-md dark:border-lapis-900/50 dark:hover:border-lapis-700"
    >
      {venue.coverUrl ? (
        <img
          src={venue.coverUrl}
          alt={venue.name}
          className="h-20 w-20 flex-shrink-0 rounded-lg object-cover"
        />
      ) : (
        <div className="flex h-20 w-20 flex-shrink-0 items-center justify-center rounded-lg bg-lapis-50 text-lapis-300 dark:bg-lapis-900/30">
          🍽
        </div>
      )}

      <div className="flex flex-1 flex-col min-w-0">
        <h4 className="truncate font-display text-base font-semibold text-lapis-900 dark:text-cream-100">
          {venue.name}
        </h4>

        <div className="mt-0.5 flex items-center gap-2 text-xs text-[var(--color-text-muted)]">
          <span className="font-semibold text-saffron-500">⭐ {venue.ratingOverall.toFixed(1)}</span>
          {priceString && <span>• {priceString}</span>}
        </div>

        <div className="mt-1 flex items-center gap-2 text-xs">
          {venue.isHalal && (
            <span className="inline-flex items-center gap-0.5 rounded bg-green-50 px-1 py-0.5 font-medium text-green-700 dark:bg-green-950/30 dark:text-green-400">
              <span className="text-[10px]">🅗</span> {t('assistant.quickReplies.halal', 'Халол')}
            </span>
          )}
          {distanceString && (
            <span className="text-[var(--color-text-muted)]">📍 {distanceString}</span>
          )}
        </div>
      </div>

      <div className="pr-2 text-lapis-500 dark:text-saffron-300 font-semibold text-sm">
        {t('map.openVenue', 'Открыть')} →
      </div>
    </Link>
  );
}

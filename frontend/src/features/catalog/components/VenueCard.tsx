import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import type { VenueListItem } from '../venuesApi';
import { useToggleFavoriteMutation } from '../../favorites/favoritesApi';
import { FEATURE_ICONS } from '../catalogReference';
import { useLiteMode } from '../../../app/useLiteMode';
import { thumbnailUrl } from '../../../shared/lib/imageUrl';
import { Badge } from '../../../shared/ui/badge';
import { Button } from '../../../shared/ui/button';

const MAX_VISIBLE_FEATURES = 4;

function FavoriteButton({ venueId, initial }: { venueId: string; initial: boolean }) {
  const { t } = useTranslation();
  const [favorited, setFavorited] = useState(initial);
  const [toggleFavorite] = useToggleFavoriteMutation();

  const handleClick = (e: React.MouseEvent) => {
    e.preventDefault();
    e.stopPropagation();
    const next = !favorited;
    setFavorited(next);
    toggleFavorite({ venueId, favorite: next }).catch(() => setFavorited(!next));
  };

  return (
    <motion.button
      type="button"
      onClick={handleClick}
      whileTap={{ scale: 0.8 }}
      aria-pressed={favorited}
      aria-label={t('venue.favoriteButton')}
      className="flex h-8 w-8 items-center justify-center rounded-full bg-lapis-900/55 text-base text-cream-50 backdrop-blur-sm"
    >
      <motion.span
        key={favorited ? 'on' : 'off'}
        initial={{ scale: 0.5 }}
        animate={{ scale: 1 }}
        transition={{ type: 'spring', stiffness: 400, damping: 15 }}
        className={favorited ? 'text-pomegranate-500' : ''}
      >
        {favorited ? '♥' : '♡'}
      </motion.span>
    </motion.button>
  );
}

function PriceDots({ level }: { level: number }) {
  return (
    <span className="inline-flex items-center gap-0.5" aria-label={`${level}/4`}>
      {Array.from({ length: 4 }).map((_, i) => (
        <span
          key={i}
          className={`h-1.5 w-1.5 rounded-full ${i < level ? 'bg-saffron-500' : 'bg-[var(--color-border)]'}`}
        />
      ))}
    </span>
  );
}

export default function VenueCard({ venue }: { venue: VenueListItem }) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const lite = useLiteMode();

  return (
    <motion.div
      initial={{ opacity: 0, y: 12 }}
      animate={{ opacity: 1, y: 0 }}
      whileHover={{ y: -4 }}
      transition={{ duration: 0.25, ease: 'easeOut' }}
      className="group overflow-hidden rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] shadow-warm-sm transition-shadow hover:shadow-warm-lg"
    >
      <Link to={`/venue/${venue.id}`} className="block">
        <div className="relative aspect-video w-full overflow-hidden bg-lapis-100 dark:bg-lapis-900">
          {lite ? (
            <div className="h-full w-full" aria-hidden="true" />
          ) : (
            <img
              src={venue.coverUrl ? thumbnailUrl(venue.coverUrl, 480, 360) : 'https://placehold.co/480x360?text=Maza'}
              alt={venue.name}
              loading="lazy"
              decoding="async"
              className="h-full w-full object-cover transition-transform duration-300 group-hover:scale-105"
            />
          )}

          <div className="absolute left-2.5 top-2.5 flex flex-wrap gap-1.5">
            <Badge variant="outline" className="border-white/40 bg-lapis-900/55 text-cream-50 backdrop-blur-sm">
              {t(`categories.${venue.categoryCode}`)}
            </Badge>
            {venue.isVerified && <Badge variant="success">{t('search.verified')}</Badge>}
            {venue.isSecretGuestVerified && <Badge variant="accent">{t('search.secretGuest')}</Badge>}
            {venue.isHalal && <Badge variant="halal">{t('search.halal')}</Badge>}
            {venue.isNew && <Badge variant="accent">{t('search.newBadge')}</Badge>}
            {venue.occupancyStatus && (
              <Badge variant={venue.occupancyStatus === 'free' ? 'success' : venue.occupancyStatus === 'busy' ? 'outline' : 'muted'}>
                {t(`search.occupancy.${venue.occupancyStatus}`)}
              </Badge>
            )}
          </div>
          <div className="absolute right-2.5 top-2.5 flex items-center gap-1.5">
            <Badge variant={venue.openNow ? 'success' : 'muted'} className="bg-cream-50/90 backdrop-blur-sm dark:bg-lapis-900/70">
              {venue.openNow ? t('search.open') : t('search.closed')}
            </Badge>
            <FavoriteButton venueId={venue.id} initial={venue.isFavorited ?? false} />
          </div>
        </div>

        <div className="space-y-2 p-4">
          <div className="flex items-start justify-between gap-2">
            <h3 className="font-display truncate text-lg font-semibold leading-tight">{venue.name}</h3>
            <span className="flex flex-shrink-0 items-center gap-1 text-sm font-semibold text-saffron-700 dark:text-saffron-300">
              <span aria-hidden="true">★</span> {venue.ratingOverall.toFixed(1)}
            </span>
          </div>

          <div className="flex items-center gap-2 text-sm text-[var(--color-text-muted)]">
            <span>({venue.reviewsCount})</span>
            {venue.distanceMeters != null && (
              <>
                <span aria-hidden="true">·</span>
                <span>
                  {venue.distanceMeters < 1000
                    ? `${Math.round(venue.distanceMeters)} м`
                    : `${(venue.distanceMeters / 1000).toFixed(1)} км`}
                </span>
              </>
            )}
            {venue.avgCheck != null && (
              <>
                <span aria-hidden="true">·</span>
                <span>{t('search.avgCheckValue', { amount: venue.avgCheck })}</span>
              </>
            )}
            {venue.priceLevel != null && (
              <>
                <span aria-hidden="true">·</span>
                <PriceDots level={venue.priceLevel} />
              </>
            )}
          </div>

          {venue.featureCodes.length > 0 && (
            <div className="flex items-center gap-2 pt-0.5 text-base">
              {venue.featureCodes.slice(0, MAX_VISIBLE_FEATURES).map((f) => (
                <span key={f} title={t(`features.${f}`)} className="text-lapis-700 dark:text-saffron-300">
                  {FEATURE_ICONS[f] ?? ''}
                </span>
              ))}
              {venue.featureCodes.length > MAX_VISIBLE_FEATURES && (
                <span className="text-xs font-medium text-[var(--color-text-muted)]">
                  +{venue.featureCodes.length - MAX_VISIBLE_FEATURES} {t('search.moreFeatures')}
                </span>
              )}
            </div>
          )}
        </div>
      </Link>

      <div className="flex gap-2 border-t border-[var(--color-border)] p-3 pt-3">
        <Button
          size="sm"
          variant="accent"
          className="flex-1"
          onClick={(e) => {
            e.preventDefault();
            navigate(`/venue/${venue.id}/booking`);
          }}
        >
          {t('search.bookNow', 'Забронировать')}
        </Button>
        <Link
          to={`/venue/${venue.id}`}
          className="flex-1 inline-flex items-center justify-center rounded-pill border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-xs font-semibold hover:bg-[var(--color-border)]/40 transition-colors"
        >
          {t('search.details', 'Подробнее')}
        </Link>
      </div>
    </motion.div>
  );
}

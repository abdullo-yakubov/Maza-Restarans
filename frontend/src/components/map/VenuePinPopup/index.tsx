import { motion, AnimatePresence } from 'framer-motion';
import { Link } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import type { VenueDetail } from '../../../features/catalog/venuesApi';
import { thumbnailUrl } from '../../../shared/lib/imageUrl';

interface VenuePinPopupProps {
  venue: VenueDetail | null;
  onClose: () => void;
}

export default function VenuePinPopup({ venue, onClose }: VenuePinPopupProps) {
  const { t } = useTranslation();
  if (!venue) return null;

  const priceString = venue.priceLevel ? '$'.repeat(venue.priceLevel) : '';

  return (
    <AnimatePresence>
      <div className="fixed inset-0 z-50 flex items-end justify-center sm:hidden">
        {/* Overlay */}
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 0.4 }}
          exit={{ opacity: 0 }}
          onClick={onClose}
          className="absolute inset-0 bg-black"
        />

        {/* Bottom Sheet Card */}
        <motion.div
          initial={{ y: '100%' }}
          animate={{ y: 0 }}
          exit={{ y: '100%' }}
          transition={{ type: 'spring', damping: 25, stiffness: 220 }}
          drag="y"
          dragConstraints={{ top: 0, bottom: 200 }}
          dragElastic={{ top: 0.1, bottom: 0.5 }}
          onDragEnd={(_, info) => {
            if (info.offset.y > 100) {
              onClose();
            }
          }}
          className="relative w-full rounded-t-3xl bg-[var(--color-surface)] shadow-warm-lg"
        >
          {/* Drag Handle */}
          <div className="mx-auto my-3 h-1.5 w-12 rounded-full bg-lapis-100 dark:bg-lapis-900/50" />

          {/* Photo */}
          {venue.media && venue.media.length > 0 ? (
            <img
              src={thumbnailUrl(venue.media.find((m) => m.isCover)?.url || venue.media[0].url, 480, 240)}
              alt={venue.name}
              loading="lazy"
              decoding="async"
              className="h-40 w-full object-cover"
            />
          ) : (
            <div className="flex h-40 w-full items-center justify-center bg-lapis-50 text-lapis-300 dark:bg-lapis-900/30">
              🍽
            </div>
          )}

          <div className="p-4 space-y-2">
            <div className="flex items-center gap-2 text-xs font-semibold text-[var(--color-text-muted)]">
              <span>{venue.categoryCode.toUpperCase()}</span>
              <span>•</span>
              <span className="text-saffron-500">⭐ {venue.ratingOverall.toFixed(1)}</span>
            </div>

            <h3 className="font-display text-xl font-bold text-lapis-900 dark:text-cream-100">
              {venue.name}
            </h3>

            <div className="flex items-center gap-3 text-sm text-[var(--color-text-muted)]">
              {priceString && <span className="font-bold">{priceString}</span>}
              {venue.avgCheck && <span>~{venue.avgCheck} сомони</span>}
              {venue.isHalal && (
                <span className="rounded bg-green-50 px-1 py-0.5 font-medium text-green-700 dark:bg-green-950/30 dark:text-green-400">
                  🅗 Халол
                </span>
              )}
            </div>

            <div className="pt-2">
              <Link
                to={`/venue/${venue.id}`}
                className="flex w-full items-center justify-center rounded-xl bg-lapis-700 py-3 text-center text-sm font-semibold text-white transition-colors hover:bg-lapis-900 dark:bg-saffron-500 dark:text-lapis-900 dark:hover:bg-saffron-700 cursor-pointer"
              >
                {t('map.openVenue', 'Открыть карточку')} →
              </Link>
            </div>
          </div>
        </motion.div>
      </div>

      {/* Desktop view sidebar details (if preferred to pop over Map) */}
      <div className="hidden sm:block">
        {/* We can let MapPage orchestrate it in the sidebar */}
      </div>
    </AnimatePresence>
  );
}

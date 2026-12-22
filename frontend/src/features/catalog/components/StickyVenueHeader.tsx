import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { motion, AnimatePresence } from 'framer-motion';
import { useNavigate } from 'react-router-dom';
import { Button } from '../../../shared/ui/button';

export default function StickyVenueHeader({
  name,
  ratingOverall,
  reviewsCount,
  onBook,
  onCall,
  phone,
}: {
  name: string;
  ratingOverall: number;
  reviewsCount: number;
  onBook: () => void;
  onCall?: () => void;
  phone: string | null;
}) {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [visible, setVisible] = useState(false);

  useEffect(() => {
    const onScroll = () => setVisible(window.scrollY > 280);
    onScroll();
    window.addEventListener('scroll', onScroll, { passive: true });
    return () => window.removeEventListener('scroll', onScroll);
  }, []);

  return (
    <AnimatePresence>
      {visible && (
        <motion.div
          initial={{ y: -64, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          exit={{ y: -64, opacity: 0 }}
          transition={{ duration: 0.2 }}
          className="fixed inset-x-0 top-0 z-40 flex items-center gap-3 border-b border-[var(--color-border)] bg-[var(--color-surface)]/95 px-3 py-2.5 shadow-warm-sm backdrop-blur-sm"
        >
          <button
            type="button"
            onClick={() => navigate(-1)}
            aria-label="Back"
            className="flex h-8 w-8 flex-shrink-0 items-center justify-center rounded-full text-lapis-900 dark:text-cream-50"
          >
            ←
          </button>
          <div className="min-w-0 flex-1">
            <p className="truncate text-sm font-semibold text-lapis-900 dark:text-cream-50">{name}</p>
            <p className="text-xs text-[var(--color-text-muted)]">
              ★ {ratingOverall.toFixed(1)} · {reviewsCount} {t('venue.reviews').toLowerCase()}
            </p>
          </div>
          {phone && onCall && (
            <button
              type="button"
              onClick={onCall}
              aria-label={t('venue.callButton')}
              className="flex h-9 w-9 flex-shrink-0 items-center justify-center rounded-full border border-[var(--color-border)] text-sm"
            >
              📞
            </button>
          )}
          <Button variant="accent" className="flex-shrink-0 px-4" onClick={onBook}>
            {t('booking.bookButton')}
          </Button>
        </motion.div>
      )}
    </AnimatePresence>
  );
}

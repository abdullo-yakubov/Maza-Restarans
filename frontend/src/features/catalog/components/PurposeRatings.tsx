import { useMemo, useRef } from 'react';
import { useTranslation } from 'react-i18next';
import { motion, useInView, useReducedMotion } from 'framer-motion';
import type { ReviewItem } from '../venuesApi';
import { PURPOSE_ICONS } from '../catalogReference';

function average(review: ReviewItem) {
  const { food, service, atmosphere, price, cleanliness } = review.ratings;
  return (food + service + atmosphere + price + cleanliness) / 5;
}

function Bar({ purpose, value, count, index }: { purpose: string; value: number; count: number; index: number }) {
  const { t } = useTranslation();
  const ref = useRef<HTMLDivElement | null>(null);
  const inView = useInView(ref, { once: true, margin: '-10%' });
  const reduceMotion = useReducedMotion();

  return (
    <div ref={ref} className="flex items-center gap-3 text-sm">
      <span className="flex w-28 flex-shrink-0 items-center gap-1.5 text-[var(--color-text-muted)]">
        <span aria-hidden="true">{PURPOSE_ICONS[purpose] ?? ''}</span>
        {t(`venue.reviewForm.purposes.${purpose}`)}
      </span>
      <div className="h-2 flex-1 rounded-full bg-[var(--color-border)]">
        <motion.div
          className="h-2 rounded-full bg-gradient-to-r from-lapis-300 to-lapis-700 dark:from-lapis-500 dark:to-lapis-200"
          initial={reduceMotion ? false : { width: 0 }}
          animate={{ width: inView ? `${(value / 5) * 100}%` : 0 }}
          transition={{ duration: 0.6, ease: 'easeOut', delay: index * 0.08 }}
        />
      </div>
      <span className="w-16 flex-shrink-0 text-right text-xs text-[var(--color-text-muted)]">
        {value.toFixed(1)} · {count}
      </span>
    </div>
  );
}

export default function PurposeRatings({ reviews }: { reviews: ReviewItem[] }) {
  const { t } = useTranslation();

  const rows = useMemo(() => {
    const buckets = new Map<string, { sum: number; count: number }>();
    for (const review of reviews) {
      if (!review.purpose) continue;
      const bucket = buckets.get(review.purpose) ?? { sum: 0, count: 0 };
      bucket.sum += average(review);
      bucket.count += 1;
      buckets.set(review.purpose, bucket);
    }
    return Array.from(buckets.entries())
      .map(([purpose, { sum, count }]) => ({ purpose, value: sum / count, count }))
      .sort((a, b) => b.count - a.count);
  }, [reviews]);

  if (rows.length === 0) return null;

  return (
    <div>
      <h2 className="font-display mb-3 text-lg font-semibold">{t('venue.purposeRatingsTitle')}</h2>
      <div className="space-y-2.5">
        {rows.map((row, i) => (
          <Bar key={row.purpose} purpose={row.purpose} value={row.value} count={row.count} index={i} />
        ))}
      </div>
    </div>
  );
}

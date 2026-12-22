import { useRef } from 'react';
import { useTranslation } from 'react-i18next';
import { motion, useInView, useReducedMotion } from 'framer-motion';
import type { RatingBreakdown as RatingBreakdownType } from '../venuesApi';

function Stars({ value }: { value: number }) {
  return (
    <span className="inline-flex text-saffron-500" aria-hidden="true">
      {[1, 2, 3, 4, 5].map((n) => {
        const fill = Math.max(0, Math.min(1, value - (n - 1)));
        return (
          <span key={n} className="relative inline-block w-4 text-base leading-none">
            <span className="text-[var(--color-border)]">★</span>
            <span className="absolute inset-0 overflow-hidden" style={{ width: `${fill * 100}%` }}>
              ★
            </span>
          </span>
        );
      })}
    </span>
  );
}

function Bar({ label, value, index }: { label: string; value: number; index: number }) {
  const ref = useRef<HTMLDivElement | null>(null);
  const inView = useInView(ref, { once: true, margin: '-10%' });
  const reduceMotion = useReducedMotion();

  return (
    <div ref={ref} className="flex items-center gap-3 text-sm">
      <span className="w-28 flex-shrink-0 text-[var(--color-text-muted)]">{label}</span>
      <div className="h-2 flex-1 rounded-full bg-[var(--color-border)]">
        <motion.div
          className="h-2 rounded-full bg-gradient-to-r from-saffron-300 to-saffron-500"
          initial={reduceMotion ? false : { width: 0 }}
          animate={{ width: inView ? `${(value / 5) * 100}%` : 0 }}
          transition={{ duration: 0.6, ease: 'easeOut', delay: index * 0.08 }}
        />
      </div>
      <span className="w-8 flex-shrink-0 text-right font-medium text-[var(--color-text)]">{value.toFixed(1)}</span>
    </div>
  );
}

export default function RatingBreakdown({
  ratings,
  overall,
  pricesMatchMenuScore,
  portionsMatchPhotoScore,
}: {
  ratings: RatingBreakdownType;
  overall: number;
  pricesMatchMenuScore: number | null;
  portionsMatchPhotoScore: number | null;
}) {
  const { t } = useTranslation();
  const rows: Array<[keyof RatingBreakdownType, number]> = [
    ['food', ratings.food],
    ['service', ratings.service],
    ['atmosphere', ratings.atmosphere],
    ['price', ratings.price],
    ['cleanliness', ratings.cleanliness],
  ];

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-3">
        <span className="font-display text-3xl font-semibold text-lapis-900 dark:text-cream-50">{overall.toFixed(1)}</span>
        <Stars value={overall} />
      </div>

      <div className="space-y-2.5">
        {rows.map(([key, value], i) => (
          <Bar key={key} label={t(`venue.ratingBreakdown.${key}`)} value={value} index={i} />
        ))}
      </div>

      {(pricesMatchMenuScore != null || portionsMatchPhotoScore != null) && (
        <div className="space-y-1.5">
          {pricesMatchMenuScore != null && (
            <div className="flex items-center gap-2 rounded-card bg-halal/10 px-3 py-2 text-sm text-halal dark:bg-halal/15">
              <span aria-hidden="true">✓</span>
              <span className="font-medium">{Math.round(pricesMatchMenuScore * 100)}%</span>
              <span>{t('venue.honesty.pricesMatchMenu')}</span>
            </div>
          )}
          {portionsMatchPhotoScore != null && (
            <div className="flex items-center gap-2 rounded-card bg-halal/10 px-3 py-2 text-sm text-halal dark:bg-halal/15">
              <span aria-hidden="true">✓</span>
              <span className="font-medium">{Math.round(portionsMatchPhotoScore * 100)}%</span>
              <span>{t('venue.honesty.portionsMatchPhoto')}</span>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

import { useTranslation } from 'react-i18next';
import type { PriceHistoryPoint } from '../priceHistoryApi';

export default function PriceHistoryChart({ points }: { points: PriceHistoryPoint[] }) {
  const { t } = useTranslation();

  if (points.length < 2) {
    return (
      <p className="text-sm text-[var(--color-text-muted)]">
        {points[0] ? `${t('venue.info.avgCheckNow')}: ${points[0].avgCheck} с.` : t('venue.info.priceHistoryEmpty')}
      </p>
    );
  }

  const width = 280;
  const height = 64;
  const values = points.map((p) => p.avgCheck);
  const min = Math.min(...values);
  const max = Math.max(...values);
  const range = max - min || 1;

  const coords = points.map((p, i) => {
    const x = (i / (points.length - 1)) * width;
    const y = height - ((p.avgCheck - min) / range) * height;
    return [x, y];
  });
  const path = coords.map(([x, y], i) => `${i === 0 ? 'M' : 'L'}${x.toFixed(1)},${y.toFixed(1)}`).join(' ');

  return (
    <div>
      <svg viewBox={`0 0 ${width} ${height}`} className="h-16 w-full text-saffron-600">
        <path d={path} fill="none" stroke="currentColor" strokeWidth={2} strokeLinejoin="round" strokeLinecap="round" />
      </svg>
      <div className="mt-1 flex justify-between text-xs text-[var(--color-text-muted)]">
        <span>{points[0].date}</span>
        <span>
          {min}–{max} с.
        </span>
        <span>{points[points.length - 1].date}</span>
      </div>
    </div>
  );
}

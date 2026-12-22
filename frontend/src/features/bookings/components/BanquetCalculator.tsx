import { useTranslation } from 'react-i18next';

interface BanquetCalculatorProps {
  guests: number;
  budget?: number;
  avgCheck: number | null;
}

export default function BanquetCalculator({ guests, budget, avgCheck }: BanquetCalculatorProps) {
  const { t } = useTranslation();

  if (guests <= 0) return null;

  const perPerson = budget ? Math.round(budget / guests) : avgCheck ?? null;
  const total = perPerson ? perPerson * guests : null;

  if (perPerson === null) return null;

  return (
    <div className="mb-4 rounded border border-purple-200 bg-purple-50 p-3 text-sm">
      <div className="flex justify-between">
        <span>{t('booking.banquet.estimatePerPerson')}</span>
        <span className="font-medium">{perPerson} с.</span>
      </div>
      {total !== null && (
        <div className="flex justify-between">
          <span>{t('booking.banquet.estimateTotal')}</span>
          <span className="font-medium">{total} с.</span>
        </div>
      )}
    </div>
  );
}

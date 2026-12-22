import { useState } from 'react';
import { useTranslation } from 'react-i18next';

export default function SplitBillCalculator({ defaultTotal }: { defaultTotal?: number | null }) {
  const { t } = useTranslation();
  const [total, setTotal] = useState<number | ''>(defaultTotal ?? '');
  const [people, setPeople] = useState(2);
  const [tipPercent, setTipPercent] = useState(0);

  const totalWithTip = total ? Math.round(Number(total) * (1 + tipPercent / 100)) : null;
  const perPerson = totalWithTip && people > 0 ? Math.round(totalWithTip / people) : null;

  return (
    <div className="rounded-card border border-[var(--color-border)] p-3 text-sm">
      <div className="mb-2 grid grid-cols-2 gap-2">
        <div>
          <label className="mb-1 block text-xs text-[var(--color-text-muted)]">{t('booking.splitBill.total')}</label>
          <input
            type="number"
            min={0}
            className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-2 py-1.5"
            value={total}
            onChange={(e) => setTotal(e.target.value ? Number(e.target.value) : '')}
          />
        </div>
        <div>
          <label className="mb-1 block text-xs text-[var(--color-text-muted)]">{t('booking.splitBill.people')}</label>
          <input
            type="number"
            min={1}
            className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-2 py-1.5"
            value={people}
            onChange={(e) => setPeople(Math.max(1, Number(e.target.value)))}
          />
        </div>
      </div>
      <label className="mb-1 block text-xs text-[var(--color-text-muted)]">{t('booking.splitBill.tip')}</label>
      <div className="mb-2 flex gap-2">
        {[0, 5, 10, 15].map((p) => (
          <button
            key={p}
            type="button"
            onClick={() => setTipPercent(p)}
            className={`rounded-pill border px-2.5 py-1 text-xs font-medium ${
              tipPercent === p ? 'border-saffron-500 bg-saffron-500 text-lapis-900' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            {p}%
          </button>
        ))}
      </div>
      {perPerson !== null && (
        <div className="flex items-center justify-between rounded-[var(--radius-input)] bg-lapis-100 px-3 py-2 font-medium text-lapis-700 dark:bg-lapis-700/25 dark:text-lapis-100">
          <span>{t('booking.splitBill.perPerson')}</span>
          <span>{perPerson} с.</span>
        </div>
      )}
    </div>
  );
}

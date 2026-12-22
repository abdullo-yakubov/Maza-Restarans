import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetMyLoyaltyAccountQuery, useScanReceiptMutation } from '../features/loyalty/loyaltyApi';

export default function LoyaltyPage() {
  const { t } = useTranslation();
  const { data: account, isLoading } = useGetMyLoyaltyAccountQuery();
  const [scanReceipt, { isLoading: isScanning }] = useScanReceiptMutation();
  const [qrOrReceipt, setQrOrReceipt] = useState('');
  const [venueId, setVenueId] = useState('');

  const submit = async () => {
    if (!venueId) return;
    await scanReceipt({ qrOrReceipt, venueId }).unwrap();
    setQrOrReceipt('');
  };

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <h1 className="mb-4 text-xl font-semibold">{t('loyalty.title')}</h1>

      {isLoading ? (
        <p className="text-sm text-[var(--color-text-muted)]">{t('common.loading')}</p>
      ) : (
        <div className="mb-4 rounded border border-[var(--color-border)] p-3 text-center">
          <p className="text-2xl font-semibold">{account?.pointsBalance ?? 0}</p>
          <p className="text-sm text-[var(--color-text-muted)]">{t('loyalty.balance')}</p>
        </div>
      )}

      <div className="mb-4 space-y-2 rounded border border-[var(--color-border)] p-3">
        <h2 className="text-sm font-medium">{t('loyalty.scanTitle')}</h2>
        <input
          className="w-full rounded border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          placeholder={t('loyalty.venueIdPlaceholder')}
          value={venueId}
          onChange={(e) => setVenueId(e.target.value)}
        />
        <input
          className="w-full rounded border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          placeholder={t('loyalty.receiptPlaceholder')}
          value={qrOrReceipt}
          onChange={(e) => setQrOrReceipt(e.target.value)}
        />
        <button
          className="w-full rounded bg-purple-600 py-2 text-sm text-white disabled:opacity-50"
          disabled={isScanning || !venueId}
          onClick={submit}
        >
          {t('loyalty.scanButton')}
        </button>
      </div>

      <h2 className="mb-2 text-sm font-medium">{t('loyalty.historyTitle')}</h2>
      {(!account || account.recentTransactions.length === 0) && (
        <p className="text-sm text-[var(--color-text-muted)]">{t('loyalty.historyEmpty')}</p>
      )}
      <ul className="space-y-1">
        {account?.recentTransactions.map((tx) => (
          <li key={tx.id} className="flex items-center justify-between rounded border border-[var(--color-border)] p-2 text-sm">
            <span>{t(`loyalty.type.${tx.type}`)}</span>
            <span className={tx.amount >= 0 ? 'text-green-600' : 'text-red-600'}>{tx.amount >= 0 ? '+' : ''}{tx.amount}</span>
          </li>
        ))}
      </ul>
    </div>
  );
}

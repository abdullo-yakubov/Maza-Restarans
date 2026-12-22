import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useCreateGiftCertificateMutation, useGetMyGiftCertificatesQuery } from '../features/gifts/giftsApi';

export default function GiftCertificatesPage() {
  const { t } = useTranslation();
  const { data: certificates, isLoading } = useGetMyGiftCertificatesQuery();
  const [createCertificate, { isLoading: isCreating }] = useCreateGiftCertificateMutation();
  const [recipientPhone, setRecipientPhone] = useState('');
  const [amount, setAmount] = useState(100);

  const submit = async () => {
    await createCertificate({ recipientPhone, amount }).unwrap();
    setRecipientPhone('');
    setAmount(100);
  };

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <h1 className="mb-4 text-xl font-semibold">{t('gifts.title')}</h1>

      <div className="mb-4 space-y-2 rounded border border-[var(--color-border)] p-3">
        <input
          className="w-full rounded border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          placeholder={t('gifts.recipientPhone')}
          value={recipientPhone}
          onChange={(e) => setRecipientPhone(e.target.value)}
        />
        <input
          type="number"
          className="w-full rounded border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          placeholder={t('gifts.amount')}
          value={amount}
          onChange={(e) => setAmount(Number(e.target.value))}
        />
        <button
          className="w-full rounded bg-purple-600 py-2 text-sm text-white disabled:opacity-50"
          disabled={isCreating || !recipientPhone || amount <= 0}
          onClick={submit}
        >
          {t('gifts.buy')}
        </button>
      </div>

      <h2 className="mb-2 text-sm font-medium">{t('gifts.myCertificates')}</h2>
      {isLoading && <p className="text-sm text-[var(--color-text-muted)]">{t('common.loading')}</p>}
      {!isLoading && (!certificates || certificates.length === 0) && (
        <p className="text-sm text-[var(--color-text-muted)]">{t('gifts.empty')}</p>
      )}
      <ul className="space-y-2">
        {certificates?.map((c) => (
          <li key={c.id} className="rounded border border-[var(--color-border)] p-2 text-sm">
            <div className="flex items-center justify-between">
              <span className="font-mono">{c.code}</span>
              <span className="text-xs text-[var(--color-text-muted)]">{c.status}</span>
            </div>
            <div className="text-[var(--color-text-muted)]">{c.recipientPhone} · {c.amount} TJS</div>
          </li>
        ))}
      </ul>
    </div>
  );
}

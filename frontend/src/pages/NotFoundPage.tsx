import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';

export default function NotFoundPage() {
  const { t } = useTranslation();

  return (
    <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-[var(--color-bg)] p-6 text-center text-[var(--color-text)]">
      <h1 className="text-3xl font-bold">404</h1>
      <p className="text-[var(--color-text-muted)]">{t('errors.notFound')}</p>
      <Link to="/" className="rounded bg-purple-600 px-4 py-2 text-white">
        {t('errors.backHome')}
      </Link>
    </div>
  );
}

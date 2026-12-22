import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import { useGetCollectionsQuery } from '../features/collections/collectionsApi';

export default function CollectionsListPage() {
  const { t, i18n } = useTranslation();
  const { data: collections, isLoading } = useGetCollectionsQuery();

  const nameFor = (c: { nameRu: string; nameTj: string; nameEn: string }) => {
    if (i18n.language === 'tj') return c.nameTj;
    if (i18n.language === 'en') return c.nameEn;
    return c.nameRu;
  };

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <h1 className="mb-4 text-xl font-semibold">{t('collections.title')}</h1>
      {isLoading && <p className="text-sm text-[var(--color-text-muted)]">{t('common.loading')}</p>}
      {!isLoading && (!collections || collections.length === 0) && (
        <p className="text-sm text-[var(--color-text-muted)]">{t('collections.empty')}</p>
      )}
      <ul className="space-y-2">
        {collections?.map((c) => (
          <li key={c.id}>
            <Link to={`/collections/${c.id}`} className="block rounded border border-[var(--color-border)] p-3">
              <span className="font-medium">{nameFor(c)}</span>
              <span className="ml-2 text-xs text-[var(--color-text-muted)]">{c.type}</span>
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}

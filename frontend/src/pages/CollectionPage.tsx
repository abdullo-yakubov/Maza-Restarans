import { useTranslation } from 'react-i18next';
import { Link, useParams } from 'react-router-dom';
import { useGetCollectionByIdQuery } from '../features/collections/collectionsApi';

export default function CollectionPage() {
  const { id = '' } = useParams<{ id: string }>();
  const { t, i18n } = useTranslation();
  const { data: collection, isLoading } = useGetCollectionByIdQuery(Number(id));

  if (isLoading || !collection) {
    return <div className="p-6">{t('common.loading')}</div>;
  }

  const name = i18n.language === 'tj' ? collection.nameTj : i18n.language === 'en' ? collection.nameEn : collection.nameRu;

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <h1 className="mb-4 text-xl font-semibold">{name}</h1>
      {collection.venues.length === 0 && <p className="text-sm text-[var(--color-text-muted)]">{t('collections.noVenues')}</p>}
      <div className="grid grid-cols-2 gap-3">
        {collection.venues.map((v) => (
          <Link key={v.id} to={`/venue/${v.id}`} className="rounded border border-[var(--color-border)] p-2">
            <img
              src={v.coverUrl ?? 'https://placehold.co/120x120?text=Maza'}
              alt={v.name}
              loading="lazy"
              className="mb-1 h-24 w-full rounded object-cover"
            />
            <p className="truncate text-sm font-medium">{v.name}</p>
            <p className="text-xs text-[var(--color-text-muted)]">⭐ {v.ratingOverall.toFixed(1)} ({v.reviewsCount})</p>
          </Link>
        ))}
      </div>
    </div>
  );
}

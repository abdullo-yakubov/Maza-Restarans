import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetMyFavoritesQuery, useToggleFavoriteMutation } from '../features/favorites/favoritesApi';
import type { PagedResult, VenueListItem } from '../features/catalog/venuesApi';
import VenueCard from '../features/catalog/components/VenueCard';
import VenueCardSkeleton from '../features/catalog/components/VenueCardSkeleton';
import { idbGet, idbSet } from '../shared/lib/offlineCache';

const FAVORITES_CACHE_KEY = 'favorites:list';

export default function FavoritesPage() {
  const { t } = useTranslation();
  const { data, isLoading, isError } = useGetMyFavoritesQuery();
  const [toggleFavorite] = useToggleFavoriteMutation();
  const [offlineData, setOfflineData] = useState<PagedResult<VenueListItem> | undefined>(undefined);

  // Mirror the latest successful fetch into IndexedDB so favorites still render when offline.
  useEffect(() => {
    if (data) {
      idbSet(FAVORITES_CACHE_KEY, data);
    }
  }, [data]);

  // Only consult the offline cache once the live query has failed with nothing to show.
  useEffect(() => {
    if (isError && !data) {
      idbGet<PagedResult<VenueListItem>>(FAVORITES_CACHE_KEY).then(setOfflineData);
    }
  }, [isError, data]);

  const effectiveData = data ?? (isError ? offlineData : undefined);
  const isShowingCached = !data && !!offlineData;

  return (
    <div className="mx-auto max-w-2xl p-4">
      <h1 className="mb-4 text-xl font-semibold">{t('venue.favoriteButton')}</h1>

      {isShowingCached && (
        <p className="mb-3 rounded-lg bg-amber-50 px-3 py-2 text-xs text-amber-800 dark:bg-amber-950/30 dark:text-amber-300">
          {t('errors.offline')}
        </p>
      )}

      {isLoading && (
        <div className="space-y-3">
          {Array.from({ length: 3 }).map((_, i) => (
            <VenueCardSkeleton key={i} />
          ))}
        </div>
      )}

      {!isLoading && effectiveData && effectiveData.items.length === 0 && (
        <p className="text-sm text-gray-500">{t('favorites.empty')}</p>
      )}

      {!isLoading && effectiveData && effectiveData.items.length > 0 && (
        <div className="space-y-3">
          {effectiveData.items.map((venue) => (
            <div key={venue.id} className="relative">
              <VenueCard venue={venue} />
              <button
                onClick={() => toggleFavorite({ venueId: venue.id, favorite: false })}
                disabled={isShowingCached}
                className="absolute right-3 top-3 rounded bg-white/90 px-2 py-1 text-xs text-red-600 shadow disabled:opacity-50"
              >
                ✕ {t('favorites.remove')}
              </button>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

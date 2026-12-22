import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useDispatch } from 'react-redux';
import { useFiltersUrlSync } from '../features/catalog/useFiltersUrlSync';
import { useGetVenuesQuery } from '../features/catalog/venuesApi';
import { pageChanged, filtersReset } from '../features/catalog/filtersSlice';
import FilterPanel from '../features/catalog/components/FilterPanel';
import SortDropdown from '../features/catalog/components/SortDropdown';
import SearchBar from '../features/catalog/components/SearchBar';
import ActiveFilterChips from '../features/catalog/components/ActiveFilterChips';
import VenueGrid from '../features/catalog/components/VenueGrid';

export default function SearchPage() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const filters = useFiltersUrlSync();
  const { data, isLoading, isFetching, error } = useGetVenuesQuery(filters);
  const [filtersOpen, setFiltersOpen] = useState(false);

  const hasMore = data ? filters.page * data.pageSize < data.totalCount : false;

  return (
    <div className="mx-auto max-w-6xl p-4 pb-20">
      <div className="grid grid-cols-1 gap-6 md:grid-cols-[280px_1fr]">
        <FilterPanel open={filtersOpen} onClose={() => setFiltersOpen(false)} resultsCount={data?.totalCount} />

        <div className="space-y-3">
          <div className="sticky top-0 z-20 -mx-4 space-y-3 bg-[var(--color-bg)] px-4 pb-3 pt-1 md:static md:mx-0 md:px-0">
            <SearchBar />
            <ActiveFilterChips onOpenFilters={() => setFiltersOpen(true)} />
          </div>

          <div className="flex items-center justify-end">
            <SortDropdown />
          </div>

          {error && <p className="text-sm text-pomegranate-500">{t('search.loadFailed')}</p>}

          {!error && (
            <VenueGrid
              items={data?.items}
              totalCount={data?.totalCount}
              isLoading={isLoading}
              isFetching={isFetching}
              hasMore={hasMore}
              onLoadMore={() => dispatch(pageChanged(filters.page + 1))}
              onResetFilters={() => dispatch(filtersReset())}
            />
          )}
        </div>
      </div>

      {/* Mobile floating filters button */}
      <button
        type="button"
        onClick={() => setFiltersOpen(true)}
        className="fixed bottom-20 left-1/2 z-30 -translate-x-1/2 rounded-pill bg-lapis-700 px-5 py-2.5 text-sm font-semibold text-cream-50 shadow-warm-lg md:hidden"
      >
        ⚙ {t('search.filtersButton')}
      </button>
    </div>
  );
}

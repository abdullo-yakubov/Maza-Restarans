import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { useCreateVotingRoomMutation } from '../features/voting/votingApi';
import { useGetVenuesQuery } from '../features/catalog/venuesApi';
import { initialFiltersState } from '../features/catalog/filtersSlice';

export default function CreateVotingRoomPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [query, setQuery] = useState('');
  const [selected, setSelected] = useState<Record<string, { id: string; name: string; coverUrl: string | null }>>({});
  const [createRoom, { isLoading }] = useCreateVotingRoomMutation();

  const { data, isFetching } = useGetVenuesQuery({ ...initialFiltersState, q: query, page: 1 });

  const toggleVenue = (id: string, name: string, coverUrl: string | null) => {
    setSelected((prev) => {
      const next = { ...prev };
      if (next[id]) delete next[id];
      else next[id] = { id, name, coverUrl };
      return next;
    });
  };

  const selectedList = Object.values(selected);

  const submit = async () => {
    const venueIds = selectedList.map((v) => v.id);
    if (venueIds.length === 0) return;
    const result = await createRoom({ venueIds }).unwrap();
    navigate(`/voting/${result.shareCode}`);
  };

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <h1 className="mb-1 text-xl font-semibold">{t('voting.createTitle')}</h1>
      <p className="mb-4 text-sm text-[var(--color-text-muted)]">{t('voting.createHint')}</p>

      {selectedList.length > 0 && (
        <div className="mb-3 flex flex-wrap gap-2">
          {selectedList.map((v) => (
            <motion.button
              key={v.id}
              initial={{ opacity: 0, scale: 0.9 }}
              animate={{ opacity: 1, scale: 1 }}
              onClick={() => toggleVenue(v.id, v.name, v.coverUrl)}
              className="flex items-center gap-1.5 rounded-full bg-lapis-700 px-3 py-1 text-xs font-semibold text-white dark:bg-saffron-500 dark:text-lapis-900 cursor-pointer"
            >
              {v.name} ✕
            </motion.button>
          ))}
        </div>
      )}

      <input
        type="text"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        placeholder={t('voting.searchPlaceholder')}
        className="mb-3 w-full rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2.5 text-sm focus:outline-none"
      />

      <div className="mb-4 max-h-96 space-y-2 overflow-y-auto">
        {isFetching && <p className="text-sm text-[var(--color-text-muted)]">{t('common.loading')}</p>}
        {data?.items.map((venue) => {
          const isSelected = !!selected[venue.id];
          return (
            <button
              key={venue.id}
              onClick={() => toggleVenue(venue.id, venue.name, venue.coverUrl)}
              className={`flex w-full items-center gap-3 rounded-xl border p-2 text-left transition-colors cursor-pointer ${
                isSelected
                  ? 'border-lapis-700 bg-lapis-50 dark:border-saffron-500 dark:bg-saffron-500/10'
                  : 'border-[var(--color-border)] bg-[var(--color-surface)] hover:border-lapis-300'
              }`}
            >
              {venue.coverUrl ? (
                <img src={venue.coverUrl} alt={venue.name} className="h-12 w-12 flex-shrink-0 rounded-lg object-cover" />
              ) : (
                <div className="flex h-12 w-12 flex-shrink-0 items-center justify-center rounded-lg bg-lapis-50 text-lapis-300 dark:bg-lapis-900/30">
                  🍽
                </div>
              )}
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-semibold">{venue.name}</p>
                <p className="text-xs text-[var(--color-text-muted)]">
                  ⭐ {venue.ratingOverall.toFixed(1)} {venue.priceLevel ? `• ${'$'.repeat(venue.priceLevel)}` : ''}
                </p>
              </div>
              {isSelected && <span className="text-lapis-700 dark:text-saffron-300">✓</span>}
            </button>
          );
        })}
        {data && data.items.length === 0 && !isFetching && (
          <p className="text-sm text-[var(--color-text-muted)]">{t('search.empty.title')}</p>
        )}
      </div>

      <button
        className="w-full rounded-full bg-lapis-700 py-2.5 text-sm font-semibold text-white shadow-warm-sm disabled:opacity-50 dark:bg-saffron-500 dark:text-lapis-900 cursor-pointer"
        disabled={isLoading || selectedList.length === 0}
        onClick={submit}
      >
        {isLoading ? t('voting.creating') : `${t('voting.createButton')} ${selectedList.length > 0 ? `(${selectedList.length})` : ''}`}
      </button>
    </div>
  );
}

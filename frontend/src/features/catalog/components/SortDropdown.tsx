import { useState } from 'react';
import { AnimatePresence, motion, useReducedMotion } from 'framer-motion';
import { useTranslation } from 'react-i18next';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../../app/store';
import { filterChanged, type VenueSort } from '../filtersSlice';

const SORTS: VenueSort[] = ['popularity', 'price_asc', 'price_desc', 'new', 'distance', 'rating'];

export default function SortDropdown() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const sort = useSelector((s: RootState) => s.filters.sort);
  const hasGeo = useSelector((s: RootState) => s.filters.geo.lat != null);
  const reduceMotion = useReducedMotion();
  const [open, setOpen] = useState(false);

  const select = (s: VenueSort) => {
    dispatch(filterChanged({ sort: s }));
    setOpen(false);
  };

  const optionsList = (
    <div className="space-y-0.5">
      {SORTS.map((s) => {
        const disabled = s === 'distance' && !hasGeo;
        return (
          <button
            key={s}
            type="button"
            disabled={disabled}
            onClick={() => select(s)}
            className={`flex w-full items-center gap-2 rounded-card px-3 py-2.5 text-left text-sm transition-colors disabled:opacity-40 ${
              sort === s ? 'bg-saffron-100 font-semibold text-saffron-700 dark:bg-saffron-500/15 dark:text-saffron-300' : 'text-[var(--color-text)]'
            }`}
          >
            <span className={`h-2 w-2 rounded-full ${sort === s ? 'bg-saffron-500' : 'border border-[var(--color-border)]'}`} />
            {t(`search.sort.${s}`)}
          </button>
        );
      })}
    </div>
  );

  return (
    <div className="relative">
      <button
        type="button"
        onClick={() => setOpen(true)}
        className="flex items-center gap-1.5 rounded-pill border border-[var(--color-border)] bg-[var(--color-surface)] px-3.5 py-2 text-sm font-medium"
      >
        {t('search.sortLabel')}: {t(`search.sort.${sort}`)} ▾
      </button>

      <AnimatePresence>
        {open && (
          <>
            {/* Desktop popover */}
            <motion.div
              initial={{ opacity: 0, y: -4 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -4 }}
              transition={{ duration: 0.15 }}
              className="absolute right-0 top-full z-30 mt-2 hidden w-64 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-1.5 shadow-warm-lg md:block"
            >
              {optionsList}
            </motion.div>

            {/* Mobile bottom sheet */}
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              onClick={() => setOpen(false)}
              className="fixed inset-0 z-40 bg-lapis-900/50 md:hidden"
            />
            <motion.div
              initial={reduceMotion ? { y: 0 } : { y: '100%' }}
              animate={{ y: 0 }}
              exit={reduceMotion ? { y: 0 } : { y: '100%' }}
              transition={{ type: 'spring', damping: 30, stiffness: 300 }}
              className="fixed inset-x-0 bottom-0 z-50 rounded-t-card bg-[var(--color-surface)] p-4 shadow-warm-lg md:hidden"
              style={{ paddingBottom: 'env(safe-area-inset-bottom)' }}
            >
              <div className="mx-auto mb-3 h-1.5 w-10 rounded-full bg-[var(--color-border)]" />
              <h2 className="font-display mb-2 text-lg font-semibold">{t('search.sortLabel')}</h2>
              {optionsList}
            </motion.div>
          </>
        )}
      </AnimatePresence>
    </div>
  );
}

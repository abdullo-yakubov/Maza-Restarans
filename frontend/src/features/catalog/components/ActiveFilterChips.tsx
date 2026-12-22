import { AnimatePresence, motion } from 'framer-motion';
import { useTranslation } from 'react-i18next';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../../app/store';
import { filterChanged, filtersReset, toggleArrayValue, countActiveFilters } from '../filtersSlice';
import { FEATURE_ICONS } from '../catalogReference';
import { useGetDistrictsQuery } from '../geoApi';

interface Chip {
  key: string;
  label: string;
  onRemove: () => void;
}

export default function ActiveFilterChips({ onOpenFilters }: { onOpenFilters: () => void }) {
  const { t, i18n } = useTranslation();
  const dispatch = useDispatch();
  const filters = useSelector((s: RootState) => s.filters);
  const { data: districts } = useGetDistrictsQuery();

  const districtName = (id: number) => {
    const d = districts?.find((x) => x.id === id);
    if (!d) return '';
    if (i18n.language === 'tj') return d.nameTj;
    if (i18n.language === 'en') return d.nameEn;
    return d.nameRu;
  };

  const chips: Chip[] = [];
  if (filters.category) {
    chips.push({
      key: 'category',
      label: t(`categories.${filters.category}`),
      onRemove: () => dispatch(filterChanged({ category: null })),
    });
  }
  filters.cuisines.forEach((c) => {
    chips.push({
      key: `cuisine-${c}`,
      label: t(`cuisines.${c}`),
      onRemove: () => dispatch(toggleArrayValue({ key: 'cuisines', value: c })),
    });
  });
  if (filters.priceLevel != null) {
    chips.push({
      key: 'priceLevel',
      label: '₸'.repeat(filters.priceLevel),
      onRemove: () => dispatch(filterChanged({ priceLevel: null })),
    });
  }
  if (filters.ratingMin != null) {
    chips.push({
      key: 'ratingMin',
      label: `${filters.ratingMin}★+`,
      onRemove: () => dispatch(filterChanged({ ratingMin: null })),
    });
  }
  if (filters.halal) {
    chips.push({ key: 'halal', label: t('search.halal'), onRemove: () => dispatch(filterChanged({ halal: null })) });
  }
  if (filters.openNow) {
    chips.push({ key: 'openNow', label: t('search.openNow'), onRemove: () => dispatch(filterChanged({ openNow: null })) });
  }
  if (filters.hasAlcohol) {
    chips.push({ key: 'hasAlcohol', label: t('search.hasAlcohol'), onRemove: () => dispatch(filterChanged({ hasAlcohol: null })) });
  }
  if (filters.purpose) {
    chips.push({
      key: 'purpose',
      label: t(`venue.reviewForm.purposes.${filters.purpose}`),
      onRemove: () => dispatch(filterChanged({ purpose: null })),
    });
  }
  if (filters.dish) {
    chips.push({ key: 'dish', label: t(`dishes.${filters.dish}`), onRemove: () => dispatch(filterChanged({ dish: null })) });
  }
  if (filters.districtId != null) {
    chips.push({
      key: 'district',
      label: districtName(filters.districtId),
      onRemove: () => dispatch(filterChanged({ districtId: null })),
    });
  }
  filters.features.forEach((f) => {
    chips.push({
      key: `feature-${f}`,
      label: `${FEATURE_ICONS[f] ?? ''} ${t(`features.${f}`)}`,
      onRemove: () => dispatch(toggleArrayValue({ key: 'features', value: f })),
    });
  });

  const count = countActiveFilters(filters);

  return (
    <div className="flex items-center gap-2 overflow-x-auto pb-1">
      <button
        type="button"
        onClick={onOpenFilters}
        className="flex flex-shrink-0 items-center gap-1.5 rounded-pill bg-lapis-700 px-3.5 py-1.5 text-xs font-semibold text-cream-50"
      >
        ⊕ {t('search.filtersButton')}
        {count > 0 && (
          <motion.span
            key={count}
            initial={{ scale: 0.6 }}
            animate={{ scale: 1 }}
            transition={{ type: 'spring', stiffness: 400, damping: 12 }}
            className="rounded-full bg-saffron-500 px-1.5 text-[10px] font-bold text-lapis-900"
          >
            {count}
          </motion.span>
        )}
      </button>

      <AnimatePresence initial={false}>
        {chips.map((chip) => (
          <motion.button
            key={chip.key}
            type="button"
            layout
            initial={{ opacity: 0, scale: 0.8 }}
            animate={{ opacity: 1, scale: 1 }}
            exit={{ opacity: 0, scale: 0.8 }}
            transition={{ duration: 0.18 }}
            onClick={chip.onRemove}
            className="flex flex-shrink-0 items-center gap-1 rounded-pill bg-saffron-100 px-3 py-1.5 text-xs font-medium text-saffron-700 dark:bg-saffron-500/15 dark:text-saffron-300"
          >
            {chip.label} <span aria-hidden="true">✕</span>
          </motion.button>
        ))}
      </AnimatePresence>

      {count > 0 && (
        <button
          type="button"
          onClick={() => dispatch(filtersReset())}
          className="flex-shrink-0 text-xs font-medium text-pomegranate-500 underline"
        >
          {t('search.resetAll')}
        </button>
      )}
    </div>
  );
}

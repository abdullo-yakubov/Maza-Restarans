import { AnimatePresence, motion, useReducedMotion } from 'framer-motion';
import { useTranslation } from 'react-i18next';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../../app/store';
import { filterChanged, filtersReplaced, filtersReset, geoSet, toggleArrayValue, type FiltersState } from '../filtersSlice';
import { CATEGORIES, CATEGORY_ICONS, CUISINES, FEATURES, FEATURE_ICONS, PURPOSES, PURPOSE_ICONS, DISHES } from '../catalogReference';
import { useGetDistrictsQuery } from '../geoApi';
import { useGetMyFilterPresetsQuery, useCreateFilterPresetMutation, useDeleteFilterPresetMutation } from '../filterPresetsApi';
import { Button } from '../../../shared/ui/button';

const RATING_OPTIONS = [3, 4, 4.5];

function SectionLabel({ children }: { children: React.ReactNode }) {
  return <p className="mb-2 text-xs font-semibold uppercase tracking-wide text-[var(--color-text-muted)]">{children}</p>;
}

function FilterPresets() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const filters = useSelector((s: RootState) => s.filters);
  const isAuthenticated = useSelector((s: RootState) => s.auth.isAuthenticated);
  const { data: presets } = useGetMyFilterPresetsQuery(undefined, { skip: !isAuthenticated });
  const [createPreset] = useCreateFilterPresetMutation();
  const [deletePreset] = useDeleteFilterPresetMutation();

  if (!isAuthenticated) return null;

  const handleSave = () => {
    const name = window.prompt(t('search.presets.namePrompt') || '');
    if (!name) return;
    createPreset({ name, filtersJson: JSON.stringify(filters) });
  };

  const handleLoad = (filtersJson: string) => {
    try {
      const parsed = JSON.parse(filtersJson) as FiltersState;
      dispatch(filtersReplaced({ ...parsed, page: 1 }));
    } catch {
      // malformed preset, ignore
    }
  };

  return (
    <div>
      <SectionLabel>{t('search.presets.label')}</SectionLabel>
      <div className="flex flex-wrap gap-1.5">
        {presets?.map((p) => (
          <span key={p.id} className="flex items-center gap-1 rounded-pill border border-[var(--color-border)] px-2.5 py-1 text-xs">
            <button type="button" onClick={() => handleLoad(p.filtersJson)} className="font-medium">
              {p.name}
            </button>
            <button type="button" onClick={() => deletePreset(p.id)} aria-label={t('search.presets.delete')} className="text-[var(--color-text-muted)]">
              ✕
            </button>
          </span>
        ))}
        <button
          type="button"
          onClick={handleSave}
          className="rounded-pill border border-dashed border-[var(--color-border)] px-2.5 py-1 text-xs text-[var(--color-text-muted)]"
        >
          + {t('search.presets.save')}
        </button>
      </div>
    </div>
  );
}

function FilterContent() {
  const { t, i18n } = useTranslation();
  const dispatch = useDispatch();
  const filters = useSelector((s: RootState) => s.filters);
  const { data: districts } = useGetDistrictsQuery();

  const districtName = (d: { nameRu: string; nameTj: string; nameEn: string }) => {
    if (i18n.language === 'tj') return d.nameTj;
    if (i18n.language === 'en') return d.nameEn;
    return d.nameRu;
  };

  const handleNearMe = () => {
    if (!navigator.geolocation) return;
    navigator.geolocation.getCurrentPosition((pos) => {
      dispatch(geoSet({ lat: pos.coords.latitude, lng: pos.coords.longitude, radius: 5000 }));
    });
  };

  return (
    <div className="space-y-5">
      <FilterPresets />
      <div>
        <SectionLabel>{t('search.categoryLabel')}</SectionLabel>
        <div className="grid grid-cols-3 gap-2">
          {CATEGORIES.map((c) => (
            <button
              key={c}
              type="button"
              onClick={() => dispatch(filterChanged({ category: filters.category === c ? null : c }))}
              className={`flex flex-col items-center gap-1 rounded-card border px-2 py-2.5 text-xs font-medium transition-colors ${
                filters.category === c
                  ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                  : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              <span className="text-lg">{CATEGORY_ICONS[c]}</span>
              {t(`categories.${c}`)}
            </button>
          ))}
        </div>
      </div>

      <div>
        <SectionLabel>{t('search.cuisineLabel')}</SectionLabel>
        <div className="flex flex-wrap gap-2">
          {CUISINES.map((c) => (
            <button
              key={c}
              type="button"
              onClick={() => dispatch(toggleArrayValue({ key: 'cuisines', value: c }))}
              className={`rounded-pill border px-3 py-1.5 text-xs font-medium transition-colors ${
                filters.cuisines.includes(c)
                  ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                  : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              {t(`cuisines.${c}`)}
            </button>
          ))}
        </div>
      </div>

      <div>
        <SectionLabel>{t('search.budgetLabel')}</SectionLabel>
        <div className="flex gap-2">
          {[1, 2, 3, 4].map((level) => (
            <button
              key={level}
              type="button"
              onClick={() => dispatch(filterChanged({ priceLevel: filters.priceLevel === level ? null : level }))}
              className={`flex-1 rounded-card border py-2 text-sm font-semibold transition-colors ${
                filters.priceLevel === level
                  ? 'border-saffron-500 bg-saffron-500 text-lapis-900'
                  : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              {'₸'.repeat(level)}
            </button>
          ))}
        </div>
      </div>

      <div>
        <SectionLabel>{t('search.ratingLabel')}</SectionLabel>
        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={() => dispatch(filterChanged({ ratingMin: null }))}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
              filters.ratingMin == null ? 'border-saffron-500 bg-saffron-500 text-lapis-900' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            {t('search.ratingAny')}
          </button>
          {RATING_OPTIONS.map((r) => (
            <button
              key={r}
              type="button"
              onClick={() => dispatch(filterChanged({ ratingMin: r }))}
              className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
                filters.ratingMin === r ? 'border-saffron-500 bg-saffron-500 text-lapis-900' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              {r}★+
            </button>
          ))}
        </div>
      </div>

      {districts && districts.length > 0 && (
        <div>
          <SectionLabel>{t('search.districtLabel')}</SectionLabel>
          <select
            className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
            value={filters.districtId ?? ''}
            onChange={(e) => dispatch(filterChanged({ districtId: e.target.value ? Number(e.target.value) : null }))}
          >
            <option value="">{t('search.anyOption')}</option>
            {districts.map((d) => (
              <option key={d.id} value={d.id}>
                {districtName(d)}
              </option>
            ))}
          </select>
        </div>
      )}

      <div>
        <SectionLabel>{t('search.purposeLabel')}</SectionLabel>
        <div className="flex flex-wrap gap-2">
          {PURPOSES.map((p) => (
            <button
              key={p}
              type="button"
              onClick={() => dispatch(filterChanged({ purpose: filters.purpose === p ? null : p }))}
              className={`rounded-pill border px-3 py-1.5 text-xs font-medium transition-colors ${
                filters.purpose === p
                  ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                  : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              {PURPOSE_ICONS[p] ?? ''} {t(`venue.reviewForm.purposes.${p}`)}
            </button>
          ))}
        </div>
      </div>

      <div>
        <SectionLabel>{t('search.dishLabel')}</SectionLabel>
        <select
          className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
          value={filters.dish ?? ''}
          onChange={(e) => dispatch(filterChanged({ dish: e.target.value || null }))}
        >
          <option value="">{t('search.anyOption')}</option>
          {DISHES.map((d) => (
            <option key={d} value={d}>
              {t(`dishes.${d}`)}
            </option>
          ))}
        </select>
      </div>

      <div>
        <SectionLabel>{t('search.featuresLabel')}</SectionLabel>
        <div className="grid grid-cols-3 gap-2">
          <button
            type="button"
            onClick={() => dispatch(filterChanged({ halal: filters.halal ? null : true }))}
            className={`flex flex-col items-center gap-1 rounded-card border px-2 py-2.5 text-[11px] font-medium transition-colors ${
              filters.halal ? 'border-halal bg-halal/15 text-halal' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            <span className="text-base">🅗</span>
            {t('search.halal')}
          </button>
          {FEATURES.map((f) => (
            <button
              key={f}
              type="button"
              onClick={() => dispatch(toggleArrayValue({ key: 'features', value: f }))}
              className={`flex flex-col items-center gap-1 rounded-card border px-2 py-2.5 text-[11px] font-medium transition-colors ${
                filters.features.includes(f)
                  ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                  : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
              }`}
            >
              <span className="text-base">{FEATURE_ICONS[f]}</span>
              {t(`features.${f}`)}
            </button>
          ))}
        </div>
      </div>

      <div>
        <SectionLabel>{t('search.workingHoursLabel')}</SectionLabel>
        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={() => dispatch(filterChanged({ openNow: filters.openNow ? null : true }))}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
              filters.openNow ? 'border-halal bg-halal/15 text-halal' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            🟢 {t('search.openNow')}
          </button>
          <button
            type="button"
            onClick={() => dispatch(filterChanged({ hasAlcohol: filters.hasAlcohol ? null : true }))}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
              filters.hasAlcohol ? 'border-lapis-700 bg-lapis-700 text-cream-50' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            🍷 {t('search.hasAlcohol')}
          </button>
          <button
            type="button"
            onClick={() => dispatch(filterChanged({ isRamadanMenu: filters.isRamadanMenu ? null : true }))}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
              filters.isRamadanMenu ? 'border-saffron-500 bg-saffron-500 text-lapis-900' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            🌙 {t('hours.ramadan')}
          </button>
        </div>
      </div>

      <button
        type="button"
        onClick={handleNearMe}
        className="w-full rounded-pill border border-[var(--color-border)] py-2.5 text-sm font-medium"
      >
        📍 {t('search.nearMe')}
      </button>
    </div>
  );
}

export default function FilterPanel({
  open = true,
  onClose,
  resultsCount,
}: {
  open?: boolean;
  onClose?: () => void;
  resultsCount?: number;
}) {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const reduceMotion = useReducedMotion();

  return (
    <>
      {/* Desktop sticky sidebar */}
      <div className="hidden md:block">
        <div className="sticky top-4 max-h-[calc(100vh-2rem)] overflow-y-auto rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-warm-sm">
          <FilterContent />
          <button
            type="button"
            onClick={() => dispatch(filtersReset())}
            className="mt-5 w-full rounded-pill border border-pomegranate-500/40 py-2 text-sm font-medium text-pomegranate-500"
          >
            {t('search.resetAll')}
          </button>
        </div>
      </div>

      {/* Mobile bottom sheet */}
      <AnimatePresence>
        {open && onClose && (
          <>
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              onClick={onClose}
              className="fixed inset-0 z-40 bg-lapis-900/50 md:hidden"
            />
            <motion.div
              initial={reduceMotion ? { y: 0 } : { y: '100%' }}
              animate={{ y: 0 }}
              exit={reduceMotion ? { y: 0 } : { y: '100%' }}
              transition={{ type: 'spring', damping: 30, stiffness: 300 }}
              className="fixed inset-x-0 bottom-0 z-50 max-h-[90vh] overflow-y-auto rounded-t-card bg-[var(--color-surface)] p-4 pb-28 shadow-warm-lg md:hidden"
            >
              <div className="mx-auto mb-3 h-1.5 w-10 rounded-full bg-[var(--color-border)]" />
              <h2 className="font-display mb-4 text-lg font-semibold">{t('search.filtersButton')}</h2>
              <FilterContent />

              <div className="fixed inset-x-0 bottom-0 flex gap-2 border-t border-[var(--color-border)] bg-[var(--color-surface)] p-3" style={{ paddingBottom: 'env(safe-area-inset-bottom)' }}>
                <Button variant="outline" onClick={() => dispatch(filtersReset())}>
                  {t('search.resetAll')}
                </Button>
                <Button variant="accent" className="flex-1" onClick={onClose}>
                  {resultsCount != null ? t('search.showResults', { count: resultsCount }) : t('search.filtersButton')}
                </Button>
              </div>
            </motion.div>
          </>
        )}
      </AnimatePresence>
    </>
  );
}

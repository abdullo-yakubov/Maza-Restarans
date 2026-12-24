import { useEffect, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useDispatch } from 'react-redux';
import { Link, useNavigate } from 'react-router-dom';
import { motion } from 'framer-motion';
import { useGetVenuesQuery } from '../features/catalog/venuesApi';
import { initialFiltersState, filterChanged, geoSet, type FiltersState } from '../features/catalog/filtersSlice';
import { CATEGORIES, CATEGORY_ICONS } from '../features/catalog/catalogReference';
import SearchBar from '../features/catalog/components/SearchBar';
import { useGetCollectionsQuery } from '../features/collections/collectionsApi';
import { useAiSurpriseMutation } from '../features/assistant/aiChatApi';
import VenueCard from '../features/catalog/components/VenueCard';
import VenueCardSkeleton from '../features/catalog/components/VenueCardSkeleton';
import { Button } from '../shared/ui/button';
import { IkatDivider } from '../shared/ui/IkatDivider';

const RAMADAN_DISMISS_KEY = 'maza-ramadan-dismissed';
// Approximate Ramadan window for the current cycle; the banner only shows inside it.
const RAMADAN_START = new Date('2026-02-18');
const RAMADAN_END = new Date('2026-03-19');

function isRamadanNow() {
  const now = new Date();
  return now >= RAMADAN_START && now <= RAMADAN_END;
}

function VenueRow({ title, isLoading, venues }: { title: string; isLoading: boolean; venues: { id: string }[] | undefined }) {
  const { t } = useTranslation();
  return (
    <section className="space-y-3">
      <div className="flex items-center justify-between">
        <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">{title}</h2>
        <Link to="/search" className="text-sm font-medium text-saffron-700 hover:underline dark:text-saffron-300">
          {t('home.seeAll')}
        </Link>
      </div>
      <div className="flex gap-4 overflow-x-auto pb-2">
        {isLoading &&
          Array.from({ length: 4 }).map((_, i) => (
            <div key={i} className="w-64 flex-shrink-0">
              <VenueCardSkeleton />
            </div>
          ))}
        {!isLoading && (!venues || venues.length === 0) && (
          <p className="text-sm text-[var(--color-text-muted)]">{t('home.emptySection')}</p>
        )}
        {!isLoading &&
          venues?.map((v) => (
            <div key={v.id} className="w-64 flex-shrink-0">
              <VenueCard venue={v as Parameters<typeof VenueCard>[0]['venue']} />
            </div>
          ))}
      </div>
    </section>
  );
}

function CategoriesRow() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const goToCategory = (category: string) => {
    dispatch(filterChanged({ category }));
    navigate('/search');
  };

  return (
    <section className="space-y-3">
      <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">{t('home.categoriesTitle')}</h2>
      <div className="flex gap-3 overflow-x-auto pb-2">
        {CATEGORIES.map((c) => (
          <button
            key={c}
            type="button"
            onClick={() => goToCategory(c)}
            className="flex flex-shrink-0 flex-col items-center gap-1.5 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-3 text-xs font-medium text-[var(--color-text)] shadow-warm-sm transition-transform hover:-translate-y-0.5"
          >
            <span className="text-2xl">{CATEGORY_ICONS[c]}</span>
            {t(`categories.${c}`)}
          </button>
        ))}
      </div>
    </section>
  );
}

function HeroSection() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const applyChipAndGo = (patch: Partial<FiltersState>) => {
    dispatch(filterChanged(patch));
    navigate('/search');
  };

  const handleNearMe = () => {
    if (!navigator.geolocation) return;
    navigator.geolocation.getCurrentPosition((pos) => {
      dispatch(geoSet({ lat: pos.coords.latitude, lng: pos.coords.longitude, radius: 5000 }));
      navigate('/search');
    });
  };

  return (
    <section className="relative overflow-hidden rounded-card bg-gradient-to-br from-lapis-700 to-lapis-900 p-6 text-cream-50 shadow-warm-lg sm:p-8">
      <div className="pointer-events-none absolute -right-10 -top-10 h-40 w-40 rounded-full bg-saffron-500/15" />
      <div className="pointer-events-none absolute -bottom-12 -left-8 h-32 w-32 rounded-full bg-saffron-500/10" />
      <div className="relative space-y-4">
        <div>
          <h1 className="font-display text-2xl font-semibold italic sm:text-3xl">{t('home.heroTitle')}</h1>
          <p className="mt-1 text-sm text-cream-100/85">{t('home.heroSubtitle')}</p>
        </div>

        <div className="rounded-pill bg-cream-50 p-0.5">
          <SearchBar />
        </div>

        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={handleNearMe}
            className="rounded-pill bg-cream-50/15 px-3.5 py-1.5 text-xs font-medium backdrop-blur-sm hover:bg-cream-50/25"
          >
            {t('home.chipNearMe')}
          </button>
          <button
            type="button"
            onClick={() => applyChipAndGo({ openNow: true })}
            className="rounded-pill bg-cream-50/15 px-3.5 py-1.5 text-xs font-medium backdrop-blur-sm hover:bg-cream-50/25"
          >
            {t('home.chipOpenNow')}
          </button>
          <button
            type="button"
            onClick={() => applyChipAndGo({ halal: true })}
            className="rounded-pill bg-cream-50/15 px-3.5 py-1.5 text-xs font-medium backdrop-blur-sm hover:bg-cream-50/25"
          >
            {t('home.chipHalal')}
          </button>
          <button
            type="button"
            onClick={() => applyChipAndGo({ maxPrice: 50 })}
            className="rounded-pill bg-cream-50/15 px-3.5 py-1.5 text-xs font-medium backdrop-blur-sm hover:bg-cream-50/25"
          >
            {t('home.chipBudget')}
          </button>
        </div>
      </div>
    </section>
  );
}

function NearbySection() {
  const { t } = useTranslation();
  const [geo, setGeo] = useState<{ lat: number; lng: number } | null>(null);
  // A browser without geolocation counts as "denied" from the first render, so the
  // effect never has to set state synchronously.
  const [denied, setDenied] = useState(() => !navigator.geolocation);

  useEffect(() => {
    if (!navigator.geolocation) return;
    navigator.geolocation.getCurrentPosition(
      (pos) => setGeo({ lat: pos.coords.latitude, lng: pos.coords.longitude }),
      () => setDenied(true),
      { timeout: 4000 },
    );
  }, []);

  const { data, isLoading } = useGetVenuesQuery(
    {
      ...initialFiltersState,
      sort: 'distance',
      geo: { lat: geo?.lat ?? null, lng: geo?.lng ?? null, radius: 5000 },
    },
    { skip: !geo },
  );

  if (denied) {
    return (
      <section className="space-y-3">
        <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">{t('home.nearbyTitle')}</h2>
        <div className="flex flex-col items-start gap-2 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4">
          <p className="text-sm text-[var(--color-text-muted)]">{t('home.nearbyHint')}</p>
          <Button
            variant="outline"
            onClick={() => {
              setDenied(false);
              navigator.geolocation?.getCurrentPosition(
                (pos) => setGeo({ lat: pos.coords.latitude, lng: pos.coords.longitude }),
                () => setDenied(true),
              );
            }}
          >
            {t('home.nearbyCta')}
          </Button>
        </div>
      </section>
    );
  }

  return <VenueRow title={t('home.nearbyTitle')} isLoading={!geo || isLoading} venues={data?.items} />;
}

interface CuratedPick {
  key: string;
  icon: string;
  titleKey: string;
  subtitleKey: string;
  patch: Partial<FiltersState>;
}

const CURATED_PICKS: CuratedPick[] = [
  { key: 'date', icon: '💑', titleKey: 'home.curatedDateTitle', subtitleKey: 'home.curatedDateSubtitle', patch: { purpose: 'date' } },
  { key: 'plov', icon: '🍚', titleKey: 'home.curatedPlovTitle', subtitleKey: 'home.curatedPlovSubtitle', patch: { dish: 'osh_palav' } },
  { key: 'breakfast', icon: '☕', titleKey: 'home.curatedBreakfastTitle', subtitleKey: 'home.curatedBreakfastSubtitle', patch: { category: 'cafe' } },
  { key: 'value', icon: '💰', titleKey: 'home.curatedValueTitle', subtitleKey: 'home.curatedValueSubtitle', patch: { priceLevel: 2, sort: 'rating' } },
];

function CuratedPicksSection() {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();

  const goToPick = (patch: Partial<FiltersState>) => {
    dispatch(filterChanged(patch));
    navigate('/search');
  };

  return (
    <section className="space-y-3">
      <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">{t('home.curatedTitle')}</h2>
      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
        {CURATED_PICKS.map((pick) => (
          <motion.button
            key={pick.key}
            type="button"
            whileHover={{ y: -2 }}
            onClick={() => goToPick(pick.patch)}
            className="flex items-center gap-3 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 text-left shadow-warm-sm transition-shadow hover:shadow-warm-md"
          >
            <span className="text-3xl">{pick.icon}</span>
            <div className="min-w-0">
              <p className="font-display font-semibold text-lapis-900 dark:text-cream-50">{t(pick.titleKey)}</p>
              <p className="text-sm text-[var(--color-text-muted)]">{t(pick.subtitleKey)}</p>
            </div>
          </motion.button>
        ))}
      </div>
    </section>
  );
}

function RamadanBanner() {
  const { t } = useTranslation();
  const [dismissed, setDismissed] = useState(() => localStorage.getItem(RAMADAN_DISMISS_KEY) === '1');

  if (!isRamadanNow() || dismissed) return null;

  const handleDismiss = () => {
    localStorage.setItem(RAMADAN_DISMISS_KEY, '1');
    setDismissed(true);
  };

  return (
    <motion.section
      initial={{ opacity: 0, y: 8 }}
      animate={{ opacity: 1, y: 0 }}
      className="relative flex items-center justify-between gap-3 rounded-card border border-saffron-500/40 bg-saffron-100 p-4 dark:border-saffron-500/20 dark:bg-saffron-500/10"
    >
      <div>
        <h2 className="font-display text-lg font-semibold text-lapis-900 dark:text-cream-50">🌙 {t('home.ramadanTitle')}</h2>
        <p className="text-sm text-[var(--color-text-muted)]">{t('home.ramadanSubtitle')}</p>
      </div>
      <div className="flex flex-shrink-0 items-center gap-2">
        <Link to="/search" className="rounded-pill bg-saffron-500 px-4 py-2 text-sm font-semibold text-lapis-900">
          {t('home.ramadanCta')}
        </Link>
        <button
          type="button"
          onClick={handleDismiss}
          aria-label={t('home.ramadanDismiss')}
          className="text-[var(--color-text-muted)]"
        >
          ✕
        </button>
      </div>
    </motion.section>
  );
}

export default function HomePage() {
  const { t, i18n } = useTranslation();
  const navigate = useNavigate();

  const { data: popular, isLoading: popularLoading } = useGetVenuesQuery({
    ...initialFiltersState,
    sort: 'popularity',
  });
  const { data: fresh, isLoading: freshLoading } = useGetVenuesQuery({
    ...initialFiltersState,
    sort: 'new',
  });
  const { data: collections } = useGetCollectionsQuery();
  const [surprise, { isLoading: surpriseLoading }] = useAiSurpriseMutation();

  const nameFor = (c: { nameRu: string; nameTj: string; nameEn: string }) => {
    if (i18n.language === 'tj') return c.nameTj;
    if (i18n.language === 'en') return c.nameEn;
    return c.nameRu;
  };

  const handleSurprise = async () => {
    const geo = await new Promise<{ lat?: number; lng?: number }>((resolve) => {
      if (!navigator.geolocation) return resolve({});
      navigator.geolocation.getCurrentPosition(
        (pos) => resolve({ lat: pos.coords.latitude, lng: pos.coords.longitude }),
        () => resolve({}),
        { timeout: 2000 },
      );
    });
    const result = await surprise(geo).unwrap().catch(() => null);
    if (result) {
      navigate(`/venue/${result.id}`);
    } else {
      alert(t('home.surpriseEmpty'));
    }
  };

  return (
    <div className="mx-auto max-w-5xl space-y-10 p-4 pb-10">
      <HeroSection />

      <RamadanBanner />

      <section className="flex flex-col gap-3 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <p className="font-display text-base font-semibold text-lapis-900 dark:text-cream-50">{t('home.assistantCtaTitle')}</p>
          <p className="text-sm text-[var(--color-text-muted)]">{t('home.assistantCtaSubtitle')}</p>
        </div>
        <div className="flex flex-shrink-0 gap-2">
          <Button variant="accent" onClick={() => navigate('/assistant')}>
            {t('home.assistantCtaButton')}
          </Button>
          <Button variant="secondary" onClick={handleSurprise} disabled={surpriseLoading}>
            {t('home.surpriseButton')}
          </Button>
          <Button variant="outline" onClick={() => navigate('/feed')}>
            🎬 {t('home.feedButton')}
          </Button>
        </div>
      </section>

      <CategoriesRow />

      <NearbySection />

      <IkatDivider />

      <section className="space-y-3">
        <div className="flex items-center justify-between">
          <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">{t('home.popularNow')}</h2>
          <Link to="/search" className="text-sm font-medium text-saffron-700 hover:underline dark:text-saffron-300">
            {t('home.seeAll')}
          </Link>
        </div>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {popularLoading &&
            Array.from({ length: 6 }).map((_, i) => <VenueCardSkeleton key={i} />)}
          {!popularLoading && (!popular?.items || popular.items.length === 0) && (
            <p className="text-sm text-[var(--color-text-muted)]">{t('home.emptySection')}</p>
          )}
          {!popularLoading && popular?.items.map((v) => <VenueCard key={v.id} venue={v} />)}
        </div>
      </section>

      <IkatDivider />

      <VenueRow title={t('home.newInCity')} isLoading={freshLoading} venues={fresh?.items} />

      <IkatDivider />

      <CuratedPicksSection />

      {collections && collections.length > 0 && (
        <section className="space-y-3">
          <div className="flex items-center justify-between">
            <h2 className="font-display text-xl font-semibold text-lapis-900 dark:text-cream-50">
              {t('home.collectionsTitle')}
            </h2>
            <Link to="/collections" className="text-sm font-medium text-saffron-700 hover:underline dark:text-saffron-300">
              {t('home.seeAll')}
            </Link>
          </div>
          <div className="flex gap-3 overflow-x-auto pb-2">
            {collections.map((c) => (
              <Link
                key={c.id}
                to={`/collections/${c.id}`}
                className="flex-shrink-0 rounded-pill border border-saffron-500/40 bg-saffron-100 px-4 py-2 text-sm font-medium text-saffron-700 hover:bg-saffron-300/60 dark:border-saffron-500/20 dark:bg-saffron-500/10 dark:text-saffron-300"
              >
                {nameFor(c)}
              </Link>
            ))}
          </div>
        </section>
      )}
    </div>
  );
}

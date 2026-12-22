import { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useSelector } from 'react-redux';
import type { RootState } from '../app/store';
import {
  useGetVenueByIdQuery,
  useGetVenueMenuQuery,
  useGetVenueReviewsQuery,
} from '../features/catalog/venuesApi';
import VenueGallery from '../features/catalog/components/VenueGallery';
import VenueHeader from '../features/catalog/components/VenueHeader';
import VenueTabBar from '../features/catalog/components/VenueTabBar';
import RatingBreakdown from '../features/catalog/components/RatingBreakdown';
import VenueMenu from '../features/catalog/components/VenueMenu';
import VenueMiniMap from '../features/catalog/components/VenueMiniMap';
import PriceHistoryChart from '../features/catalog/components/PriceHistoryChart';
import { useGetVenuePriceHistoryQuery } from '../features/catalog/priceHistoryApi';
import SplitBillCalculator from '../features/bookings/components/SplitBillCalculator';
import BanquetCalculator from '../features/bookings/components/BanquetCalculator';
import BookingSheet from '../features/bookings/components/BookingSheet';
import VenueDetailSkeleton from '../features/catalog/components/VenueDetailSkeleton';
import StickyVenueHeader from '../features/catalog/components/StickyVenueHeader';
import PurposeRatings from '../features/catalog/components/PurposeRatings';
import VenuePhotoGrid from '../features/catalog/components/VenuePhotoGrid';
import { IkatDivider } from '../shared/ui/IkatDivider';
import { Button } from '../shared/ui/button';
import ReviewForm from '../features/reviews/components/ReviewForm';
import ReviewListItemRow from '../features/reviews/components/ReviewListItemRow';
import { useToggleFavoriteMutation, useAddVisitMutation, useGetMyFavoritesQuery } from '../features/favorites/favoritesApi';
import { useGetPromotionsByVenueQuery } from '../features/promotions/promotionsApi';
import { useLiteMode } from '../app/useLiteMode';

function reviewAverage(r: { ratings: { food: number; service: number; atmosphere: number; price: number; cleanliness: number } }) {
  const { food, service, atmosphere, price, cleanliness } = r.ratings;
  return (food + service + atmosphere + price + cleanliness) / 5;
}

const WEEKDAY_LABELS = ['Вс', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'];

export default function VenuePage() {
  const { id = '' } = useParams<{ id: string }>();
  const { t } = useTranslation();
  const navigate = useNavigate();
  const isAuthenticated = useSelector((s: RootState) => s.auth.isAuthenticated);

  const { data: venue, isLoading, isError, refetch } = useGetVenueByIdQuery(id);
  const { data: menu } = useGetVenueMenuQuery(id, { skip: !venue });
  const [reviewSort, setReviewSort] = useState<'helpful' | 'new' | 'rating' | 'photos'>('helpful');
  const apiReviewSort = reviewSort === 'helpful' || reviewSort === 'new' ? reviewSort : 'new';
  const { data: reviews, isFetching: reviewsLoading } = useGetVenueReviewsQuery({ id, sort: apiReviewSort }, { skip: !venue });
  const { data: promotions } = useGetPromotionsByVenueQuery(id, { skip: !venue });
  const { data: priceHistory } = useGetVenuePriceHistoryQuery(id, { skip: !venue });

  const lite = useLiteMode();
  const [showReviewForm, setShowReviewForm] = useState(false);
  const [showBookingSheet, setShowBookingSheet] = useState(false);
  const [descExpanded, setDescExpanded] = useState(false);
  const [addressCopied, setAddressCopied] = useState(false);

  const [toggleFavorite] = useToggleFavoriteMutation();
  const { data: myFavorites } = useGetMyFavoritesQuery(undefined, { skip: !isAuthenticated });
  const [favoriteOverride, setFavoriteOverride] = useState<boolean | null>(null);
  const [addVisit] = useAddVisitMutation();
  const [visitState, setVisitState] = useState<'idle' | 'done' | 'verified'>('idle');

  if (isLoading || (!venue && !isError)) {
    return <VenueDetailSkeleton />;
  }

  if (isError || !venue) {
    return (
      <div className="flex flex-col items-center gap-4 p-10 text-center">
        <IkatDivider />
        <p className="font-display text-lg text-lapis-900 dark:text-cream-50">{t('venue.error.title')}</p>
        <Button variant="default" onClick={() => refetch()}>
          {t('venue.error.retry')}
        </Button>
      </div>
    );
  }

  const isFavorited = favoriteOverride ?? (myFavorites?.items.some((f) => f.id === venue.id) ?? false);
  const todayLabel = WEEKDAY_LABELS[new Date().getDay()];

  const mapsUrl = venue.lat != null && venue.lng != null
    ? `https://www.google.com/maps/dir/?api=1&destination=${venue.lat},${venue.lng}`
    : undefined;

  const taxiUrl = venue.lat != null && venue.lng != null
    ? `https://3.redirect.appmetrica.yandex.com/route?end-lat=${venue.lat}&end-lon=${venue.lng}&appmetrica_tracking_id=1178268795219780156`
    : undefined;

  const handleFavorite = async () => {
    if (!isAuthenticated) {
      navigate('/auth');
      return;
    }
    const next = !isFavorited;
    setFavoriteOverride(next);
    try {
      const result = await toggleFavorite({ venueId: venue.id, favorite: next }).unwrap();
      setFavoriteOverride(result.favorited);
    } catch {
      setFavoriteOverride(!next);
    }
  };

  const handleVisit = async () => {
    if (!navigator.geolocation) {
      const result = await addVisit({ venueId: venue.id }).unwrap();
      setVisitState(result.verified ? 'verified' : 'done');
      return;
    }
    navigator.geolocation.getCurrentPosition(
      async (pos) => {
        const result = await addVisit({ venueId: venue.id, lat: pos.coords.latitude, lng: pos.coords.longitude }).unwrap();
        setVisitState(result.verified ? 'verified' : 'done');
      },
      async () => {
        const result = await addVisit({ venueId: venue.id }).unwrap();
        setVisitState(result.verified ? 'verified' : 'done');
      },
    );
  };

  const handleCopyAddress = async () => {
    if (!venue.address) return;
    await navigator.clipboard.writeText(venue.address);
    setAddressCopied(true);
    setTimeout(() => setAddressCopied(false), 1500);
  };

  const previewDishes = (menu ?? []).flatMap((c) => c.items).slice(0, 5);
  const previewReviews = reviews?.items.slice(0, 2) ?? [];

  const sortedReviewItems = (() => {
    const items = reviews?.items ?? [];
    if (reviewSort === 'rating') return [...items].sort((a, b) => reviewAverage(b) - reviewAverage(a));
    if (reviewSort === 'photos') return [...items].sort((a, b) => b.mediaUrls.length - a.mediaUrls.length);
    return items;
  })();

  const handleBook = () => {
    if (!isAuthenticated) {
      navigate('/auth');
      return;
    }
    setShowBookingSheet(true);
  };

  return (
    <div className="pb-24 md:pb-10">
      <StickyVenueHeader
        name={venue.name}
        ratingOverall={venue.ratingOverall}
        reviewsCount={venue.reviewsCount}
        onBook={handleBook}
        onCall={venue.phone ? () => window.open(`tel:${venue.phone}`, '_self') : undefined}
        phone={venue.phone}
      />
      <div className="mx-auto max-w-5xl md:p-4">
        <VenueGallery
          media={venue.media}
          venueName={venue.name}
          isFavorited={isFavorited}
          onToggleFavorite={handleFavorite}
          lite={lite}
        />

        <div className="grid gap-6 md:grid-cols-[1fr_320px]">
          <div>
            <VenueHeader venue={venue} />

            <VenueTabBar
              tabs={[
                { id: 'overview', label: t('venue.tabs.overview') },
                { id: 'menu', label: t('venue.tabs.menu') },
                { id: 'reviews', label: t('venue.tabs.reviews') },
                { id: 'photos', label: t('venue.tabs.photos') },
                { id: 'info', label: t('venue.tabs.info') },
              ]}
            />

            <section id="overview" className="space-y-6 p-4">
              {promotions && promotions.length > 0 && (
                <div className="space-y-2">
                  {promotions.map((p) => (
                    <div key={p.id} className="rounded-card border border-saffron-500/30 bg-saffron-100 p-2.5 text-sm dark:border-saffron-500/20 dark:bg-saffron-500/10">
                      <span className="font-medium text-saffron-700 dark:text-saffron-300">{p.titleRu}</span>
                      {p.discountPercent ? <span className="ml-2 text-pomegranate-500">-{p.discountPercent}%</span> : null}
                      {p.description && <p className="text-xs text-[var(--color-text-muted)]">{p.description}</p>}
                    </div>
                  ))}
                </div>
              )}

              {venue.description && (
                <div>
                  <p className={`text-sm leading-relaxed text-[var(--color-text)] ${descExpanded ? '' : 'line-clamp-3'}`}>
                    {venue.description}
                  </p>
                  <button
                    type="button"
                    onClick={() => setDescExpanded((v) => !v)}
                    className="mt-1 text-sm font-medium text-saffron-700 dark:text-saffron-300"
                  >
                    {descExpanded ? t('venue.readLess') : t('venue.readMore')}
                  </button>
                </div>
              )}

              {venue.capacity != null && (
                <div className="inline-block rounded-pill bg-lapis-100 px-3 py-1.5 text-sm font-medium text-lapis-700 dark:bg-lapis-700/25 dark:text-lapis-100">
                  {t('venue.info.capacity', { count: venue.capacity })}
                </div>
              )}

              <div>
                <h2 className="font-display mb-3 text-lg font-semibold">{t('venue.ratingBreakdownTitle')}</h2>
                <RatingBreakdown
                  ratings={venue.ratings}
                  overall={venue.ratingOverall}
                  pricesMatchMenuScore={venue.pricesMatchMenuScore}
                  portionsMatchPhotoScore={venue.portionsMatchPhotoScore}
                />
              </div>

              <PurposeRatings reviews={reviews?.items ?? []} />

              {venue.categoryCode === 'banquet_hall' && venue.capacity != null && (
                <div className="rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-warm-sm">
                  <h2 className="font-display mb-3 text-lg font-semibold">{t('venue.banquetTitle')}</h2>
                  <div className="mb-3 flex items-center justify-between text-sm">
                    <span className="text-[var(--color-text-muted)]">{t('venue.banquetCapacity', { count: venue.capacity })}</span>
                    {venue.avgCheck != null && (
                      <span className="font-semibold text-lapis-700 dark:text-saffron-300">
                        {t('venue.banquetPricePerPerson')}: ~{venue.avgCheck} с.
                      </span>
                    )}
                  </div>
                  <BanquetCalculator guests={venue.capacity} avgCheck={venue.avgCheck} />
                </div>
              )}

              {previewDishes.length > 0 && (
                <div>
                  <div className="mb-3 flex items-center justify-between">
                    <h2 className="font-display text-lg font-semibold">{t('venue.popularDishes')}</h2>
                  </div>
                  <div className="flex gap-3 overflow-x-auto pb-1">
                    {previewDishes.map((item) => (
                      <div key={item.id} className="w-32 flex-shrink-0">
                        {item.photoUrl ? (
                          <img src={item.photoUrl} alt={item.name} loading="lazy" className="mb-1.5 h-24 w-32 rounded-card object-cover" />
                        ) : (
                          <div className="mb-1.5 h-24 w-32 rounded-card bg-lapis-100 dark:bg-lapis-900" />
                        )}
                        <p className="truncate text-sm font-medium">{item.name}</p>
                        <p className="text-sm text-[var(--color-text-muted)]">{item.price} с.</p>
                      </div>
                    ))}
                  </div>
                  <button
                    type="button"
                    onClick={() => document.getElementById('menu')?.scrollIntoView({ behavior: 'smooth' })}
                    className="mt-2 text-sm font-medium text-saffron-700 dark:text-saffron-300"
                  >
                    {t('venue.viewFullMenu')} →
                  </button>
                </div>
              )}

              {venue.lat != null && venue.lng != null && (
                <VenueMiniMap lat={venue.lat} lng={venue.lng} routeUrl={mapsUrl} taxiUrl={taxiUrl} />
              )}

              {previewReviews.length > 0 && (
                <div>
                  <div className="mb-3 flex items-center justify-between">
                    <h2 className="font-display text-lg font-semibold">{t('venue.reviews')}</h2>
                  </div>
                  <ul className="space-y-3">
                    {previewReviews.map((r, i) => (
                      <ReviewListItemRow key={r.id} review={r} venueId={venue.id} index={i} />
                    ))}
                  </ul>
                  <button
                    type="button"
                    onClick={() => document.getElementById('reviews')?.scrollIntoView({ behavior: 'smooth' })}
                    className="mt-2 text-sm font-medium text-saffron-700 dark:text-saffron-300"
                  >
                    {t('venue.allReviews')} →
                  </button>
                </div>
              )}
            </section>

            <section id="menu" className="space-y-4 border-t border-[var(--color-border)] p-4">
              <h2 className="font-display text-lg font-semibold">{t('venue.menu')}</h2>
              {menu && menu.length > 0 ? (
                <VenueMenu categories={menu} />
              ) : (
                <p className="text-sm text-[var(--color-text-muted)]">{t('home.emptySection')}</p>
              )}
            </section>

            <section id="reviews" className="space-y-4 border-t border-[var(--color-border)] p-4">
              <div className="flex items-center justify-between">
                <h2 className="font-display text-lg font-semibold">{t('venue.reviews')}</h2>
                <select
                  className="rounded-pill border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-1.5 text-sm"
                  value={reviewSort}
                  onChange={(e) => setReviewSort(e.target.value as 'helpful' | 'new' | 'rating' | 'photos')}
                >
                  <option value="helpful">{t('venue.reviewsSort.helpful')}</option>
                  <option value="new">{t('venue.reviewsSort.new')}</option>
                  <option value="rating">{t('venue.reviewsSort.rating')}</option>
                  <option value="photos">{t('venue.reviewsSort.photos')}</option>
                </select>
              </div>

              {isAuthenticated && !showReviewForm && (
                <button
                  onClick={() => setShowReviewForm(true)}
                  className="w-full rounded-pill border border-saffron-500/40 py-2.5 text-sm font-semibold text-saffron-700 dark:text-saffron-300"
                >
                  ✍️ {t('venue.reviewForm.writeReview')}
                </button>
              )}
              {showReviewForm && <ReviewForm venueId={venue.id} onDone={() => setShowReviewForm(false)} />}

              {!reviews || sortedReviewItems.length === 0 ? (
                <p className="text-sm text-[var(--color-text-muted)]">{t('venue.noReviews')}</p>
              ) : (
                <ul className="space-y-3">
                  {sortedReviewItems.map((r, i) => (
                    <ReviewListItemRow key={r.id} review={r} venueId={venue.id} index={i} />
                  ))}
                </ul>
              )}
              {reviewsLoading && <p className="text-sm text-[var(--color-text-muted)]">{t('common.loading')}</p>}
            </section>

            <section id="photos" className="space-y-4 border-t border-[var(--color-border)] p-4">
              <h2 className="font-display text-lg font-semibold">{t('venue.tabs.photos')}</h2>
              <VenuePhotoGrid media={venue.media} venueName={venue.name} />
            </section>

            <section id="info" className="space-y-5 border-t border-[var(--color-border)] p-4">
              <div>
                <h2 className="font-display mb-2 text-lg font-semibold">{t('venue.info.hoursTitle')}</h2>
                <ul className="space-y-1 text-sm">
                  {venue.hours.map((h) => (
                    <li
                      key={h.weekday}
                      className={`flex justify-between ${
                        WEEKDAY_LABELS[h.weekday] === todayLabel ? 'font-semibold text-lapis-900 dark:text-cream-50' : 'text-[var(--color-text-muted)]'
                      }`}
                    >
                      <span>
                        {WEEKDAY_LABELS[h.weekday]}
                        {h.isRamadan && <span className="ml-1" aria-hidden="true">🌙</span>}
                      </span>
                      <span>{h.openTime}–{h.closeTime}</span>
                    </li>
                  ))}
                </ul>
              </div>

              {venue.address && (
                <div>
                  <h2 className="font-display mb-2 text-lg font-semibold">{t('venue.info.addressTitle')}</h2>
                  <div className="flex items-center justify-between gap-2 text-sm">
                    <span>{venue.address}</span>
                    <button type="button" onClick={handleCopyAddress} className="flex-shrink-0 text-saffron-700 dark:text-saffron-300">
                      {addressCopied ? t('venue.info.addressCopied') : t('venue.info.copyAddress')}
                    </button>
                  </div>
                </div>
              )}

              {venue.phone && (
                <div>
                  <h2 className="font-display mb-2 text-lg font-semibold">{t('venue.info.phoneTitle')}</h2>
                  <a href={`tel:${venue.phone}`} className="text-sm text-saffron-700 dark:text-saffron-300">
                    {venue.phone}
                  </a>
                </div>
              )}

              {priceHistory && (
                <div>
                  <h2 className="font-display mb-2 text-lg font-semibold">{t('venue.info.priceHistoryTitle')}</h2>
                  <PriceHistoryChart points={priceHistory.points} />
                </div>
              )}

              <div>
                <h2 className="font-display mb-2 text-lg font-semibold">{t('booking.splitBill.title')}</h2>
                <SplitBillCalculator defaultTotal={venue.avgCheck} />
              </div>

              <button type="button" className="text-sm text-[var(--color-text-muted)] underline">
                {t('venue.info.reportInfo')}
              </button>
            </section>
          </div>

          {/* Desktop sticky sidebar */}
          <aside className="hidden md:block">
            <div className="sticky top-20 space-y-3 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-warm-sm">
              <Button variant="accent" className="w-full" onClick={handleBook}>
                📅 {t('booking.bookButton')}
              </Button>
              {venue.phone && (
                <a
                  href={`tel:${venue.phone}`}
                  className="block rounded-pill border border-[var(--color-border)] py-2.5 text-center text-sm font-semibold"
                >
                  📞 {t('venue.callButton')}
                </a>
              )}
              <button
                type="button"
                onClick={handleFavorite}
                className="block w-full rounded-pill border border-[var(--color-border)] py-2.5 text-sm font-semibold"
              >
                {isFavorited ? '♥' : '♡'} {t('venue.favoriteButton')}
              </button>
              {isAuthenticated ? (
                <button
                  type="button"
                  onClick={handleVisit}
                  disabled={visitState !== 'idle'}
                  className="block w-full text-center text-sm text-[var(--color-text-muted)] disabled:opacity-50"
                >
                  ✅ {visitState === 'verified' ? t('venue.verifiedBadge') : t('venue.visitedButton')}
                </button>
              ) : (
                <p className="text-center text-xs text-[var(--color-text-muted)]">{t('venue.loginToVisit')}</p>
              )}
            </div>
          </aside>
        </div>
      </div>

      {/* Mobile sticky bottom CTA */}
      <div
        className="fixed inset-x-0 bottom-14 z-30 flex gap-2 border-t border-[var(--color-border)] bg-[var(--color-surface)] p-3 shadow-warm-lg md:hidden"
        style={{ paddingBottom: 'env(safe-area-inset-bottom)' }}
      >
        {venue.phone && (
          <a
            href={`tel:${venue.phone}`}
            className="flex flex-shrink-0 items-center justify-center rounded-pill border border-[var(--color-border)] px-4 text-sm font-semibold"
          >
            📞
          </a>
        )}
        <Button variant="accent" className="flex-1" onClick={handleBook}>
          {t('booking.bookButton')}
        </Button>
        <button
          type="button"
          onClick={handleFavorite}
          aria-label={t('venue.favoriteButton')}
          className="flex flex-shrink-0 items-center justify-center rounded-pill border border-[var(--color-border)] px-4 text-lg"
        >
          {isFavorited ? '♥' : '♡'}
        </button>
      </div>

      {showBookingSheet && (
        <BookingSheet
          venueId={venue.id}
          avgCheck={venue.avgCheck}
          defaultGuests={venue.capacity ?? undefined}
          showBanquetTab={venue.categoryCode === 'banquet_hall'}
          onClose={() => setShowBookingSheet(false)}
        />
      )}
    </div>
  );
}

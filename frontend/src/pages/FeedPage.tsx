import { useCallback, useEffect, useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { Link } from 'react-router-dom';
import { useGetFeedVideosQuery, useTrackFeedViewMutation, type FeedVideoItem } from '../features/feed/feedApi';
import { useToggleFavoriteMutation } from '../features/favorites/favoritesApi';

function FeedSlide({ item, isActive }: { item: FeedVideoItem; isActive: boolean }) {
  const { t } = useTranslation();
  const videoRef = useRef<HTMLVideoElement | null>(null);
  const [muted, setMuted] = useState(true);
  const [favorited, setFavorited] = useState(false);
  const [trackView] = useTrackFeedViewMutation();
  const [toggleFavorite] = useToggleFavoriteMutation();
  const hasTrackedView = useRef(false);

  useEffect(() => {
    const video = videoRef.current;
    if (!video) return;
    if (isActive) {
      video.play().catch(() => {
        // Autoplay can be rejected by the browser before the user has interacted with the
        // page at all; muted playback should always be allowed, but swallow the rejection
        // defensively rather than letting it surface as an unhandled promise error.
      });
      if (!hasTrackedView.current) {
        hasTrackedView.current = true;
        trackView(item.id);
      }
    } else {
      video.pause();
    }
  }, [isActive, item.id, trackView]);

  const handleToggleMute = () => {
    setMuted((m) => !m);
  };

  const handleToggleFavorite = () => {
    setFavorited((f) => !f);
    toggleFavorite({ venueId: item.venueId, favorite: !favorited });
  };

  return (
    <section className="relative flex h-screen w-full flex-shrink-0 snap-start items-center justify-center bg-black">
      <video
        ref={videoRef}
        src={item.videoUrl}
        poster={item.thumbnailUrl ?? undefined}
        muted={muted}
        loop
        playsInline
        className="h-full w-full object-cover"
        onClick={handleToggleMute}
      />

      <button
        type="button"
        onClick={handleToggleMute}
        aria-label={muted ? t('feed.unmute') : t('feed.mute')}
        className="absolute right-4 top-4 rounded-full bg-black/40 p-2 text-lg text-white backdrop-blur-sm"
      >
        {muted ? '🔇' : '🔊'}
      </button>

      <div className="absolute inset-x-0 bottom-0 flex flex-col gap-3 bg-gradient-to-t from-black/80 via-black/30 to-transparent p-5 text-white">
        {item.sourceType === 'review' && item.reviewerNickname && (
          <p className="text-xs text-cream-100/80">
            {t('feed.reviewBy', { name: item.reviewerNickname })}
            {item.reviewTextSnippet ? `: "${item.reviewTextSnippet}"` : ''}
          </p>
        )}

        <div className="flex items-end justify-between gap-3">
          <div className="min-w-0">
            <h2 className="font-display text-lg font-semibold">{item.venueName}</h2>
            <div className="mt-1 flex flex-wrap items-center gap-2 text-xs text-cream-100/85">
              <span className="rounded-pill bg-white/15 px-2 py-0.5">{t(`categories.${item.venueCategoryCode}`)}</span>
              <span>⭐ {item.venueRatingOverall.toFixed(1)}</span>
              {item.venueAvgCheck != null && <span>{t('feed.avgCheck', { amount: item.venueAvgCheck })}</span>}
              {item.venueIsVerified && <span title={t('feed.verified')}>✅</span>}
              {item.venueOpenNow && <span className="text-emerald-300">{t('feed.openNow')}</span>}
            </div>
          </div>

          <div className="flex flex-shrink-0 flex-col items-center gap-3">
            <button
              type="button"
              onClick={handleToggleFavorite}
              aria-label={t('feed.favorite')}
              className="rounded-full bg-white/15 p-3 text-xl backdrop-blur-sm"
            >
              {favorited ? '❤️' : '🤍'}
            </button>
            <Link
              to={`/venue/${item.venueId}`}
              className="rounded-pill bg-saffron-500 px-4 py-2 text-sm font-semibold text-lapis-900 shadow-warm-md"
            >
              {t('feed.viewVenue')}
            </Link>
          </div>
        </div>
      </div>
    </section>
  );
}

export default function FeedPage() {
  const { t } = useTranslation();
  const [cursor, setCursor] = useState<string | null>(null);
  const [activeId, setActiveId] = useState<string | null>(null);
  const { data, isLoading, isFetching } = useGetFeedVideosQuery({ cursor });
  const containerRef = useRef<HTMLDivElement | null>(null);
  const sentinelRef = useRef<HTMLDivElement | null>(null);
  const slideRefs = useRef(new Map<string, HTMLDivElement>());

  const items = data?.items ?? [];
  const nextCursor = data?.nextCursor ?? null;
  const hasMore = Boolean(nextCursor);

  const loadMore = useCallback(() => {
    if (nextCursor) {
      setCursor(nextCursor);
    }
  }, [nextCursor]);

  // Infinite-scroll sentinel, same IntersectionObserver pattern used by VenueGrid for
  // appending pages once the user nears the end of the list.
  useEffect(() => {
    if (!sentinelRef.current || !hasMore || isFetching) return;
    const observer = new IntersectionObserver((entries) => {
      if (entries[0]?.isIntersecting) loadMore();
    });
    observer.observe(sentinelRef.current);
    return () => observer.disconnect();
  }, [hasMore, isFetching, loadMore]);

  // Per-slide visibility observer drives autoplay/pause: whichever slide crosses the 60%
  // visibility threshold inside the scroll container becomes the "active" (playing) one.
  useEffect(() => {
    const root = containerRef.current;
    if (!root) return;
    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            const id = entry.target.getAttribute('data-feed-id');
            if (id) setActiveId(id);
          }
        });
      },
      { root, threshold: 0.6 },
    );
    slideRefs.current.forEach((el) => observer.observe(el));
    return () => observer.disconnect();
  }, [items.length]);

  return (
    <div ref={containerRef} className="h-screen w-full snap-y snap-mandatory overflow-y-scroll bg-black">
      {isLoading && (
        <div className="flex h-screen items-center justify-center text-white">{t('feed.loading')}</div>
      )}

      {!isLoading && items.length === 0 && (
        <div className="flex h-screen flex-col items-center justify-center gap-2 text-white">
          <p className="text-lg">{t('feed.empty')}</p>
          <Link to="/search" className="text-saffron-400 underline">
            {t('feed.browseCatalog')}
          </Link>
        </div>
      )}

      {items.map((item) => (
        <div
          key={item.id}
          data-feed-id={item.id}
          ref={(el) => {
            if (el) slideRefs.current.set(item.id, el);
            else slideRefs.current.delete(item.id);
          }}
        >
          <FeedSlide item={item} isActive={activeId === item.id} />
        </div>
      ))}

      <div ref={sentinelRef} className="h-1 w-full" />
    </div>
  );
}

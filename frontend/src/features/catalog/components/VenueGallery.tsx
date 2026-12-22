import { useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { motion, useReducedMotion } from 'framer-motion';
import type { VenueMedia } from '../venuesApi';
import { thumbnailUrl } from '../../../shared/lib/imageUrl';

function MediaFrame({
  media,
  alt,
  className,
  size,
}: {
  media: VenueMedia;
  alt: string;
  className?: string;
  /** Request a smaller variant for thumbnail-sized frames; omit for hero/full views. */
  size?: number;
}) {
  if (media.type === 'video') {
    return (
      <div className={`relative ${className ?? ''}`}>
        <video src={media.url} className="h-full w-full object-cover" muted playsInline />
        <span className="absolute inset-0 flex items-center justify-center">
          <span className="flex h-10 w-10 items-center justify-center rounded-full bg-lapis-900/55 text-cream-50 backdrop-blur-sm">
            ▶
          </span>
        </span>
      </div>
    );
  }
  return (
    <img
      src={size ? thumbnailUrl(media.url, size) : media.url}
      alt={alt}
      loading="lazy"
      decoding="async"
      className={`object-cover ${className ?? ''}`}
    />
  );
}

export default function VenueGallery({
  media,
  venueName,
  isFavorited,
  onToggleFavorite,
  lite,
}: {
  media: VenueMedia[];
  venueName: string;
  isFavorited: boolean;
  onToggleFavorite: () => void;
  lite: boolean;
}) {
  const navigate = useNavigate();
  const reduceMotion = useReducedMotion();
  const [activeIndex, setActiveIndex] = useState(0);
  const [lightboxOpen, setLightboxOpen] = useState(false);
  const [heartPulse, setHeartPulse] = useState(0);
  const scrollerRef = useRef<HTMLDivElement | null>(null);

  const items = media.length > 0 ? media : [];

  const handleScroll = () => {
    const el = scrollerRef.current;
    if (!el || el.clientWidth === 0) return;
    setActiveIndex(Math.round(el.scrollLeft / el.clientWidth));
  };

  const handleFavoriteClick = () => {
    setHeartPulse((n) => n + 1);
    onToggleFavorite();
  };

  const handleShare = async () => {
    const url = window.location.href;
    if (navigator.share) {
      await navigator.share({ title: venueName, url }).catch(() => undefined);
    } else {
      await navigator.clipboard.writeText(url);
    }
  };

  if (items.length === 0) {
    return <div className="aspect-video w-full bg-lapis-100 dark:bg-lapis-900" />;
  }

  return (
    <div className="relative">
      {/* Mobile: full-bleed swipeable */}
      <div className="relative md:hidden">
        <div
          ref={scrollerRef}
          onScroll={handleScroll}
          className="flex aspect-video w-full snap-x snap-mandatory overflow-x-auto scroll-smooth"
        >
          {items.map((m, i) => (
            <button
              key={m.id}
              type="button"
              onClick={() => setLightboxOpen(true)}
              className="h-full w-full flex-shrink-0 snap-center"
              aria-label={`${venueName} ${i + 1}/${items.length}`}
            >
              {lite ? <div className="h-full w-full bg-lapis-100 dark:bg-lapis-900" /> : <MediaFrame media={m} alt={venueName} className="h-full w-full" />}
            </button>
          ))}
        </div>

        {items.length > 1 && (
          <>
            <div className="absolute right-3 top-3 rounded-pill bg-lapis-900/55 px-2.5 py-1 text-xs font-medium text-cream-50 backdrop-blur-sm">
              {activeIndex + 1} / {items.length}
            </div>
            <div className="absolute inset-x-0 bottom-3 flex justify-center gap-1.5">
              {items.map((m, i) => (
                <span
                  key={m.id}
                  className={`h-1.5 w-1.5 rounded-full transition-colors ${i === activeIndex ? 'bg-saffron-500' : 'bg-cream-50/60'}`}
                />
              ))}
            </div>
          </>
        )}
      </div>

      {/* Desktop: main + thumbnail grid */}
      <div className="hidden gap-2 md:flex md:h-[420px]">
        <button
          type="button"
          onClick={() => setLightboxOpen(true)}
          className="relative h-full w-[60%] overflow-hidden rounded-card"
        >
          {lite ? (
            <div className="h-full w-full bg-lapis-100 dark:bg-lapis-900" />
          ) : (
            <MediaFrame media={items[activeIndex] ?? items[0]} alt={venueName} className="h-full w-full" />
          )}
        </button>
        <div className="grid w-[40%] grid-cols-2 gap-2">
          {items.slice(1, 5).map((m, i) => (
            <button
              key={m.id}
              type="button"
              onClick={() => setActiveIndex(i + 1)}
              className="relative overflow-hidden rounded-card"
            >
              {lite ? <div className="h-full w-full bg-lapis-100 dark:bg-lapis-900" /> : <MediaFrame media={m} alt="" className="h-full w-full" size={240} />}
              {i === 3 && items.length > 5 && (
                <span className="absolute inset-0 flex items-center justify-center bg-lapis-900/55 text-sm font-semibold text-cream-50">
                  +{items.length - 5}
                </span>
              )}
            </button>
          ))}
        </div>
      </div>

      {/* Overlay controls (both layouts) */}
      <div className="absolute inset-x-3 top-3 flex items-center justify-between">
        <button
          type="button"
          onClick={() => navigate(-1)}
          aria-label="Back"
          className="flex h-9 w-9 items-center justify-center rounded-full bg-lapis-900/45 text-cream-50 backdrop-blur-sm"
        >
          ←
        </button>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={handleShare}
            aria-label="Share"
            className="flex h-9 w-9 items-center justify-center rounded-full bg-lapis-900/45 text-cream-50 backdrop-blur-sm"
          >
            ⤴
          </button>
          <button
            type="button"
            onClick={handleFavoriteClick}
            aria-label="Favorite"
            aria-pressed={isFavorited}
            className="flex h-9 w-9 items-center justify-center rounded-full bg-lapis-900/45 text-cream-50 backdrop-blur-sm"
          >
            <motion.span
              key={reduceMotion ? 'static' : heartPulse}
              initial={reduceMotion ? false : { scale: 0.6 }}
              animate={{ scale: 1 }}
              transition={{ type: 'spring', stiffness: 400, damping: 10 }}
              className={isFavorited ? 'text-pomegranate-500' : ''}
            >
              {isFavorited ? '♥' : '♡'}
            </motion.span>
          </button>
        </div>
      </div>

      {lightboxOpen && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-lapis-900/90 p-4"
          onClick={() => setLightboxOpen(false)}
        >
          <button
            type="button"
            onClick={() => setLightboxOpen(false)}
            aria-label="Close"
            className="absolute right-4 top-4 flex h-9 w-9 items-center justify-center rounded-full bg-cream-50/15 text-cream-50"
          >
            ✕
          </button>
          <div
            className="flex max-h-full w-full max-w-3xl snap-x snap-mandatory gap-2 overflow-x-auto"
            onClick={(e) => e.stopPropagation()}
          >
            {items.map((m) => (
              <MediaFrame key={m.id} media={m} alt={venueName} className="max-h-[80vh] w-full flex-shrink-0 snap-center rounded-card" />
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

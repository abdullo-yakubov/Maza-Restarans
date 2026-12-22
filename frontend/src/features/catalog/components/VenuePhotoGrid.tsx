import { useState } from 'react';
import type { VenueMedia } from '../venuesApi';
import { thumbnailUrl } from '../../../shared/lib/imageUrl';

export default function VenuePhotoGrid({ media, venueName }: { media: VenueMedia[]; venueName: string }) {
  const [openIndex, setOpenIndex] = useState<number | null>(null);

  if (media.length === 0) return null;

  return (
    <>
      <div className="grid grid-cols-3 gap-1.5">
        {media.map((m, i) => (
          <button
            key={m.id}
            type="button"
            onClick={() => setOpenIndex(i)}
            className="relative aspect-square overflow-hidden rounded-card"
          >
            {m.type === 'video' ? (
              <>
                <video src={m.url} className="h-full w-full object-cover" muted playsInline />
                <span className="absolute inset-0 flex items-center justify-center bg-lapis-900/25">
                  <span className="flex h-7 w-7 items-center justify-center rounded-full bg-lapis-900/55 text-xs text-cream-50">▶</span>
                </span>
              </>
            ) : (
              <img
                src={thumbnailUrl(m.url, 280)}
                alt={`${venueName} ${i + 1}`}
                loading="lazy"
                decoding="async"
                className="h-full w-full object-cover"
              />
            )}
          </button>
        ))}
      </div>

      {openIndex != null && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-lapis-900/90 p-4"
          onClick={() => setOpenIndex(null)}
        >
          <button
            type="button"
            onClick={() => setOpenIndex(null)}
            aria-label="Close"
            className="absolute right-4 top-4 flex h-9 w-9 items-center justify-center rounded-full bg-cream-50/15 text-cream-50"
          >
            ✕
          </button>
          <div className="absolute left-4 top-4 rounded-pill bg-lapis-900/55 px-2.5 py-1 text-xs font-medium text-cream-50">
            {openIndex + 1} / {media.length}
          </div>
          <div
            className="flex max-h-full w-full max-w-3xl snap-x snap-mandatory gap-2 overflow-x-auto"
            onClick={(e) => e.stopPropagation()}
          >
            {media.map((m) =>
              m.type === 'video' ? (
                <video
                  key={m.id}
                  src={m.url}
                  controls
                  playsInline
                  className="max-h-[80vh] w-full flex-shrink-0 snap-center rounded-card"
                />
              ) : (
                <img
                  key={m.id}
                  src={m.url}
                  alt={venueName}
                  className="max-h-[80vh] w-full flex-shrink-0 snap-center rounded-card object-contain"
                />
              ),
            )}
          </div>
        </div>
      )}
    </>
  );
}

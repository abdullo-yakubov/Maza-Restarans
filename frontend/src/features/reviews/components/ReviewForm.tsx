import { useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useCreateReviewMutation, useUploadMediaMutation } from '../reviewsApi';
import type { Ratings } from '../reviewsApi';
import { PURPOSES } from '../../catalog/catalogReference';
import { Button } from '../../../shared/ui/button';

const CRITERIA: Array<keyof Ratings> = ['food', 'service', 'atmosphere', 'price', 'cleanliness'];

function StarPicker({ value, onChange }: { value: number; onChange: (v: number) => void }) {
  return (
    <div className="flex gap-1">
      {[1, 2, 3, 4, 5].map((n) => (
        <button
          key={n}
          type="button"
          onClick={() => onChange(n)}
          className={`text-xl transition-colors ${n <= value ? 'text-saffron-500' : 'text-[var(--color-border)]'}`}
          aria-label={`${n}`}
        >
          ★
        </button>
      ))}
    </div>
  );
}

export default function ReviewForm({ venueId, onDone }: { venueId: string; onDone: () => void }) {
  const { t } = useTranslation();
  const [ratings, setRatings] = useState<Ratings>({ food: 0, service: 0, atmosphere: 0, price: 0, cleanliness: 0 });
  const [purpose, setPurpose] = useState<string | null>(null);
  const [tags, setTags] = useState<string[]>([]);
  const [text, setText] = useState('');
  const [photoFiles, setPhotoFiles] = useState<File[]>([]);
  const [geoState, setGeoState] = useState<'idle' | 'granted' | 'denied'>('idle');
  const [geo, setGeo] = useState<{ lat: number; lng: number } | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [resultMsg, setResultMsg] = useState<string | null>(null);
  const fileInputRef = useRef<HTMLInputElement | null>(null);

  const [createReview, { isLoading: isSubmitting }] = useCreateReviewMutation();
  const [uploadMedia] = useUploadMediaMutation();

  const tagOptions = t('venue.reviewForm.tagOptions', { returnObjects: true }) as string[];

  const toggleTag = (tag: string) => setTags((prev) => (prev.includes(tag) ? prev.filter((x) => x !== tag) : [...prev, tag]));

  const requestGeo = () => {
    if (!navigator.geolocation) {
      setGeoState('denied');
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        setGeo({ lat: pos.coords.latitude, lng: pos.coords.longitude });
        setGeoState('granted');
      },
      () => setGeoState('denied'),
    );
  };

  const handleSubmit = async () => {
    setError(null);
    if (CRITERIA.some((c) => ratings[c] === 0)) {
      setError(t('venue.reviewForm.errors.incomplete'));
      return;
    }

    try {
      const mediaIds: string[] = [];
      for (const file of photoFiles) {
        const uploaded = await uploadMedia({ type: 'photo', file }).unwrap();
        mediaIds.push(uploaded.mediaId);
      }

      const result = await createReview({
        venueId,
        ratings,
        text: text || undefined,
        purpose: purpose ?? undefined,
        tags,
        geo: geo ?? undefined,
        mediaIds,
      }).unwrap();

      setResultMsg(result.status === 'published' ? t('venue.reviewForm.success') : t('venue.reviewForm.successPending'));
      setTimeout(onDone, 1200);
    } catch (err) {
      const apiError = err as { data?: { code?: string } };
      if (apiError.data?.code === 'review.already_reviewed') {
        setError(t('venue.reviewForm.errors.alreadyReviewed'));
      } else {
        setError(t('venue.reviewForm.errors.generic'));
      }
    }
  };

  if (resultMsg) {
    return (
      <p className="rounded-card border border-halal/30 bg-halal/10 p-3 text-sm text-halal">{resultMsg}</p>
    );
  }

  return (
    <div className="rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-4 shadow-warm-sm">
      <h3 className="font-display mb-3 text-lg font-semibold">{t('venue.reviewForm.title')}</h3>

      <div className="mb-3 space-y-2">
        {CRITERIA.map((c) => (
          <div key={c} className="flex items-center justify-between">
            <span className="text-sm text-[var(--color-text-muted)]">{t(`venue.ratingBreakdown.${c}`)}</span>
            <StarPicker value={ratings[c]} onChange={(v) => setRatings((prev) => ({ ...prev, [c]: v }))} />
          </div>
        ))}
      </div>

      <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('venue.reviewForm.purposeLabel')}</label>
      <div className="mb-3 flex flex-wrap gap-2">
        {PURPOSES.map((p) => (
          <button
            key={p}
            type="button"
            onClick={() => setPurpose(purpose === p ? null : p)}
            className={`rounded-pill border px-3 py-1.5 text-xs font-medium transition-colors ${
              purpose === p
                ? 'border-saffron-500 bg-saffron-500 text-lapis-900'
                : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            {t(`venue.reviewForm.purposes.${p}`)}
          </button>
        ))}
      </div>

      <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('venue.reviewForm.tagsLabel')}</label>
      <div className="mb-3 flex flex-wrap gap-2">
        {tagOptions.map((tag) => (
          <button
            key={tag}
            type="button"
            onClick={() => toggleTag(tag)}
            className={`rounded-pill border px-3 py-1 text-xs transition-colors ${
              tags.includes(tag)
                ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
            }`}
          >
            {tag}
          </button>
        ))}
      </div>

      <textarea
        className="mb-3 w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-saffron-500"
        rows={3}
        placeholder={t('venue.reviewForm.textPlaceholder')}
        value={text}
        onChange={(e) => setText(e.target.value)}
      />

      <input
        ref={fileInputRef}
        type="file"
        accept="image/jpeg,image/png,image/webp"
        multiple
        className="hidden"
        onChange={(e) => setPhotoFiles(Array.from(e.target.files ?? []))}
      />
      <button
        type="button"
        className="mb-3 rounded-pill border border-[var(--color-border)] px-3 py-1.5 text-sm"
        onClick={() => fileInputRef.current?.click()}
      >
        📷 {t('venue.reviewForm.addPhoto')} {photoFiles.length > 0 ? `(${photoFiles.length})` : ''}
      </button>

      {geoState === 'idle' && (
        <button type="button" onClick={requestGeo} className="mb-3 block text-sm text-saffron-700 dark:text-saffron-300">
          📍 {t('venue.reviewForm.geoHint')}
        </button>
      )}
      {geoState === 'granted' && <p className="mb-3 text-sm text-halal">✓ {t('venue.reviewForm.geoVerified')}</p>}
      {geoState === 'denied' && <p className="mb-3 text-sm text-[var(--color-text-muted)]">{t('venue.reviewForm.geoDenied')}</p>}

      {error && <p className="mb-3 text-sm text-pomegranate-500">{error}</p>}

      <div className="flex gap-2">
        <Button variant="accent" onClick={handleSubmit} disabled={isSubmitting} className="flex-1">
          {isSubmitting ? t('venue.reviewForm.submitting') : t('venue.reviewForm.submit')}
        </Button>
        <Button variant="outline" onClick={onDone}>
          {t('venue.reviewForm.cancel')}
        </Button>
      </div>
    </div>
  );
}

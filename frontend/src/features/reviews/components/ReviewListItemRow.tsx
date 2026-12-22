import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useSelector } from 'react-redux';
import { motion } from 'framer-motion';
import type { RootState } from '../../../app/store';
import type { ReviewItem } from '../../catalog/venuesApi';
import { useLikeReviewMutation, useReportReviewMutation } from '../reviewsApi';
import { Avatar } from '../../../shared/ui/avatar';

export default function ReviewListItemRow({
  review,
  venueId,
  index = 0,
}: {
  review: ReviewItem;
  venueId: string;
  index?: number;
}) {
  const { t } = useTranslation();
  const isAuthenticated = useSelector((s: RootState) => s.auth.isAuthenticated);

  const [liked, setLiked] = useState(review.likedByMe);
  const [likesCount, setLikesCount] = useState(review.likesCount);
  const [reported, setReported] = useState(false);

  const [likeReview] = useLikeReviewMutation();
  const [reportReview] = useReportReviewMutation();

  const handleLike = async () => {
    if (!isAuthenticated) return;
    const nextLiked = !liked;
    setLiked(nextLiked);
    setLikesCount((c) => c + (nextLiked ? 1 : -1));
    try {
      const result = await likeReview({ id: review.id, venueId, like: nextLiked }).unwrap();
      setLiked(result.liked);
      setLikesCount(result.likesCount);
    } catch {
      setLiked(!nextLiked);
      setLikesCount((c) => c + (nextLiked ? -1 : 1));
    }
  };

  const handleReport = async () => {
    const reason = window.prompt(t('venue.reportReasonPrompt'));
    if (!reason) return;
    await reportReview({ id: review.id, reason }).unwrap().catch(() => undefined);
    setReported(true);
  };

  const visiblePhotos = review.mediaUrls.slice(0, 3);
  const overflowCount = review.mediaUrls.length - visiblePhotos.length;

  return (
    <motion.li
      initial={{ opacity: 0, y: 16 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, margin: '-10%' }}
      transition={{ delay: Math.min(index, 6) * 0.08, duration: 0.3 }}
      className="rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-3.5 shadow-warm-sm"
    >
      <div className="mb-1.5 flex items-center gap-2.5">
        <Avatar>{review.user.nickname.slice(0, 1).toUpperCase()}</Avatar>
        <div className="flex-1">
          <div className="flex items-center gap-1.5">
            <span className="text-sm font-semibold">{review.user.nickname}</span>
            {review.user.isExpert && (
              <span className="text-xs font-medium text-saffron-700 dark:text-saffron-300">★ Expert</span>
            )}
          </div>
          {review.purpose && (
            <span className="text-xs text-[var(--color-text-muted)]">{t(`venue.reviewForm.purposes.${review.purpose}`)}</span>
          )}
        </div>
        <span className="flex-shrink-0 text-xs text-[var(--color-text-muted)]">
          {new Date(review.createdAt).toLocaleDateString()}
        </span>
      </div>

      {review.visitVerified && (
        <span className="mb-1.5 inline-block rounded-pill bg-halal/10 px-2 py-0.5 text-xs font-medium text-halal dark:bg-halal/20">
          ✓ {t('venue.verifiedBadge')}
        </span>
      )}

      {review.text && <p className="text-sm leading-relaxed text-[var(--color-text)]">{review.text}</p>}

      {review.tags.length > 0 && (
        <div className="mt-2 flex flex-wrap gap-1.5">
          {review.tags.map((tag) => (
            <span
              key={tag}
              className="rounded-pill bg-[var(--color-border)]/50 px-2 py-0.5 text-xs text-[var(--color-text-muted)]"
            >
              {tag}
            </span>
          ))}
        </div>
      )}

      {visiblePhotos.length > 0 && (
        <div className="mt-2.5 flex gap-2">
          {visiblePhotos.map((url, i) => (
            <div key={url} className="relative h-16 w-16 flex-shrink-0 overflow-hidden rounded-card">
              <img src={url} alt="" loading="lazy" className="h-full w-full object-cover" />
              {i === visiblePhotos.length - 1 && overflowCount > 0 && (
                <span className="absolute inset-0 flex items-center justify-center bg-lapis-900/55 text-xs font-semibold text-cream-50">
                  +{overflowCount}
                </span>
              )}
            </div>
          ))}
        </div>
      )}

      <div className="mt-3 flex items-center gap-4 text-xs text-[var(--color-text-muted)]">
        <button
          onClick={handleLike}
          disabled={!isAuthenticated}
          title={!isAuthenticated ? t('venue.loginToLike') : undefined}
          className={liked ? 'font-medium text-saffron-700 dark:text-saffron-300' : ''}
        >
          👍 {t('venue.helpful')} ({likesCount})
        </button>
        <button onClick={handleReport} disabled={reported} className="disabled:opacity-50">
          {reported ? t('venue.reportSent') : t('venue.report')}
        </button>
      </div>

      {review.reply && (
        <div className="mt-3 rounded-card bg-lapis-100/60 p-2.5 text-sm dark:bg-lapis-700/15">
          <p className="mb-0.5 text-xs font-semibold text-lapis-700 dark:text-saffron-300">{t('venue.venueReplyLabel')}</p>
          <p className="text-[var(--color-text)]">{review.reply.text}</p>
        </div>
      )}
    </motion.li>
  );
}

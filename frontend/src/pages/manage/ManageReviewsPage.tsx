import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetManageReviewsQuery, useReplyToManageReviewMutation } from '../../features/manage/manageApi';

function ReplyBox({ venueId, reviewId }: { venueId: string; reviewId: string }) {
  const { t } = useTranslation();
  const [text, setText] = useState('');
  const [reply, { isLoading }] = useReplyToManageReviewMutation();

  const send = async () => {
    if (!text.trim()) return;
    await reply({ venueId, reviewId, text }).unwrap();
    setText('');
  };

  return (
    <div className="mt-2 flex gap-2">
      <input
        className="flex-1 rounded border px-2 py-1 text-sm"
        placeholder={t('venue.replyPlaceholder')}
        value={text}
        onChange={(e) => setText(e.target.value)}
      />
      <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white disabled:opacity-50" disabled={isLoading} onClick={send}>
        {t('venue.replySend')}
      </button>
    </div>
  );
}

export default function ManageReviewsPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: reviews, isLoading } = useGetManageReviewsQuery({ id: venueId });

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <ul className="space-y-3">
      {reviews?.map((r) => (
        <li key={r.id} className="rounded border p-3">
          <div className="flex items-center justify-between text-sm">
            <span className="font-medium">{r.userNickname}</span>
            <span className="text-xs text-gray-500">{new Date(r.createdAt).toLocaleDateString()}</span>
          </div>
          {r.text && <p className="mt-1 text-sm">{r.text}</p>}
          {r.replyText ? (
            <p className="mt-2 rounded bg-gray-50 p-2 text-sm">
              <span className="font-medium">{t('venue.venueReplyLabel')}: </span>
              {r.replyText}
            </p>
          ) : (
            <ReplyBox venueId={venueId} reviewId={r.id} />
          )}
        </li>
      ))}
      {(!reviews || reviews.length === 0) && <p className="text-sm text-gray-500">{t('venue.noReviews')}</p>}
    </ul>
  );
}

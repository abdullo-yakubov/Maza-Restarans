import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetAdminReviewsQuery, useDeleteAdminReviewMutation, useUpdateAdminReviewStatusMutation } from '../../features/admin/adminApi';

export default function AdminReviewsPage() {
  const { t } = useTranslation();
  const [status, setStatus] = useState('');
  const [venueId, setVenueId] = useState('');
  const { data, isLoading } = useGetAdminReviewsQuery({ status: status || undefined, venueId: venueId || undefined });
  const [deleteReview] = useDeleteAdminReviewMutation();
  const [updateStatus] = useUpdateAdminReviewStatusMutation();

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2">
        <select className="rounded border px-2 py-1.5 text-sm" value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">{t('admin.reviews.allStatuses')}</option>
          <option value="published">{t('admin.reviews.published')}</option>
          <option value="pending">{t('admin.reviews.pending')}</option>
          <option value="rejected">{t('admin.reviews.rejected')}</option>
        </select>
        <input
          className="w-64 rounded border px-2 py-1.5 text-sm"
          placeholder={t('admin.reviews.venueIdFilter')}
          value={venueId}
          onChange={(e) => setVenueId(e.target.value)}
        />
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-2">
          {data?.items.map((r) => (
            <li key={r.id} className="rounded border p-2 text-sm">
              <div className="flex items-start justify-between gap-2">
                <div>
                  <div className="font-medium">
                    {r.venueName} · {r.userNickname} · {r.status}
                  </div>
                  {r.text && <p className="mt-1 text-gray-700">{r.text}</p>}
                </div>
                <div className="flex shrink-0 gap-2 text-xs">
                  {r.status !== 'published' && (
                    <button className="text-green-600" onClick={() => updateStatus({ id: r.id, status: 'published' })}>
                      {t('admin.reviews.approve')}
                    </button>
                  )}
                  {r.status !== 'rejected' && (
                    <button className="text-orange-600" onClick={() => updateStatus({ id: r.id, status: 'rejected' })}>
                      {t('admin.reviews.reject')}
                    </button>
                  )}
                  <button
                    className="text-red-600"
                    onClick={() => window.confirm(t('admin.reviews.deleteConfirm')) && deleteReview(r.id)}
                  >
                    {t('admin.reviews.delete')}
                  </button>
                </div>
              </div>
            </li>
          ))}
          {(!data || data.items.length === 0) && <p className="text-sm text-gray-500">—</p>}
        </ul>
      )}
    </div>
  );
}

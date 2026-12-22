import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetExpertVerificationsQuery, useDecideExpertVerificationMutation } from '../../features/admin/adminApi';

export default function AdminExpertVerificationsPage() {
  const { t } = useTranslation();
  const { data, isLoading } = useGetExpertVerificationsQuery({ status: 'pending' });
  const [decide] = useDecideExpertVerificationMutation();
  const [comments, setComments] = useState<Record<number, string>>({});

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <ul className="space-y-2">
      {data?.items.map((r) => (
        <li key={r.id} className="rounded border p-2 text-sm">
          <div className="flex items-center justify-between">
            <span className="font-medium">{r.userNickname}</span>
            <span>{r.status}</span>
          </div>
          {r.comment && <div className="text-xs text-gray-500">{r.comment}</div>}
          {r.status === 'pending' && (
            <div className="mt-1 flex gap-1">
              <input
                className="flex-1 rounded border px-2 py-0.5 text-xs"
                placeholder={t('admin.experts.commentPlaceholder')}
                value={comments[r.id] ?? ''}
                onChange={(e) => setComments({ ...comments, [r.id]: e.target.value })}
              />
              <button
                className="rounded bg-green-600 px-2 py-0.5 text-xs text-white"
                onClick={() => decide({ id: r.id, approve: true, comment: comments[r.id] })}
              >
                {t('admin.experts.approve')}
              </button>
              <button
                className="rounded bg-red-600 px-2 py-0.5 text-xs text-white"
                onClick={() => decide({ id: r.id, approve: false, comment: comments[r.id] })}
              >
                {t('admin.experts.reject')}
              </button>
            </div>
          )}
        </li>
      ))}
      {(!data || data.items.length === 0) && <p className="text-sm text-gray-500">{t('admin.experts.empty')}</p>}
    </ul>
  );
}

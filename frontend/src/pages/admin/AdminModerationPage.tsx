import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetModerationQueueQuery, useDecideModerationItemMutation } from '../../features/admin/adminApi';

export default function AdminModerationPage() {
  const { t } = useTranslation();
  const [status, setStatus] = useState('pending');
  const { data, isLoading } = useGetModerationQueueQuery({ status: status || undefined });
  const [decide] = useDecideModerationItemMutation();

  const reject = (id: number) => {
    const reason = window.prompt(t('admin.moderation.reasonPrompt')) ?? undefined;
    decide({ id, approve: false, reason });
  };

  return (
    <div>
      <select
        className="mb-3 rounded border px-2 py-1.5 text-sm"
        value={status}
        onChange={(e) => setStatus(e.target.value)}
      >
        <option value="">{t('admin.moderation.allStatuses')}</option>
        <option value="pending">{t('admin.moderation.pending')}</option>
        <option value="approved">{t('admin.moderation.approved')}</option>
        <option value="rejected">{t('admin.moderation.rejected')}</option>
      </select>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-2">
          {data?.items.map((item) => (
            <li key={item.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {item.entityType} · {item.entityId} · {item.status}
                {item.reason && <span className="ml-2 text-xs text-gray-500">({item.reason})</span>}
              </span>
              {item.status === 'pending' && (
                <span className="space-x-2 text-xs">
                  <button className="text-green-600" onClick={() => decide({ id: item.id, approve: true })}>
                    {t('admin.moderation.approve')}
                  </button>
                  <button className="text-red-600" onClick={() => reject(item.id)}>
                    {t('admin.moderation.reject')}
                  </button>
                </span>
              )}
            </li>
          ))}
          {(!data || data.items.length === 0) && <p className="text-sm text-gray-500">—</p>}
        </ul>
      )}
    </div>
  );
}

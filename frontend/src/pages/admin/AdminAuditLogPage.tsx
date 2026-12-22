import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetAuditLogQuery } from '../../features/admin/adminApi';

export default function AdminAuditLogPage() {
  const { t } = useTranslation();
  const [entityType, setEntityType] = useState('');
  const [page, setPage] = useState(1);
  const { data, isLoading } = useGetAuditLogQuery({ entityType: entityType || undefined, page });

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2">
        <input
          className="w-48 rounded border px-2 py-1 text-sm"
          placeholder={t('admin.audit.entityType')}
          value={entityType}
          onChange={(e) => {
            setEntityType(e.target.value);
            setPage(1);
          }}
        />
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <>
          <ul className="space-y-1">
            {data?.items.map((entry) => (
              <li key={entry.id} className="rounded border p-2 text-sm">
                <div className="flex items-center justify-between">
                  <span className="font-medium">{entry.action}</span>
                  <span className="text-xs text-gray-500">{entry.createdAt}</span>
                </div>
                <div className="text-xs text-gray-500">
                  {entry.actorNickname ?? entry.actorId ?? '—'} · {entry.entityType}/{entry.entityId}
                </div>
              </li>
            ))}
            {(!data || data.items.length === 0) && <p className="text-sm text-gray-500">{t('admin.audit.empty')}</p>}
          </ul>
          {data && data.totalCount > data.pageSize && (
            <div className="mt-3 flex justify-center gap-2 text-sm">
              <button className="rounded border px-2 py-1 disabled:opacity-40" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
                ←
              </button>
              <button
                className="rounded border px-2 py-1 disabled:opacity-40"
                disabled={page * data.pageSize >= data.totalCount}
                onClick={() => setPage((p) => p + 1)}
              >
                →
              </button>
            </div>
          )}
        </>
      )}
    </div>
  );
}

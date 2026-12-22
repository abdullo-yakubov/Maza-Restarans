import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import {
  useGetAdminVenuesQuery,
  useVerifyAdminVenueMutation,
  useUnverifyAdminVenueMutation,
  useAssignAdminVenueManagerMutation,
  useUpdateAdminVenueMutation,
  useDeleteAdminVenueMutation,
} from '../../features/admin/adminApi';

const VENUE_STATUSES = ['draft', 'published', 'blocked'];

export default function AdminVenuesPage() {
  const { t } = useTranslation();
  const [statusFilter, setStatusFilter] = useState('');
  const { data, isLoading } = useGetAdminVenuesQuery({ status: statusFilter || undefined });
  const [verify] = useVerifyAdminVenueMutation();
  const [unverify] = useUnverifyAdminVenueMutation();
  const [assignManager] = useAssignAdminVenueManagerMutation();
  const [updateVenue] = useUpdateAdminVenueMutation();
  const [deleteVenue] = useDeleteAdminVenueMutation();
  const [managerIdByVenue, setManagerIdByVenue] = useState<Record<string, string>>({});
  const [editingId, setEditingId] = useState<string | null>(null);
  const [editName, setEditName] = useState('');
  const [editStatus, setEditStatus] = useState('');

  const startEdit = (id: string, currentName: string, currentStatus: string) => {
    setEditingId(id);
    setEditName(currentName);
    setEditStatus(currentStatus);
  };

  const saveEdit = (id: string) => {
    if (editName.trim()) updateVenue({ id, name: editName.trim(), status: editStatus });
    setEditingId(null);
  };

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <div>
      <select
        className="mb-3 rounded border px-2 py-1.5 text-sm"
        value={statusFilter}
        onChange={(e) => setStatusFilter(e.target.value)}
      >
        <option value="">{t('admin.venues.allStatuses')}</option>
        {VENUE_STATUSES.map((s) => (
          <option key={s} value={s}>
            {s}
          </option>
        ))}
      </select>

      <table className="w-full text-left text-sm">
        <thead>
          <tr className="border-b text-xs text-gray-500">
            <th className="py-1">Name</th>
            <th>Status</th>
            <th>Verified</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {data?.items.map((v) => (
            <tr key={v.id} className="border-b align-top">
              <td className="py-1">
                {editingId === v.id ? (
                  <input
                    className="w-full rounded border px-1 py-0.5"
                    value={editName}
                    onChange={(e) => setEditName(e.target.value)}
                    onKeyDown={(e) => e.key === 'Enter' && saveEdit(v.id)}
                    autoFocus
                  />
                ) : (
                  v.name
                )}
              </td>
              <td>
                {editingId === v.id ? (
                  <select className="rounded border px-1 py-0.5" value={editStatus} onChange={(e) => setEditStatus(e.target.value)}>
                    {VENUE_STATUSES.map((s) => (
                      <option key={s} value={s}>
                        {s}
                      </option>
                    ))}
                  </select>
                ) : (
                  v.status
                )}
              </td>
              <td>{v.isVerified ? '✓' : '—'}</td>
              <td className="space-x-2 py-1 text-xs">
                <button className="text-purple-600" onClick={() => (v.isVerified ? unverify(v.id) : verify(v.id))}>
                  {v.isVerified ? t('admin.venues.unverify') : t('admin.venues.verify')}
                </button>
                {editingId === v.id ? (
                  <button className="text-green-600" onClick={() => saveEdit(v.id)}>
                    {t('admin.venues.save')}
                  </button>
                ) : (
                  <button className="text-blue-600" onClick={() => startEdit(v.id, v.name, v.status)}>
                    {t('admin.venues.edit')}
                  </button>
                )}
                <button
                  className="text-red-600"
                  onClick={() => window.confirm(t('admin.venues.deleteConfirm')) && deleteVenue(v.id)}
                >
                  {t('admin.venues.delete')}
                </button>
                <input
                  className="w-32 rounded border px-1 py-0.5"
                  placeholder={t('admin.venues.assignManager')}
                  value={managerIdByVenue[v.id] ?? ''}
                  onChange={(e) => setManagerIdByVenue((prev) => ({ ...prev, [v.id]: e.target.value }))}
                />
                <button
                  className="text-purple-600"
                  onClick={() => managerIdByVenue[v.id] && assignManager({ id: v.id, userId: managerIdByVenue[v.id] })}
                >
                  {t('admin.venues.assign')}
                </button>
              </td>
            </tr>
          ))}
          {(!data || data.items.length === 0) && (
            <tr>
              <td colSpan={4} className="py-3 text-center text-gray-500">
                —
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}

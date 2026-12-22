import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetAdminUsersQuery, useUpdateAdminUserMutation, useSetAdminUserExpertMutation } from '../../features/admin/adminApi';
import { ALL_ROLES } from '../../features/auth/useRoles';

const ASSIGNABLE_ROLES = ALL_ROLES.filter((r) => r !== 'User');

export default function AdminUsersPage() {
  const { t } = useTranslation();
  const [phone, setPhone] = useState('');
  const { data, isLoading } = useGetAdminUsersQuery({ phone: phone || undefined });
  const [updateUser] = useUpdateAdminUserMutation();
  const [setExpert] = useSetAdminUserExpertMutation();
  const [editingRolesId, setEditingRolesId] = useState<string | null>(null);
  const [draftRoles, setDraftRoles] = useState<string[]>([]);

  const startEditRoles = (id: string, currentRoles: string[]) => {
    setEditingRolesId(id);
    setDraftRoles(currentRoles);
  };

  const toggleDraftRole = (role: string) => {
    setDraftRoles((prev) => (prev.includes(role) ? prev.filter((r) => r !== role) : [...prev, role]));
  };

  const saveRoles = (id: string) => {
    updateUser({ id, roles: draftRoles.length > 0 ? draftRoles : ['User'] });
    setEditingRolesId(null);
  };

  return (
    <div>
      <input
        className="mb-3 w-full max-w-sm rounded border px-3 py-2 text-sm"
        placeholder={t('admin.users.search')}
        value={phone}
        onChange={(e) => setPhone(e.target.value)}
      />
      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <table className="w-full text-left text-sm">
          <thead>
            <tr className="border-b text-xs text-gray-500">
              <th className="py-1">Nickname</th>
              <th>Phone</th>
              <th>Roles</th>
              <th>Status</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {data?.items.map((u) => (
              <tr key={u.id} className="border-b align-top">
                <td className="py-1">{u.nickname}</td>
                <td>{u.phone}</td>
                <td className="max-w-xs py-1">
                  {editingRolesId === u.id ? (
                    <div className="flex flex-col gap-1">
                      <div className="flex flex-wrap gap-2">
                        {ASSIGNABLE_ROLES.map((role) => (
                          <label key={role} className="flex items-center gap-1 text-xs">
                            <input
                              type="checkbox"
                              checked={draftRoles.includes(role)}
                              onChange={() => toggleDraftRole(role)}
                            />
                            {role}
                          </label>
                        ))}
                      </div>
                      <div className="space-x-2">
                        <button className="text-green-600" onClick={() => saveRoles(u.id)}>
                          {t('admin.users.saveRoles')}
                        </button>
                        <button className="text-gray-500" onClick={() => setEditingRolesId(null)}>
                          {t('admin.users.cancel')}
                        </button>
                      </div>
                    </div>
                  ) : (
                    <button className="text-left text-blue-600" onClick={() => startEditRoles(u.id, u.roles)}>
                      {u.roles.length > 0 ? u.roles.join(', ') : '—'}
                    </button>
                  )}
                </td>
                <td>{u.status}</td>
                <td className="space-x-2 py-1 text-xs">
                  <button
                    className="text-purple-600"
                    onClick={() => setExpert({ id: u.id, isExpert: !u.isExpert })}
                  >
                    {u.isExpert ? t('admin.users.removeExpert') : t('admin.users.makeExpert')}
                  </button>
                  <button
                    className="text-red-600"
                    onClick={() => updateUser({ id: u.id, status: u.status === 'blocked' ? 'active' : 'blocked' })}
                  >
                    {u.status === 'blocked' ? t('admin.users.unblock') : t('admin.users.block')}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

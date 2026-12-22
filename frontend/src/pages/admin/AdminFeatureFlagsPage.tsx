import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetFeatureFlagsQuery, useUpsertFeatureFlagMutation, useDeleteFeatureFlagMutation, type UpsertFeatureFlagPayload } from '../../features/admin/adminApi';

const EMPTY: UpsertFeatureFlagPayload = { key: '', isEnabled: false, description: '' };

export default function AdminFeatureFlagsPage() {
  const { t } = useTranslation();
  const { data, isLoading } = useGetFeatureFlagsQuery();
  const [upsert] = useUpsertFeatureFlagMutation();
  const [remove] = useDeleteFeatureFlagMutation();
  const [form, setForm] = useState<UpsertFeatureFlagPayload>(EMPTY);

  const submit = async () => {
    if (!form.key.trim()) return;
    await upsert(form).unwrap();
    setForm(EMPTY);
  };

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2 rounded border p-3">
        <input className="w-48 rounded border px-2 py-1 text-sm" placeholder={t('admin.flags.key')} value={form.key} onChange={(e) => setForm({ ...form, key: e.target.value })} />
        <input className="flex-1 rounded border px-2 py-1 text-sm" placeholder={t('admin.flags.description')} value={form.description ?? ''} onChange={(e) => setForm({ ...form, description: e.target.value })} />
        <label className="flex items-center gap-1 text-sm">
          <input type="checkbox" checked={form.isEnabled} onChange={(e) => setForm({ ...form, isEnabled: e.target.checked })} />
          {t('admin.flags.enabled')}
        </label>
        <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white" onClick={submit}>
          {t('admin.flags.save')}
        </button>
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-1">
          {data?.map((f) => (
            <li key={f.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {f.key} {f.description && `· ${f.description}`}
              </span>
              <div className="flex items-center gap-2">
                <label className="flex items-center gap-1 text-xs">
                  <input
                    type="checkbox"
                    checked={f.isEnabled}
                    onChange={(e) => upsert({ key: f.key, isEnabled: e.target.checked, description: f.description })}
                  />
                  {t('admin.flags.enabled')}
                </label>
                <button className="text-red-600" onClick={() => remove(f.id)}>
                  {t('admin.dictionaries.delete')}
                </button>
              </div>
            </li>
          ))}
          {(!data || data.length === 0) && <p className="text-sm text-gray-500">{t('admin.flags.empty')}</p>}
        </ul>
      )}
    </div>
  );
}

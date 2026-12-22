import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetTranslationsQuery, useUpsertTranslationMutation, useDeleteTranslationMutation, type UpsertTranslationPayload } from '../../features/admin/adminApi';

const EMPTY: UpsertTranslationPayload = { entityType: '', entityId: '', field: '', locale: 'ru', value: '' };

export default function AdminTranslationsPage() {
  const { t } = useTranslation();
  const [filterType, setFilterType] = useState('');
  const [filterId, setFilterId] = useState('');
  const { data, isLoading } = useGetTranslationsQuery({ entityType: filterType || undefined, entityId: filterId || undefined });
  const [upsert] = useUpsertTranslationMutation();
  const [remove] = useDeleteTranslationMutation();
  const [form, setForm] = useState<UpsertTranslationPayload>(EMPTY);

  const submit = async () => {
    if (!form.entityType.trim() || !form.entityId.trim() || !form.field.trim()) return;
    await upsert(form).unwrap();
    setForm(EMPTY);
  };

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2">
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.entityType')} value={filterType} onChange={(e) => setFilterType(e.target.value)} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.entityId')} value={filterId} onChange={(e) => setFilterId(e.target.value)} />
      </div>

      <div className="mb-3 flex flex-wrap gap-2 rounded border p-3">
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.entityType')} value={form.entityType} onChange={(e) => setForm({ ...form, entityType: e.target.value })} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.entityId')} value={form.entityId} onChange={(e) => setForm({ ...form, entityId: e.target.value })} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.field')} value={form.field} onChange={(e) => setForm({ ...form, field: e.target.value })} />
        <select className="rounded border px-2 py-1 text-sm" value={form.locale} onChange={(e) => setForm({ ...form, locale: e.target.value })}>
          <option value="ru">ru</option>
          <option value="tj">tj</option>
          <option value="en">en</option>
        </select>
        <textarea className="w-full rounded border px-2 py-1 text-sm" placeholder={t('admin.translations.value')} value={form.value} onChange={(e) => setForm({ ...form, value: e.target.value })} />
        <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white" onClick={submit}>
          {t('admin.translations.save')}
        </button>
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-1">
          {data?.map((tr) => (
            <li key={tr.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {tr.entityType}/{tr.entityId}.{tr.field} [{tr.locale}]: {tr.value}
              </span>
              <button className="text-red-600" onClick={() => remove(tr.id)}>
                {t('admin.dictionaries.delete')}
              </button>
            </li>
          ))}
          {(!data || data.length === 0) && <p className="text-sm text-gray-500">{t('admin.translations.empty')}</p>}
        </ul>
      )}
    </div>
  );
}

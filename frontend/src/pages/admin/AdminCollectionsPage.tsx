import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetCollectionsQuery, useCreateCollectionMutation, useDeleteCollectionMutation } from '../../features/admin/adminApi';

const EMPTY = { nameRu: '', nameTj: '', nameEn: '', type: 'editorial', isPublished: false };

export default function AdminCollectionsPage() {
  const { t } = useTranslation();
  const { data, isLoading } = useGetCollectionsQuery();
  const [createCollection] = useCreateCollectionMutation();
  const [deleteCollection] = useDeleteCollectionMutation();
  const [form, setForm] = useState(EMPTY);

  const submit = async () => {
    if (!form.nameRu.trim()) return;
    await createCollection(form).unwrap();
    setForm(EMPTY);
  };

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2">
        <input className="w-40 rounded border px-2 py-1 text-sm" placeholder="ru" value={form.nameRu} onChange={(e) => setForm({ ...form, nameRu: e.target.value })} />
        <input className="w-40 rounded border px-2 py-1 text-sm" placeholder="tj" value={form.nameTj} onChange={(e) => setForm({ ...form, nameTj: e.target.value })} />
        <input className="w-40 rounded border px-2 py-1 text-sm" placeholder="en" value={form.nameEn} onChange={(e) => setForm({ ...form, nameEn: e.target.value })} />
        <select className="rounded border px-2 py-1 text-sm" value={form.type} onChange={(e) => setForm({ ...form, type: e.target.value })}>
          <option value="editorial">editorial</option>
          <option value="seasonal">seasonal</option>
        </select>
        <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white" onClick={submit}>
          {t('admin.collections.add')}
        </button>
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-1">
          {data?.map((c) => (
            <li key={c.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {c.nameRu} · {c.type} {c.isPublished && `· ${t('admin.collections.published')}`} · {c.venueIds.length} venues
              </span>
              <button className="text-red-600" onClick={() => deleteCollection(c.id)}>
                {t('admin.dictionaries.delete')}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import {
  dictionaryTypes,
  useGetDictionaryQuery,
  useCreateDictionaryItemMutation,
  useDeleteDictionaryItemMutation,
  type DictionaryType,
} from '../../features/admin/adminApi';

const EMPTY = { code: '', nameRu: '', nameTj: '', nameEn: '', extra: '' };

export default function AdminDictionariesPage() {
  const { t } = useTranslation();
  const [type, setType] = useState<DictionaryType>('cuisines');
  const { data, isLoading } = useGetDictionaryQuery(type);
  const [createItem] = useCreateDictionaryItemMutation();
  const [deleteItem] = useDeleteDictionaryItemMutation();
  const [form, setForm] = useState(EMPTY);

  const submit = async () => {
    if (!form.nameRu.trim()) return;
    await createItem({ type, body: form }).unwrap();
    setForm(EMPTY);
  };

  return (
    <div>
      <div className="mb-3 flex gap-1">
        {dictionaryTypes.map((dt) => (
          <button
            key={dt}
            onClick={() => setType(dt)}
            className={`rounded px-2 py-1 text-xs ${dt === type ? 'bg-purple-600 text-white' : 'bg-gray-100'}`}
          >
            {dt}
          </button>
        ))}
      </div>

      <div className="mb-3 flex flex-wrap gap-2">
        <input className="w-24 rounded border px-2 py-1 text-sm" placeholder="code" value={form.code} onChange={(e) => setForm({ ...form, code: e.target.value })} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder="ru" value={form.nameRu} onChange={(e) => setForm({ ...form, nameRu: e.target.value })} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder="tj" value={form.nameTj} onChange={(e) => setForm({ ...form, nameTj: e.target.value })} />
        <input className="w-32 rounded border px-2 py-1 text-sm" placeholder="en" value={form.nameEn} onChange={(e) => setForm({ ...form, nameEn: e.target.value })} />
        <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white" onClick={submit}>
          {t('admin.dictionaries.add')}
        </button>
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-1">
          {data?.map((item) => (
            <li key={item.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {item.code} — {item.nameRu} / {item.nameTj} / {item.nameEn}
              </span>
              <button
                className="text-red-600"
                onClick={() => deleteItem({ type, id: item.id })}
              >
                {t('admin.dictionaries.delete')}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useGetBannersQuery, useCreateBannerMutation, useDeleteBannerMutation } from '../../features/admin/adminApi';

const EMPTY = { imageUrl: '', link: '', placement: 'home_top', isActive: true, startsAt: null, endsAt: null };

export default function AdminBannersPage() {
  const { t } = useTranslation();
  const { data, isLoading } = useGetBannersQuery();
  const [createBanner] = useCreateBannerMutation();
  const [deleteBanner] = useDeleteBannerMutation();
  const [form, setForm] = useState(EMPTY);

  const submit = async () => {
    if (!form.imageUrl.trim()) return;
    await createBanner(form).unwrap();
    setForm(EMPTY);
  };

  return (
    <div>
      <div className="mb-3 flex flex-wrap gap-2">
        <input
          className="w-64 rounded border px-2 py-1 text-sm"
          placeholder="image URL"
          value={form.imageUrl}
          onChange={(e) => setForm({ ...form, imageUrl: e.target.value })}
        />
        <input
          className="w-40 rounded border px-2 py-1 text-sm"
          placeholder="placement"
          value={form.placement}
          onChange={(e) => setForm({ ...form, placement: e.target.value })}
        />
        <button className="rounded bg-purple-600 px-3 py-1 text-sm text-white" onClick={submit}>
          {t('admin.banners.add')}
        </button>
      </div>

      {isLoading ? (
        <div>{t('common.loading')}</div>
      ) : (
        <ul className="space-y-1">
          {data?.map((b) => (
            <li key={b.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {b.placement} {b.isActive && `· ${t('admin.banners.active')}`}
              </span>
              <button className="text-red-600" onClick={() => deleteBanner(b.id)}>
                {t('admin.dictionaries.delete')}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetManageVenueQuery, useUpdateManageVenueMutation, type UpdateVenueProfilePayload } from '../../features/manage/manageApi';

export default function ManageProfilePage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: venue, isLoading } = useGetManageVenueQuery(venueId);
  const [updateVenue, { isLoading: isSaving }] = useUpdateManageVenueMutation();

  const [form, setForm] = useState<UpdateVenueProfilePayload | null>(null);
  const [syncedVenue, setSyncedVenue] = useState(venue);

  // Seed the editable form once `venue` first resolves (or changes identity), without a
  // render+effect+render round trip — see https://react.dev/learn/you-might-not-need-an-effect
  if (venue !== syncedVenue) {
    setSyncedVenue(venue);
    if (venue) {
      const { id: _id, isVerified: _isVerified, ...rest } = venue;
      setForm(rest);
    }
  }

  if (isLoading || !form) return <div>{t('common.loading')}</div>;

  const save = async () => {
    await updateVenue({ id: venueId, body: form }).unwrap();
  };

  return (
    <div className="space-y-3">
      <div>
        <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.name')}</label>
        <input className="w-full rounded border px-3 py-2" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
      </div>
      <div>
        <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.description')}</label>
        <textarea
          className="w-full rounded border px-3 py-2"
          rows={3}
          value={form.description ?? ''}
          onChange={(e) => setForm({ ...form, description: e.target.value })}
        />
      </div>
      <div>
        <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.address')}</label>
        <input
          className="w-full rounded border px-3 py-2"
          value={form.address ?? ''}
          onChange={(e) => setForm({ ...form, address: e.target.value })}
        />
      </div>
      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.phone')}</label>
          <input className="w-full rounded border px-3 py-2" value={form.phone ?? ''} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
        </div>
        <div>
          <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.avgCheck')}</label>
          <input
            type="number"
            className="w-full rounded border px-3 py-2"
            value={form.avgCheck ?? ''}
            onChange={(e) => setForm({ ...form, avgCheck: e.target.value ? Number(e.target.value) : null })}
          />
        </div>
      </div>
      <div className="grid grid-cols-2 gap-3">
        <div>
          <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.capacity')}</label>
          <input
            type="number"
            className="w-full rounded border px-3 py-2"
            value={form.capacity ?? ''}
            onChange={(e) => setForm({ ...form, capacity: e.target.value ? Number(e.target.value) : null })}
          />
        </div>
        <div>
          <label className="mb-1 block text-sm text-gray-600">{t('manage.profile.status')}</label>
          <select className="w-full rounded border px-3 py-2" value={form.status} onChange={(e) => setForm({ ...form, status: e.target.value })}>
            <option value="draft">draft</option>
            <option value="published">published</option>
          </select>
        </div>
      </div>
      <div className="flex gap-4">
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={form.isHalal} onChange={(e) => setForm({ ...form, isHalal: e.target.checked })} />
          {t('manage.profile.isHalal')}
        </label>
        <label className="flex items-center gap-2 text-sm">
          <input type="checkbox" checked={form.hasAlcohol} onChange={(e) => setForm({ ...form, hasAlcohol: e.target.checked })} />
          {t('manage.profile.hasAlcohol')}
        </label>
      </div>
      <button className="rounded bg-purple-600 px-4 py-2 text-white disabled:opacity-50" disabled={isSaving} onClick={save}>
        {t('profile.save')}
      </button>
    </div>
  );
}

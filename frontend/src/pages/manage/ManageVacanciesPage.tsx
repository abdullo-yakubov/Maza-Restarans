import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useGetManageVacanciesQuery,
  useCreateManageVacancyMutation,
  useDeleteManageVacancyMutation,
  type UpsertVacancyPayload,
} from '../../features/manage/manageApi';

const EMPTY: UpsertVacancyPayload = { position: '', description: '', salary: '', contact: '', status: 'open' };

export default function ManageVacanciesPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: vacancies, isLoading } = useGetManageVacanciesQuery(venueId);
  const [createVacancy, { isLoading: isCreating }] = useCreateManageVacancyMutation();
  const [deleteVacancy] = useDeleteManageVacancyMutation();
  const [form, setForm] = useState<UpsertVacancyPayload>(EMPTY);

  const submit = async () => {
    if (!form.position.trim()) return;
    await createVacancy({ id: venueId, body: form }).unwrap();
    setForm(EMPTY);
  };

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <div>
      <div className="mb-4 space-y-2 rounded border p-3">
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.vacancies.position')}
          value={form.position}
          onChange={(e) => setForm({ ...form, position: e.target.value })}
        />
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.vacancies.salary')}
          value={form.salary ?? ''}
          onChange={(e) => setForm({ ...form, salary: e.target.value })}
        />
        <input
          className="w-full rounded border px-2 py-1 text-sm"
          placeholder={t('manage.vacancies.contact')}
          value={form.contact ?? ''}
          onChange={(e) => setForm({ ...form, contact: e.target.value })}
        />
        <button className="rounded bg-purple-600 px-3 py-1.5 text-sm text-white disabled:opacity-50" disabled={isCreating} onClick={submit}>
          {t('manage.vacancies.add')}
        </button>
      </div>
      <ul className="space-y-2">
        {vacancies?.map((v) => (
          <li key={v.id} className="flex items-center justify-between rounded border p-2 text-sm">
            <div>
              <div className="font-medium">{v.position}</div>
              <div className="text-xs text-gray-500">
                {v.salary} · {v.status}
              </div>
            </div>
            <button className="text-xs text-red-600" onClick={() => deleteVacancy({ id: venueId, vacancyId: v.id })}>
              {t('manage.media.delete')}
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}

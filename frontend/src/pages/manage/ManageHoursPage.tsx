import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useUpdateManageHoursMutation, type HoursUpsert } from '../../features/manage/manageApi';

const WEEKDAYS = [
  { value: 0, label: 'Вс' },
  { value: 1, label: 'Пн' },
  { value: 2, label: 'Вт' },
  { value: 3, label: 'Ср' },
  { value: 4, label: 'Чт' },
  { value: 5, label: 'Пт' },
  { value: 6, label: 'Сб' },
];

function defaultHours(): HoursUpsert[] {
  return WEEKDAYS.map((w) => ({ weekday: w.value, openTime: '09:00', closeTime: '22:00', isRamadan: false }));
}

export default function ManageHoursPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const [hours, setHours] = useState<HoursUpsert[]>(defaultHours());
  const [updateHours, { isLoading: isSaving, isSuccess }] = useUpdateManageHoursMutation();

  const update = (weekday: number, patch: Partial<HoursUpsert>) => {
    setHours((prev) => prev.map((h) => (h.weekday === weekday ? { ...h, ...patch } : h)));
  };

  const save = () => updateHours({ id: venueId, hours });

  return (
    <div className="space-y-2">
      {hours.map((h) => (
        <div key={h.weekday} className="flex items-center gap-2">
          <span className="w-8 text-sm">{WEEKDAYS[h.weekday].label}</span>
          <input type="time" className="rounded border px-2 py-1" value={h.openTime} onChange={(e) => update(h.weekday, { openTime: e.target.value })} />
          <span>—</span>
          <input type="time" className="rounded border px-2 py-1" value={h.closeTime} onChange={(e) => update(h.weekday, { closeTime: e.target.value })} />
          <label className="flex items-center gap-1 text-xs text-gray-600">
            <input type="checkbox" checked={h.isRamadan} onChange={(e) => update(h.weekday, { isRamadan: e.target.checked })} />
            {t('manage.hours.ramadan')}
          </label>
        </div>
      ))}
      <button className="rounded bg-purple-600 px-4 py-2 text-white disabled:opacity-50" disabled={isSaving} onClick={save}>
        {t('profile.save')}
      </button>
      {isSuccess && <span className="ml-2 text-sm text-green-600">{t('manage.saved')}</span>}
    </div>
  );
}

import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetManageBookingsQuery, useUpdateManageBookingStatusMutation } from '../../features/manage/manageApi';

export default function ManageBookingsPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: bookings, isLoading } = useGetManageBookingsQuery({ id: venueId });
  const [updateStatus] = useUpdateManageBookingStatusMutation();

  if (isLoading) return <div>{t('common.loading')}</div>;

  return (
    <ul className="space-y-2">
      {bookings?.map((b) => (
        <li key={b.id} className="rounded border p-2 text-sm">
          <div className="flex items-center justify-between">
            <span className="font-medium">{b.userNickname}</span>
            <span>{b.status}</span>
          </div>
          <div className="text-xs text-gray-500">
            {b.date} {b.time} · {t('manage.bookings.guests')}: {b.guests}
            {b.note && <> · {b.note}</>}
          </div>
          <div className="mt-1 flex gap-1">
            {['confirmed', 'cancelled', 'completed', 'no_show'].map((status) => (
              <button
                key={status}
                className="rounded border px-2 py-0.5 text-xs disabled:opacity-40"
                disabled={b.status === status}
                onClick={() => updateStatus({ id: venueId, bookingId: b.id, status })}
              >
                {t(`manage.bookings.status.${status}`)}
              </button>
            ))}
          </div>
        </li>
      ))}
      {(!bookings || bookings.length === 0) && <p className="text-sm text-gray-500">{t('manage.bookings.empty')}</p>}
    </ul>
  );
}

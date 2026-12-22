import { useState } from 'react';
import { useParams } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import {
  useGetManageBanquetRequestsQuery,
  useUpdateManageBanquetRequestStatusMutation,
  useGetManageAvailabilityBlocksQuery,
  useCreateManageAvailabilityBlockMutation,
  useDeleteManageAvailabilityBlockMutation,
  type CreateAvailabilityBlockPayload,
} from '../../features/manage/manageApi';

const EMPTY_BLOCK: CreateAvailabilityBlockPayload = { blockedDate: '', fromTime: '', toTime: '', reason: '' };

export default function ManageBanquetsPage() {
  const { venueId = '' } = useParams<{ venueId: string }>();
  const { t } = useTranslation();
  const { data: requests, isLoading } = useGetManageBanquetRequestsQuery({ id: venueId });
  const [updateStatus] = useUpdateManageBanquetRequestStatusMutation();
  const { data: blocks } = useGetManageAvailabilityBlocksQuery(venueId);
  const [createBlock, { isLoading: isCreatingBlock }] = useCreateManageAvailabilityBlockMutation();
  const [deleteBlock] = useDeleteManageAvailabilityBlockMutation();
  const [blockForm, setBlockForm] = useState<CreateAvailabilityBlockPayload>(EMPTY_BLOCK);

  const submitBlock = async () => {
    if (!blockForm.blockedDate) return;
    await createBlock({ id: venueId, body: blockForm }).unwrap();
    setBlockForm(EMPTY_BLOCK);
  };

  return (
    <div className="space-y-6">
      <section>
        <h2 className="mb-2 text-sm font-semibold">{t('manage.banquets.requestsTitle')}</h2>
        {isLoading ? (
          <div>{t('common.loading')}</div>
        ) : (
          <ul className="space-y-2">
            {requests?.map((r) => (
              <li key={r.id} className="rounded border p-2 text-sm">
                <div className="flex items-center justify-between">
                  <span className="font-medium">{r.userNickname}</span>
                  <span>{r.status}</span>
                </div>
                <div className="text-xs text-gray-500">
                  {r.occasion} · {r.eventDate} · {t('manage.bookings.guests')}: {r.guests}
                  {r.budget != null && <> · {r.budget}</>}
                </div>
                <div className="mt-1 flex gap-1">
                  {['confirmed', 'cancelled', 'completed'].map((status) => (
                    <button
                      key={status}
                      className="rounded border px-2 py-0.5 text-xs disabled:opacity-40"
                      disabled={r.status === status}
                      onClick={() => updateStatus({ id: venueId, requestId: r.id, status })}
                    >
                      {t(`manage.bookings.status.${status}`)}
                    </button>
                  ))}
                </div>
              </li>
            ))}
            {(!requests || requests.length === 0) && <p className="text-sm text-gray-500">{t('manage.banquets.empty')}</p>}
          </ul>
        )}
      </section>

      <section>
        <h2 className="mb-2 text-sm font-semibold">{t('manage.banquets.blocksTitle')}</h2>
        <div className="mb-3 space-y-2 rounded border p-3">
          <input
            type="date"
            className="w-full rounded border px-2 py-1 text-sm"
            value={blockForm.blockedDate}
            onChange={(e) => setBlockForm({ ...blockForm, blockedDate: e.target.value })}
          />
          <div className="flex gap-2">
            <input
              type="time"
              className="w-full rounded border px-2 py-1 text-sm"
              value={blockForm.fromTime ?? ''}
              onChange={(e) => setBlockForm({ ...blockForm, fromTime: e.target.value })}
            />
            <input
              type="time"
              className="w-full rounded border px-2 py-1 text-sm"
              value={blockForm.toTime ?? ''}
              onChange={(e) => setBlockForm({ ...blockForm, toTime: e.target.value })}
            />
          </div>
          <input
            className="w-full rounded border px-2 py-1 text-sm"
            placeholder={t('manage.banquets.reason')}
            value={blockForm.reason ?? ''}
            onChange={(e) => setBlockForm({ ...blockForm, reason: e.target.value })}
          />
          <button className="rounded bg-purple-600 px-3 py-1.5 text-sm text-white disabled:opacity-50" disabled={isCreatingBlock} onClick={submitBlock}>
            {t('manage.banquets.addBlock')}
          </button>
        </div>
        <ul className="space-y-2">
          {blocks?.map((b) => (
            <li key={b.id} className="flex items-center justify-between rounded border p-2 text-sm">
              <span>
                {b.blockedDate} {b.fromTime ?? ''}–{b.toTime ?? ''} {b.reason && `· ${b.reason}`}
              </span>
              <button className="text-xs text-red-600" onClick={() => deleteBlock({ id: venueId, blockId: b.id })}>
                {t('manage.media.delete')}
              </button>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}

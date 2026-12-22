import { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { useGetVenueByIdQuery, useGetVenueAvailabilityQuery } from '../features/catalog/venuesApi';
import { useCreateBookingMutation, useCreateBanquetRequestMutation } from '../features/bookings/bookingsApi';
import BanquetCalculator from '../features/bookings/components/BanquetCalculator';

const OCCASIONS = ['toy', 'wedding', 'jubilee', 'poman', 'other'];
const NEEDS = ['stage', 'musicians', 'tamada', 'decor'];

export default function BookingPage() {
  const { id = '' } = useParams<{ id: string }>();
  const { t } = useTranslation();
  const navigate = useNavigate();

  const { data: venue, isLoading } = useGetVenueByIdQuery(id);
  const [tab, setTab] = useState<'table' | 'banquet'>('table');

  const [createBooking, { isLoading: isBookingSubmitting }] = useCreateBookingMutation();
  const [createBanquetRequest, { isLoading: isBanquetSubmitting }] = useCreateBanquetRequestMutation();

  const [date, setDate] = useState('');
  const [time, setTime] = useState('');
  const [guests, setGuests] = useState(2);
  const [note, setNote] = useState('');
  const { data: availability, isFetching: isLoadingSlots } = useGetVenueAvailabilityQuery({ id, date }, { skip: !date });
  const [requestPrepayment, setRequestPrepayment] = useState(false);
  const [prepaymentAmount, setPrepaymentAmount] = useState(0);
  const [bookingMessage, setBookingMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [occasion, setOccasion] = useState('toy');
  const [banquetGuests, setBanquetGuests] = useState(20);
  const [eventDate, setEventDate] = useState('');
  const [budget, setBudget] = useState<number | undefined>(undefined);
  const [needs, setNeeds] = useState<string[]>([]);
  const [banquetMessage, setBanquetMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  if (isLoading || !venue) {
    return <div className="p-6">{t('common.loading')}</div>;
  }

  const toggleNeed = (need: string) => {
    setNeeds((prev) => (prev.includes(need) ? prev.filter((n) => n !== need) : [...prev, need]));
  };

  const submitBooking = async () => {
    setBookingMessage(null);
    try {
      const result = await createBooking({
        venueId: venue.id,
        date,
        time,
        guests,
        note: note || undefined,
        requestPrepayment,
        prepaymentAmount: requestPrepayment ? prepaymentAmount : undefined,
      }).unwrap();
      setBookingMessage({ type: 'success', text: `${t('booking.table.success')} (${result.status})` });
    } catch {
      setBookingMessage({ type: 'error', text: t('booking.table.error') });
    }
  };

  const submitBanquet = async () => {
    setBanquetMessage(null);
    try {
      await createBanquetRequest({
        venueId: venue.id,
        occasion,
        guests: banquetGuests,
        date: eventDate,
        budget,
        needs,
      }).unwrap();
      setBanquetMessage({ type: 'success', text: t('booking.banquet.success') });
    } catch {
      setBanquetMessage({ type: 'error', text: t('booking.banquet.error') });
    }
  };

  return (
    <div className="mx-auto max-w-md p-4">
      <button onClick={() => navigate(`/venue/${venue.id}`)} className="mb-3 text-sm text-gray-500">
        ← {venue.name}
      </button>
      <h1 className="mb-4 text-xl font-semibold">{t('booking.pageTitle')}</h1>

      <div className="mb-4 flex gap-2">
        <button
          onClick={() => setTab('table')}
          className={`flex-1 rounded border py-2 text-sm ${tab === 'table' ? 'border-purple-500 bg-purple-50 font-medium' : ''}`}
        >
          {t('booking.tabTable')}
        </button>
        <button
          onClick={() => setTab('banquet')}
          className={`flex-1 rounded border py-2 text-sm ${tab === 'banquet' ? 'border-purple-500 bg-purple-50 font-medium' : ''}`}
        >
          {t('booking.tabBanquet')}
        </button>
      </div>

      {tab === 'table' ? (
        <div className="space-y-3">
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.table.date')}</label>
            <input
              type="date"
              className="w-full rounded border px-3 py-2"
              value={date}
              onChange={(e) => {
                setDate(e.target.value);
                setTime('');
              }}
            />
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.table.time')}</label>
            {!date ? (
              <p className="text-sm text-gray-500">{t('booking.table.selectDateFirst')}</p>
            ) : isLoadingSlots ? (
              <p className="text-sm text-gray-500">{t('booking.table.loadingSlots')}</p>
            ) : !availability || availability.slots.length === 0 ? (
              <p className="text-sm text-gray-500">{t('booking.table.noSlots')}</p>
            ) : (
              <div className="grid grid-cols-4 gap-2">
                {availability.slots.map((slot) => (
                  <button
                    key={slot.time}
                    type="button"
                    disabled={!slot.available}
                    onClick={() => setTime(slot.time)}
                    className={`rounded border py-1.5 text-sm disabled:cursor-not-allowed disabled:opacity-40 ${
                      time === slot.time ? 'border-purple-600 bg-purple-600 text-white' : ''
                    }`}
                  >
                    {slot.time.slice(0, 5)}
                  </button>
                ))}
              </div>
            )}
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.table.guests')}</label>
            <input
              type="number"
              min={1}
              className="w-full rounded border px-3 py-2"
              value={guests}
              onChange={(e) => setGuests(Number(e.target.value))}
            />
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.table.note')}</label>
            <textarea className="w-full rounded border px-3 py-2" rows={2} value={note} onChange={(e) => setNote(e.target.value)} />
          </div>
          <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" checked={requestPrepayment} onChange={(e) => setRequestPrepayment(e.target.checked)} />
            {t('booking.table.requestPrepayment')}
          </label>
          {requestPrepayment && (
            <div>
              <label className="mb-1 block text-sm text-gray-600">{t('booking.table.prepaymentAmount')}</label>
              <input
                type="number"
                min={1}
                className="w-full rounded border px-3 py-2"
                value={prepaymentAmount}
                onChange={(e) => setPrepaymentAmount(Number(e.target.value))}
              />
            </div>
          )}

          {bookingMessage && (
            <p className={`text-sm ${bookingMessage.type === 'success' ? 'text-green-600' : 'text-red-600'}`}>{bookingMessage.text}</p>
          )}

          <button
            onClick={submitBooking}
            disabled={!date || !time || guests < 1 || isBookingSubmitting}
            className="w-full rounded bg-purple-600 py-2 text-white disabled:opacity-50"
          >
            {isBookingSubmitting ? t('booking.table.submitting') : t('booking.table.submit')}
          </button>
        </div>
      ) : (
        <div className="space-y-3">
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.banquet.occasion')}</label>
            <select className="w-full rounded border px-3 py-2" value={occasion} onChange={(e) => setOccasion(e.target.value)}>
              {OCCASIONS.map((o) => (
                <option key={o} value={o}>
                  {t(`booking.banquet.occasions.${o}`)}
                </option>
              ))}
            </select>
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.banquet.guests')}</label>
            <input
              type="number"
              min={1}
              className="w-full rounded border px-3 py-2"
              value={banquetGuests}
              onChange={(e) => setBanquetGuests(Number(e.target.value))}
            />
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.banquet.date')}</label>
            <input type="date" className="w-full rounded border px-3 py-2" value={eventDate} onChange={(e) => setEventDate(e.target.value)} />
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.banquet.budget')}</label>
            <input
              type="number"
              min={0}
              className="w-full rounded border px-3 py-2"
              value={budget ?? ''}
              onChange={(e) => setBudget(e.target.value ? Number(e.target.value) : undefined)}
            />
          </div>
          <div>
            <label className="mb-1 block text-sm text-gray-600">{t('booking.banquet.needs')}</label>
            <div className="flex flex-wrap gap-3">
              {NEEDS.map((need) => (
                <label key={need} className="flex items-center gap-1 text-sm">
                  <input type="checkbox" checked={needs.includes(need)} onChange={() => toggleNeed(need)} />
                  {t(`booking.banquet.needsOptions.${need}`)}
                </label>
              ))}
            </div>
          </div>

          <BanquetCalculator guests={banquetGuests} budget={budget} avgCheck={venue.avgCheck} />

          {banquetMessage && (
            <p className={`text-sm ${banquetMessage.type === 'success' ? 'text-green-600' : 'text-red-600'}`}>{banquetMessage.text}</p>
          )}

          <button
            onClick={submitBanquet}
            disabled={!eventDate || banquetGuests < 1 || isBanquetSubmitting}
            className="w-full rounded bg-purple-600 py-2 text-white disabled:opacity-50"
          >
            {isBanquetSubmitting ? t('booking.banquet.submitting') : t('booking.banquet.submit')}
          </button>
        </div>
      )}
    </div>
  );
}

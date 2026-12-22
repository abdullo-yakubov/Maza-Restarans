import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { motion, AnimatePresence } from 'framer-motion';
import { useGetVenueAvailabilityQuery } from '../../catalog/venuesApi';
import { useCreateBookingMutation, useCreateBanquetRequestMutation } from '../bookingsApi';
import { useGetMyLoyaltyAccountQuery } from '../../loyalty/loyaltyApi';
import { Button } from '../../../shared/ui/button';
import BanquetCalculator from './BanquetCalculator';

const MAX_POINTS_PER_BOOKING = 500;

const OCCASIONS = ['toy', 'wedding', 'jubilee', 'poman', 'other'];
const NEEDS = ['stage', 'musicians', 'tamada', 'decor'];

export default function BookingSheet({
  venueId,
  avgCheck,
  defaultGuests,
  showBanquetTab,
  onClose,
}: {
  venueId: string;
  avgCheck: number | null;
  defaultGuests?: number;
  showBanquetTab: boolean;
  onClose: () => void;
}) {
  const { t } = useTranslation();
  const [tab, setTab] = useState<'table' | 'banquet'>('table');
  const [step, setStep] = useState<'form' | 'confirmed'>('form');

  const [createBooking, { isLoading: isBookingSubmitting }] = useCreateBookingMutation();
  const [createBanquetRequest, { isLoading: isBanquetSubmitting }] = useCreateBanquetRequestMutation();

  const [date, setDate] = useState('');
  const [time, setTime] = useState('');
  const [guests, setGuests] = useState(2);
  const { data: availability, isFetching: isLoadingSlots } = useGetVenueAvailabilityQuery({ id: venueId, date }, { skip: !date });
  const [error, setError] = useState<string | null>(null);
  const { data: loyaltyAccount } = useGetMyLoyaltyAccountQuery();
  const [pointsToRedeem, setPointsToRedeem] = useState(0);
  const maxRedeemable = Math.min(loyaltyAccount?.pointsBalance ?? 0, MAX_POINTS_PER_BOOKING);

  const [occasion, setOccasion] = useState('toy');
  const [banquetGuests, setBanquetGuests] = useState(defaultGuests ?? 20);
  const [eventDate, setEventDate] = useState('');
  const [budget, setBudget] = useState<number | undefined>(undefined);
  const [needs, setNeeds] = useState<string[]>([]);

  const toggleNeed = (need: string) => setNeeds((prev) => (prev.includes(need) ? prev.filter((n) => n !== need) : [...prev, need]));

  const submitBooking = async () => {
    setError(null);
    try {
      await createBooking({ venueId, date, time, guests, pointsToRedeem: pointsToRedeem > 0 ? pointsToRedeem : undefined }).unwrap();
      setStep('confirmed');
    } catch {
      setError(t('booking.table.error'));
    }
  };

  const submitBanquet = async () => {
    setError(null);
    try {
      await createBanquetRequest({ venueId, occasion, guests: banquetGuests, date: eventDate, budget, needs }).unwrap();
      setStep('confirmed');
    } catch {
      setError(t('booking.banquet.error'));
    }
  };

  return (
    <AnimatePresence>
      <div className="fixed inset-0 z-50 flex items-end justify-center sm:items-center">
        <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} exit={{ opacity: 0 }} onClick={onClose} className="absolute inset-0 bg-lapis-900/55" />

        <motion.div
          initial={{ y: '100%' }}
          animate={{ y: 0 }}
          exit={{ y: '100%' }}
          transition={{ type: 'spring', damping: 28, stiffness: 240 }}
          drag="y"
          dragConstraints={{ top: 0, bottom: 240 }}
          dragElastic={{ top: 0.05, bottom: 0.5 }}
          onDragEnd={(_, info) => {
            if (info.offset.y > 120) onClose();
          }}
          className="relative max-h-[88vh] w-full max-w-md overflow-y-auto rounded-t-3xl bg-[var(--color-surface)] p-4 shadow-warm-lg sm:rounded-3xl"
        >
          <div className="mx-auto -mt-1 mb-3 h-1.5 w-12 rounded-full bg-lapis-100 dark:bg-lapis-900/50 sm:hidden" />

          <div className="mb-3 flex items-center justify-between">
            <h2 className="font-display text-lg font-semibold">{t('booking.pageTitle')}</h2>
            <button type="button" onClick={onClose} aria-label="Close" className="text-[var(--color-text-muted)]">
              ✕
            </button>
          </div>

          {step === 'confirmed' ? (
            <div className="space-y-3 py-4 text-center">
              <p className="text-2xl">✅</p>
              <p className="text-sm text-[var(--color-text)]">
                {tab === 'table' ? t('booking.table.success') : t('booking.banquet.success')}
              </p>
              <Button variant="accent" className="w-full" onClick={onClose}>
                {t('common.close')}
              </Button>
            </div>
          ) : (
            <>
              {showBanquetTab && (
                <div className="mb-4 flex gap-2">
                  <button
                    type="button"
                    onClick={() => setTab('table')}
                    className={`flex-1 rounded-pill border py-2 text-sm font-semibold ${tab === 'table' ? 'border-saffron-500 bg-saffron-100 text-saffron-700 dark:bg-saffron-500/15 dark:text-saffron-300' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'}`}
                  >
                    {t('booking.tabTable')}
                  </button>
                  <button
                    type="button"
                    onClick={() => setTab('banquet')}
                    className={`flex-1 rounded-pill border py-2 text-sm font-semibold ${tab === 'banquet' ? 'border-saffron-500 bg-saffron-100 text-saffron-700 dark:bg-saffron-500/15 dark:text-saffron-300' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'}`}
                  >
                    {t('booking.tabBanquet')}
                  </button>
                </div>
              )}

              {tab === 'table' ? (
                <div className="space-y-3">
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.table.date')}</label>
                    <input
                      type="date"
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={date}
                      onChange={(e) => {
                        setDate(e.target.value);
                        setTime('');
                      }}
                    />
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.table.time')}</label>
                    {!date ? (
                      <p className="text-sm text-[var(--color-text-muted)]">{t('booking.table.selectDateFirst')}</p>
                    ) : isLoadingSlots ? (
                      <p className="text-sm text-[var(--color-text-muted)]">{t('booking.table.loadingSlots')}</p>
                    ) : !availability || availability.slots.length === 0 ? (
                      <p className="text-sm text-[var(--color-text-muted)]">{t('booking.table.noSlots')}</p>
                    ) : (
                      <div className="grid grid-cols-4 gap-2">
                        {availability.slots.map((slot) => (
                          <button
                            key={slot.time}
                            type="button"
                            disabled={!slot.available}
                            onClick={() => setTime(slot.time)}
                            className={`rounded-pill border py-1.5 text-sm disabled:cursor-not-allowed disabled:opacity-40 ${
                              time === slot.time ? 'border-saffron-500 bg-saffron-500 text-lapis-900' : 'border-[var(--color-border)]'
                            }`}
                          >
                            {slot.time.slice(0, 5)}
                          </button>
                        ))}
                      </div>
                    )}
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.table.guests')}</label>
                    <input
                      type="number"
                      min={1}
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={guests}
                      onChange={(e) => setGuests(Number(e.target.value))}
                    />
                  </div>

                  {maxRedeemable > 0 && (
                    <div>
                      <label className="mb-1 flex items-center justify-between text-sm text-[var(--color-text-muted)]">
                        <span>{t('booking.table.redeemPoints')}</span>
                        <span>{pointsToRedeem} / {maxRedeemable}</span>
                      </label>
                      <input
                        type="range"
                        min={0}
                        max={maxRedeemable}
                        step={1}
                        value={pointsToRedeem}
                        onChange={(e) => setPointsToRedeem(Number(e.target.value))}
                        className="w-full"
                      />
                    </div>
                  )}

                  {error && <p className="text-sm text-pomegranate-500">{error}</p>}

                  <Button
                    variant="accent"
                    className="w-full"
                    disabled={!date || !time || guests < 1 || isBookingSubmitting}
                    onClick={submitBooking}
                  >
                    {isBookingSubmitting ? t('booking.table.submitting') : t('booking.table.submit')}
                  </Button>
                </div>
              ) : (
                <div className="space-y-3">
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.banquet.occasion')}</label>
                    <select
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={occasion}
                      onChange={(e) => setOccasion(e.target.value)}
                    >
                      {OCCASIONS.map((o) => (
                        <option key={o} value={o}>
                          {t(`booking.banquet.occasions.${o}`)}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.banquet.guests')}</label>
                    <input
                      type="number"
                      min={1}
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={banquetGuests}
                      onChange={(e) => setBanquetGuests(Number(e.target.value))}
                    />
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.banquet.date')}</label>
                    <input
                      type="date"
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={eventDate}
                      onChange={(e) => setEventDate(e.target.value)}
                    />
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.banquet.budget')}</label>
                    <input
                      type="number"
                      min={0}
                      className="w-full rounded-[var(--radius-input)] border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-sm"
                      value={budget ?? ''}
                      onChange={(e) => setBudget(e.target.value ? Number(e.target.value) : undefined)}
                    />
                  </div>
                  <div>
                    <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('booking.banquet.needs')}</label>
                    <div className="flex flex-wrap gap-2">
                      {NEEDS.map((need) => (
                        <button
                          key={need}
                          type="button"
                          onClick={() => toggleNeed(need)}
                          className={`rounded-pill border px-3 py-1.5 text-xs font-medium ${
                            needs.includes(need)
                              ? 'border-lapis-700 bg-lapis-700 text-cream-50'
                              : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
                          }`}
                        >
                          {t(`booking.banquet.needsOptions.${need}`)}
                        </button>
                      ))}
                    </div>
                  </div>

                  <BanquetCalculator guests={banquetGuests} budget={budget} avgCheck={avgCheck} />

                  {error && <p className="text-sm text-pomegranate-500">{error}</p>}

                  <Button
                    variant="accent"
                    className="w-full"
                    disabled={!eventDate || banquetGuests < 1 || isBanquetSubmitting}
                    onClick={submitBanquet}
                  >
                    {isBanquetSubmitting ? t('booking.banquet.submitting') : t('booking.banquet.submit')}
                  </Button>
                </div>
              )}
            </>
          )}
        </motion.div>
      </div>
    </AnimatePresence>
  );
}

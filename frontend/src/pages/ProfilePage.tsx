import { useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useDispatch } from 'react-redux';
import { useNavigate, Link } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import {
  useGetMeQuery,
  useUpdateMeMutation,
  useDeleteMeMutation,
  useLogoutMutation,
  useGetExpertVerificationStatusQuery,
  useSubmitExpertVerificationMutation,
  useUploadAvatarMutation,
} from '../features/auth/authApi';
import { loggedOut } from '../features/auth/authSlice';
import { useGetMyBookingsQuery, useCancelBookingMutation } from '../features/bookings/bookingsApi';
import { useGetMyFollowingQuery, useUnfollowUserMutation } from '../features/follows/followsApi';
import { useGetMyVisitsQuery, useGetMyFavoritesQuery } from '../features/favorites/favoritesApi';
import { useGetMyReviewsQuery } from '../features/reviews/reviewsApi';
import { useGetMyPassportQuery } from '../features/gamification/gamificationApi';
import { DISH_ICONS } from '../features/catalog/catalogReference';
import { setTheme as applyThemePreference, type ThemePreference } from '../app/theme';
import ThemeToggle from '../app/ThemeToggle';
import { Avatar } from '../shared/ui/avatar';
import { Card } from '../shared/ui/card';
import { Button } from '../shared/ui/button';

const TABS = [
  { key: 'overview', label: 'Обзор', icon: '🏠' },
  { key: 'passport', label: 'Паспорт', icon: '🪪' },
  { key: 'history', label: 'История', icon: '🕘' },
  { key: 'settings', label: 'Настройки', icon: '⚙️' },
] as const;

type TabKey = typeof TABS[number]['key'];

const LEVEL_TITLES = ['Новичок', 'Гурман', 'Знаток вкуса', 'Гастро-эксперт', 'Легенда Maza'];

export default function ProfilePage() {
  const { t, i18n } = useTranslation();
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const fileInputRef = useRef<HTMLInputElement>(null);

  const [activeTab, setActiveTab] = useState<TabKey>('overview');

  const { data: me, isLoading } = useGetMeQuery();
  const [updateMe] = useUpdateMeMutation();
  const [deleteMe] = useDeleteMeMutation();
  const [logout] = useLogoutMutation();
  const [uploadAvatar, { isLoading: isUploadingAvatar }] = useUploadAvatarMutation();

  const [nickname, setNickname] = useState('');
  const [locale, setLocale] = useState('ru');
  const [theme, setTheme] = useState('system');
  const [avatarPreview, setAvatarPreview] = useState<string | null>(null);
  const [avatarError, setAvatarError] = useState(false);
  const [confirmingDelete, setConfirmingDelete] = useState(false);
  const [syncedMe, setSyncedMe] = useState(me);
  const [notificationPermission, setNotificationPermission] = useState<NotificationPermission | 'unsupported'>(
    typeof Notification === 'undefined' ? 'unsupported' : Notification.permission,
  );

  const { data: bookings } = useGetMyBookingsQuery();
  const [cancelBooking] = useCancelBookingMutation();

  const { data: expertVerification } = useGetExpertVerificationStatusQuery(undefined, { skip: !!me?.isExpert });
  const [submitExpertVerification, { isLoading: isSubmittingExpert }] = useSubmitExpertVerificationMutation();
  const [expertComment, setExpertComment] = useState('');

  const { data: following } = useGetMyFollowingQuery();
  const [unfollowUser] = useUnfollowUserMutation();

  const { data: visits } = useGetMyVisitsQuery();
  const { data: myReviews } = useGetMyReviewsQuery();
  const { data: passport } = useGetMyPassportQuery();
  const { data: favorites } = useGetMyFavoritesQuery();

  if (me !== syncedMe) {
    setSyncedMe(me);
    if (me) {
      setNickname(me.nickname);
      setLocale(me.locale);
      setTheme(me.theme);
      setAvatarPreview(me.avatarUrl);
    }
  }

  const save = async () => {
    await updateMe({ nickname, locale, theme, avatarUrl: avatarPreview ?? undefined }).unwrap();
    i18n.changeLanguage(locale);
    localStorage.setItem('maza-locale', locale);
    applyThemePreference(theme as ThemePreference);
  };

  const handleAvatarPick = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    e.target.value = '';
    if (!file) return;
    setAvatarError(false);
    try {
      const { url } = await uploadAvatar(file).unwrap();
      setAvatarPreview(url);
      await updateMe({ avatarUrl: url }).unwrap();
    } catch {
      setAvatarError(true);
    }
  };

  const handleEnableNotifications = async () => {
    if (typeof Notification === 'undefined') {
      setNotificationPermission('unsupported');
      return;
    }
    const result = await Notification.requestPermission();
    setNotificationPermission(result);
  };

  const localizedName = (item: { nameRu: string; nameTj: string; nameEn: string }) =>
    i18n.language === 'tj' ? item.nameTj : i18n.language === 'en' ? item.nameEn : item.nameRu;

  const localizedDescription = (item: { descriptionRu: string | null; descriptionTj: string | null; descriptionEn: string | null }) =>
    (i18n.language === 'tj' ? item.descriptionTj : i18n.language === 'en' ? item.descriptionEn : item.descriptionRu) ?? undefined;

  const handleLogout = async () => {
    await logout().unwrap().catch(() => undefined);
    dispatch(loggedOut());
    navigate('/auth', { replace: true });
  };

  const handleDelete = async () => {
    await deleteMe().unwrap();
    dispatch(loggedOut());
    navigate('/auth', { replace: true });
  };

  if (isLoading || !me) {
    return <div className="p-6">{t('common.loading')}</div>;
  }

  const reviewsCount = myReviews?.totalCount ?? 0;
  const visitsCount = visits?.totalCount ?? 0;
  const badgesCount = passport?.badges.length ?? 0;
  const level = passport?.level.level ?? me.level;
  const levelPct = passport ? Math.min(100, Math.round((passport.level.xpIntoLevel / passport.level.xpForNextLevel) * 100)) : 0;
  const levelTitle = LEVEL_TITLES[Math.min(level - 1, LEVEL_TITLES.length - 1)];

  return (
    <div className="mx-auto min-h-screen max-w-md bg-[var(--color-bg)] pb-20 text-[var(--color-text)]">
      {/* Hero header */}
      <div className="relative overflow-hidden bg-gradient-to-br from-lapis-700 to-lapis-900 px-6 pb-8 pt-6 text-cream-50">
        <div className="mb-4 flex items-center justify-between">
          <h1 className="font-display text-xl font-bold">{t('profile.title')}</h1>
          <ThemeToggle />
        </div>

        <div className="flex items-center gap-4">
          <div className="relative">
            <Avatar className="h-20 w-20 border-2 border-saffron-500 bg-lapis-500 text-2xl text-white">
              {avatarPreview ? (
                <img src={avatarPreview} alt={me.nickname} className="h-full w-full rounded-full object-cover" />
              ) : (
                me.nickname?.[0]?.toUpperCase() ?? '👤'
              )}
            </Avatar>
            <button
              onClick={() => fileInputRef.current?.click()}
              disabled={isUploadingAvatar}
              className="absolute -bottom-1 -right-1 flex h-7 w-7 items-center justify-center rounded-full bg-saffron-500 text-sm shadow-warm-md hover:bg-saffron-700 cursor-pointer"
              title={t('profile.avatar.change')}
            >
              {isUploadingAvatar ? '…' : '📷'}
            </button>
            <input
              ref={fileInputRef}
              type="file"
              accept="image/jpeg,image/png,image/webp"
              className="hidden"
              onChange={handleAvatarPick}
            />
          </div>

          <div className="flex-1">
            <p className="font-display text-lg font-bold">{me.nickname}</p>
            {avatarError && <p className="text-[11px] text-pomegranate-300">{t('profile.avatar.error')}</p>}
            <p className="text-xs text-saffron-300">
              {levelTitle} · {t('profile.level.label', { level })}
              {me.isExpert && ' · ⭐ Эксперт'}
            </p>
            <p className="text-[11px] text-cream-100/70">
              {passport && t('profile.level.xpToNext', { xp: passport.level.xpIntoLevel, total: passport.level.xpForNextLevel })}
            </p>
            <div className="mt-2 h-2 w-full overflow-hidden rounded-full bg-white/15">
              <motion.div
                initial={{ width: 0 }}
                animate={{ width: `${levelPct}%` }}
                transition={{ duration: 0.8, ease: 'easeOut' }}
                className="h-full rounded-full bg-gradient-to-r from-saffron-500 to-saffron-300"
              />
            </div>
          </div>
        </div>

        <div className="mt-5 grid grid-cols-3 gap-2 text-center">
          {[
            { label: t('profile.stats.reviews'), value: reviewsCount },
            { label: t('profile.stats.visits'), value: visitsCount },
            { label: t('profile.stats.badges'), value: badgesCount },
          ].map((stat) => (
            <div key={stat.label} className="rounded-xl bg-white/10 py-2">
              <p className="font-display text-lg font-bold">{stat.value}</p>
              <p className="text-[11px] text-cream-100/80">{stat.label}</p>
            </div>
          ))}
        </div>
      </div>

      {/* Tab bar */}
      <div className="sticky top-0 z-10 flex border-b border-[var(--color-border)] bg-[var(--color-surface)]">
        {TABS.map((tab) => (
          <button
            key={tab.key}
            onClick={() => setActiveTab(tab.key)}
            className={`relative flex-1 py-3 text-center text-xs font-semibold cursor-pointer ${
              activeTab === tab.key ? 'text-lapis-700 dark:text-saffron-300' : 'text-[var(--color-text-muted)]'
            }`}
          >
            <span className="mr-1">{tab.icon}</span>
            {tab.label}
            {activeTab === tab.key && (
              <motion.div
                layoutId="profile-tab-underline"
                className="absolute inset-x-3 -bottom-px h-0.5 rounded-full bg-saffron-500"
              />
            )}
          </button>
        ))}
      </div>

      <div className="px-5 py-5">
        <AnimatePresence mode="wait">
          <motion.div
            key={activeTab}
            initial={{ opacity: 0, x: 8 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -8 }}
            transition={{ duration: 0.18 }}
          >
            {activeTab === 'overview' && (
              <div className="space-y-5">
                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">
                    {t('profile.passport.badgesTitle')}
                  </h2>
                  {!passport || passport.badges.length === 0 ? (
                    <Card className="p-4 text-sm text-[var(--color-text-muted)]">{t('profile.passport.badgesEmpty')}</Card>
                  ) : (
                    <div className="grid grid-cols-4 gap-2">
                      {passport.badges.map((b) => (
                        <motion.div
                          key={b.code}
                          whileHover={{ scale: 1.06 }}
                          title={localizedName(b)}
                          className="flex flex-col items-center gap-1 rounded-xl border border-saffron-300/50 bg-saffron-100/60 p-2 text-center dark:border-saffron-500/30 dark:bg-saffron-500/10"
                        >
                          <span className="text-2xl">{b.icon}</span>
                          <span className="line-clamp-2 text-[10px] font-semibold text-saffron-700 dark:text-saffron-300">{localizedName(b)}</span>
                        </motion.div>
                      ))}
                    </div>
                  )}
                </section>

                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">
                    {t('nav.favorites')}
                  </h2>
                  {!favorites || favorites.items.length === 0 ? (
                    <Card className="p-4 text-sm text-[var(--color-text-muted)]">{t('favorites.empty')}</Card>
                  ) : (
                    <div className="flex gap-3 overflow-x-auto pb-1 scrollbar-none">
                      {favorites.items.slice(0, 8).map((v) => (
                        <Link
                          key={v.id}
                          to={`/venue/${v.id}`}
                          className="flex w-28 flex-shrink-0 flex-col gap-1 rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-2 shadow-warm-sm"
                        >
                          {v.coverUrl ? (
                            <img src={v.coverUrl} alt={v.name} className="h-16 w-full rounded-lg object-cover" />
                          ) : (
                            <div className="flex h-16 w-full items-center justify-center rounded-lg bg-lapis-50 dark:bg-lapis-900/30">🍽</div>
                          )}
                          <p className="truncate text-xs font-semibold">{v.name}</p>
                          <p className="text-[10px] text-saffron-500">⭐ {v.ratingOverall.toFixed(1)}</p>
                        </Link>
                      ))}
                    </div>
                  )}
                </section>

                <section className="grid grid-cols-2 gap-2 text-sm">
                  <Link to="/collections" className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-center font-medium shadow-warm-sm">📚 {t('profile.more.collections')}</Link>
                  <Link to="/loyalty" className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-center font-medium shadow-warm-sm">🎁 {t('profile.more.loyalty')}</Link>
                  <Link to="/gifts" className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-center font-medium shadow-warm-sm">💌 {t('profile.more.gifts')}</Link>
                  <Link to="/assistant" className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-center font-medium shadow-warm-sm">✨ {t('profile.more.assistant')}</Link>
                  <Link to="/voting/new" className="col-span-2 rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-center font-medium shadow-warm-sm">🤝 {t('profile.more.voting')}</Link>
                </section>
              </div>
            )}

            {activeTab === 'passport' && (
              <div className="space-y-5">
                <section>
                  <h2 className="mb-1 font-display text-lg font-bold">{t('profile.passport.title')}</h2>
                  <p className="mb-3 text-xs text-[var(--color-text-muted)]">{t('profile.passport.dishesEmpty')}</p>
                  <div className="grid grid-cols-3 gap-3">
                    {(passport?.dishCatalog ?? []).map((dish) => {
                      const unlocked = dish.isUnlocked;
                      return (
                        <motion.div
                          key={dish.code}
                          whileHover={unlocked ? { scale: 1.05, rotate: -1 } : {}}
                          className={`flex flex-col items-center gap-1 rounded-2xl border p-3 text-center transition-all ${
                            unlocked
                              ? 'border-saffron-500 bg-gradient-to-b from-saffron-100 to-cream-50 shadow-warm-md dark:from-saffron-500/20 dark:to-transparent'
                              : 'border-[var(--color-border)] bg-[var(--color-surface)] opacity-50'
                          }`}
                        >
                          <span className={`text-3xl ${unlocked ? '' : 'grayscale'}`}>{DISH_ICONS[dish.code]}</span>
                          <span className="text-[11px] font-semibold">{localizedName(dish)}</span>
                          {unlocked ? (
                            <span className="text-[10px] text-saffron-700 dark:text-saffron-300">✓ Открыто</span>
                          ) : (
                            <span className="text-[10px] text-[var(--color-text-muted)]">🔒 Закрыто</span>
                          )}
                        </motion.div>
                      );
                    })}
                  </div>
                </section>

                <section>
                  <h2 className="mb-2 font-display text-lg font-bold">{t('profile.passport.badgesTitle')}</h2>
                  {!passport || passport.badges.length === 0 ? (
                    <Card className="p-4 text-sm text-[var(--color-text-muted)]">{t('profile.passport.badgesEmpty')}</Card>
                  ) : (
                    <div className="space-y-2">
                      {passport.badges.map((b) => (
                        <Card key={b.code} className="flex items-center gap-3 p-3">
                          <span className="text-2xl">{b.icon}</span>
                          <div>
                            <p className="text-sm font-semibold">{localizedName(b)}</p>
                            {localizedDescription(b) && (
                              <p className="text-[11px] text-[var(--color-text-muted)]">{localizedDescription(b)}</p>
                            )}
                            <p className="text-[11px] text-[var(--color-text-muted)]">
                              Получено {new Date(b.awardedAt).toLocaleDateString()}
                            </p>
                          </div>
                        </Card>
                      ))}
                    </div>
                  )}
                </section>
              </div>
            )}

            {activeTab === 'history' && (
              <div className="space-y-6">
                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">{t('booking.myBookings.title')}</h2>
                  {!bookings || bookings.length === 0 ? (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('booking.myBookings.empty')}</p>
                  ) : (
                    <ul className="space-y-2">
                      {bookings.map((b) => (
                        <li key={b.id} className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-sm">
                          <div className="flex items-center justify-between">
                            <span className="font-medium">{b.venueName}</span>
                            <span className="text-xs text-[var(--color-text-muted)]">{t(`booking.myBookings.status.${b.status}`)}</span>
                          </div>
                          <div className="text-[var(--color-text-muted)]">
                            {b.date} {b.time} · {b.guests} {t('booking.table.guests').toLowerCase()}
                          </div>
                          {(b.status === 'pending' || b.status === 'confirmed') && (
                            <button className="mt-1 text-xs text-red-600 dark:text-red-400 cursor-pointer" onClick={() => cancelBooking(b.id)}>
                              {t('booking.myBookings.cancel')}
                            </button>
                          )}
                        </li>
                      ))}
                    </ul>
                  )}
                </section>

                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">{t('profile.history.visitsTitle')}</h2>
                  {!visits || visits.items.length === 0 ? (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.history.visitsEmpty')}</p>
                  ) : (
                    <ul className="space-y-2">
                      {visits.items.map((v) => (
                        <li key={v.id} className="flex items-center justify-between rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-sm">
                          <Link to={`/venue/${v.venueId}`} className="font-medium hover:underline">{v.venueName}</Link>
                          <span className="text-xs text-[var(--color-text-muted)]">
                            {new Date(v.visitedAt).toLocaleDateString()} {v.verified ? `· ✅ ${t('profile.history.verified')}` : ''}
                          </span>
                        </li>
                      ))}
                    </ul>
                  )}
                </section>

                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">{t('profile.history.reviewsTitle')}</h2>
                  {!myReviews || myReviews.items.length === 0 ? (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.history.reviewsEmpty')}</p>
                  ) : (
                    <ul className="space-y-2">
                      {myReviews.items.map((r) => (
                        <li key={r.id} className="rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-sm">
                          <div className="flex items-center justify-between">
                            <Link to={`/venue/${r.venueId}`} className="font-medium hover:underline">{r.venueName}</Link>
                            <span className="text-xs text-[var(--color-text-muted)]">⭐ {r.ratings.food}</span>
                          </div>
                          {r.text && <p className="mt-1 text-[var(--color-text-muted)]">{r.text}</p>}
                        </li>
                      ))}
                    </ul>
                  )}
                </section>

                <section>
                  <h2 className="mb-2 text-sm font-bold uppercase tracking-wide text-[var(--color-text-muted)]">{t('profile.following.title')}</h2>
                  {!following || following.length === 0 ? (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.following.empty')}</p>
                  ) : (
                    <ul className="space-y-2">
                      {following.map((u) => (
                        <li key={u.id} className="flex items-center justify-between rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] p-3 text-sm">
                          <span>{u.nickname} {u.isExpert ? '⭐' : ''}</span>
                          <button className="text-xs text-red-600 dark:text-red-400 cursor-pointer" onClick={() => unfollowUser(u.id)}>
                            {t('profile.following.unfollow')}
                          </button>
                        </li>
                      ))}
                    </ul>
                  )}
                </section>
              </div>
            )}

            {activeTab === 'settings' && (
              <div className="space-y-5">
                <section>
                  <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('profile.nickname')}</label>
                  <input
                    className="mb-4 w-full rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-[var(--color-text)]"
                    value={nickname}
                    onChange={(e) => setNickname(e.target.value)}
                  />

                  <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('profile.language')}</label>
                  <select
                    className="mb-4 w-full rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-[var(--color-text)]"
                    value={locale}
                    onChange={(e) => setLocale(e.target.value)}
                  >
                    <option value="ru">Русский</option>
                    <option value="tj">Тоҷикӣ</option>
                    <option value="en">English</option>
                  </select>

                  <label className="mb-1 block text-sm text-[var(--color-text-muted)]">{t('profile.theme')}</label>
                  <select
                    className="mb-4 w-full rounded-xl border border-[var(--color-border)] bg-[var(--color-surface)] px-3 py-2 text-[var(--color-text)]"
                    value={theme}
                    onChange={(e) => setTheme(e.target.value)}
                  >
                    <option value="light">{t('profile.themeLight')}</option>
                    <option value="dark">{t('profile.themeDark')}</option>
                    <option value="system">{t('profile.themeSystem')}</option>
                  </select>

                  <Button onClick={save} className="mb-3 w-full">{t('profile.save')}</Button>
                  <Button variant="secondary" onClick={handleLogout} className="mb-6 w-full">{t('profile.logout')}</Button>
                </section>

                <Card className="p-3">
                  <h2 className="mb-2 text-base font-semibold">{t('profile.notifications.title')}</h2>
                  {notificationPermission === 'unsupported' && (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.notifications.unsupported')}</p>
                  )}
                  {notificationPermission === 'granted' && (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.notifications.enabled')}</p>
                  )}
                  {notificationPermission === 'denied' && (
                    <p className="text-sm text-[var(--color-text-muted)]">{t('profile.notifications.denied')}</p>
                  )}
                  {notificationPermission === 'default' && (
                    <Button variant="secondary" className="w-full" onClick={handleEnableNotifications}>
                      {t('profile.notifications.enable')}
                    </Button>
                  )}
                </Card>

                {!me.isExpert && (
                  <Card className="p-3">
                    <h2 className="mb-2 text-base font-semibold">{t('profile.expertVerification.title')}</h2>
                    {expertVerification ? (
                      <p className="text-sm text-[var(--color-text-muted)]">
                        {t('profile.expertVerification.status')}: {t(`profile.expertVerification.statuses.${expertVerification.status}`)}
                      </p>
                    ) : (
                      <>
                        <textarea
                          className="mb-2 w-full rounded-xl border border-[var(--color-border)] bg-[var(--color-bg)] px-3 py-2 text-sm text-[var(--color-text)]"
                          placeholder={t('profile.expertVerification.commentPlaceholder')}
                          value={expertComment}
                          onChange={(e) => setExpertComment(e.target.value)}
                        />
                        <Button
                          className="w-full"
                          disabled={isSubmittingExpert}
                          onClick={() => submitExpertVerification({ comment: expertComment })}
                        >
                          {t('profile.expertVerification.submit')}
                        </Button>
                      </>
                    )}
                  </Card>
                )}

                {!confirmingDelete ? (
                  <button className="w-full text-sm text-red-600 dark:text-red-400 cursor-pointer" onClick={() => setConfirmingDelete(true)}>
                    {t('profile.deleteAccount')}
                  </button>
                ) : (
                  <Card className="border-red-200 p-3 text-center dark:border-red-900">
                    <p className="mb-2 text-sm text-red-700 dark:text-red-400">{t('profile.deleteConfirm')}</p>
                    <div className="flex gap-2">
                      <Button variant="danger" className="w-full" onClick={handleDelete}>{t('profile.deleteYes')}</Button>
                      <Button variant="secondary" className="w-full" onClick={() => setConfirmingDelete(false)}>{t('profile.deleteNo')}</Button>
                    </div>
                  </Card>
                )}
              </div>
            )}
          </motion.div>
        </AnimatePresence>
      </div>
    </div>
  );
}

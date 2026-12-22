import { lazy, Suspense } from 'react';
import { BrowserRouter, Routes, Route } from 'react-router-dom';
import HomePage from './pages/HomePage';
import RequireAuth from './features/auth/RequireAuth';
import RequireRole from './features/auth/RequireRole';
import { ADMIN_POLICY_ROLES } from './features/admin/permissions';
import { useAuthBootstrap } from './features/auth/useAuthBootstrap';
import { useThemeSync } from './app/useThemeSync';
import BottomNav from './app/BottomNav';
import RouteFallback from './app/RouteFallback';
import OfflineBanner from './app/OfflineBanner';
import InstallPrompt from './app/InstallPrompt';
import PwaUpdateToast from './app/PwaUpdateToast';
import { useRegisterSW } from 'virtual:pwa-register/react';

const AuthPage = lazy(() => import('./pages/AuthPage'));
const OnboardingPage = lazy(() => import('./pages/OnboardingPage'));
const ProfilePage = lazy(() => import('./pages/ProfilePage'));
const SearchPage = lazy(() => import('./pages/SearchPage'));
const MapPage = lazy(() => import('./pages/MapPage'));
const VenuePage = lazy(() => import('./pages/VenuePage'));
const BookingPage = lazy(() => import('./pages/BookingPage'));
const FavoritesPage = lazy(() => import('./pages/FavoritesPage'));
const NotFoundPage = lazy(() => import('./pages/NotFoundPage'));
const CollectionsListPage = lazy(() => import('./pages/CollectionsListPage'));
const CollectionPage = lazy(() => import('./pages/CollectionPage'));
const LoyaltyPage = lazy(() => import('./pages/LoyaltyPage'));
const GiftCertificatesPage = lazy(() => import('./pages/GiftCertificatesPage'));
const AssistantPage = lazy(() => import('./pages/AssistantPage'));
const CreateVotingRoomPage = lazy(() => import('./pages/CreateVotingRoomPage'));
const VotingRoomPage = lazy(() => import('./pages/VotingRoomPage'));
const FeedPage = lazy(() => import('./pages/FeedPage'));

const ManagePickerPage = lazy(() => import('./pages/manage/ManagePickerPage'));
const ManageLayout = lazy(() => import('./pages/manage/ManageLayout'));
const ManageDashboardPage = lazy(() => import('./pages/manage/ManageDashboardPage'));
const ManageProfilePage = lazy(() => import('./pages/manage/ManageProfilePage'));
const ManageMenuPage = lazy(() => import('./pages/manage/ManageMenuPage'));
const ManageMediaPage = lazy(() => import('./pages/manage/ManageMediaPage'));
const ManageHoursPage = lazy(() => import('./pages/manage/ManageHoursPage'));
const ManageReviewsPage = lazy(() => import('./pages/manage/ManageReviewsPage'));
const ManageVacanciesPage = lazy(() => import('./pages/manage/ManageVacanciesPage'));
const ManagePromotionPage = lazy(() => import('./pages/manage/ManagePromotionPage'));
const ManageBookingsPage = lazy(() => import('./pages/manage/ManageBookingsPage'));
const ManageBanquetsPage = lazy(() => import('./pages/manage/ManageBanquetsPage'));

const AdminLayout = lazy(() => import('./pages/admin/AdminLayout'));
const AdminUsersPage = lazy(() => import('./pages/admin/AdminUsersPage'));
const AdminVenuesPage = lazy(() => import('./pages/admin/AdminVenuesPage'));
const AdminModerationPage = lazy(() => import('./pages/admin/AdminModerationPage'));
const AdminReviewsPage = lazy(() => import('./pages/admin/AdminReviewsPage'));
const AdminDictionariesPage = lazy(() => import('./pages/admin/AdminDictionariesPage'));
const AdminCollectionsPage = lazy(() => import('./pages/admin/AdminCollectionsPage'));
const AdminBannersPage = lazy(() => import('./pages/admin/AdminBannersPage'));
const AdminStatsPage = lazy(() => import('./pages/admin/AdminStatsPage'));
const AdminAnalyticsPage = lazy(() => import('./pages/admin/AdminAnalyticsPage'));
const AdminBillingPage = lazy(() => import('./pages/admin/AdminBillingPage'));
const AdminExpertVerificationsPage = lazy(() => import('./pages/admin/AdminExpertVerificationsPage'));
const AdminTranslationsPage = lazy(() => import('./pages/admin/AdminTranslationsPage'));
const AdminFeatureFlagsPage = lazy(() => import('./pages/admin/AdminFeatureFlagsPage'));
const AdminAuditLogPage = lazy(() => import('./pages/admin/AdminAuditLogPage'));

const MANAGE_ROLES = ['VenueManager', 'Admin', 'SuperAdmin'];
const ADMIN_ROLES = ['Moderator', 'ContentManager', 'Admin', 'SuperAdmin'];

export default function App() {
  useAuthBootstrap();
  useThemeSync();
  const {
    needRefresh: [needRefresh, setNeedRefresh],
    offlineReady: [offlineReady, setOfflineReady],
    updateServiceWorker,
  } = useRegisterSW({ immediate: true });

  return (
    <BrowserRouter>
      <OfflineBanner />
      <InstallPrompt />
      <PwaUpdateToast
        needRefresh={needRefresh}
        offlineReady={offlineReady}
        onUpdate={() => updateServiceWorker(true)}
        onDismiss={() => {
          setNeedRefresh(false);
          setOfflineReady(false);
        }}
      />
      <div className="pb-14 md:pb-0">
      <Suspense fallback={<RouteFallback />}>
      <Routes>
        <Route path="/auth" element={<AuthPage />} />
        <Route
          path="/onboarding"
          element={
            <RequireAuth>
              <OnboardingPage />
            </RequireAuth>
          }
        />
        <Route
          path="/profile"
          element={
            <RequireAuth>
              <ProfilePage />
            </RequireAuth>
          }
        />
        <Route path="/search" element={<SearchPage />} />
        <Route path="/map" element={<MapPage />} />
        <Route path="/venue/:id" element={<VenuePage />} />
        <Route
          path="/venue/:id/booking"
          element={
            <RequireAuth>
              <BookingPage />
            </RequireAuth>
          }
        />
        <Route
          path="/favorites"
          element={
            <RequireAuth>
              <FavoritesPage />
            </RequireAuth>
          }
        />
        <Route path="/" element={<HomePage />} />

        <Route path="/collections" element={<CollectionsListPage />} />
        <Route path="/collections/:id" element={<CollectionPage />} />
        <Route path="/feed" element={<FeedPage />} />
        <Route path="/assistant" element={<AssistantPage />} />
        <Route path="/voting/:code" element={<VotingRoomPage />} />
        <Route
          path="/voting/new"
          element={
            <RequireAuth>
              <CreateVotingRoomPage />
            </RequireAuth>
          }
        />
        <Route
          path="/loyalty"
          element={
            <RequireAuth>
              <LoyaltyPage />
            </RequireAuth>
          }
        />
        <Route
          path="/gifts"
          element={
            <RequireAuth>
              <GiftCertificatesPage />
            </RequireAuth>
          }
        />

        <Route
          path="/manage"
          element={
            <RequireRole roles={MANAGE_ROLES}>
              <ManagePickerPage />
            </RequireRole>
          }
        />
        <Route
          path="/manage/:venueId"
          element={
            <RequireRole roles={MANAGE_ROLES}>
              <ManageLayout />
            </RequireRole>
          }
        >
          <Route index element={<ManageDashboardPage />} />
          <Route path="profile" element={<ManageProfilePage />} />
          <Route path="menu" element={<ManageMenuPage />} />
          <Route path="media" element={<ManageMediaPage />} />
          <Route path="hours" element={<ManageHoursPage />} />
          <Route path="reviews" element={<ManageReviewsPage />} />
          <Route path="vacancies" element={<ManageVacanciesPage />} />
          <Route path="promotion" element={<ManagePromotionPage />} />
          <Route path="bookings" element={<ManageBookingsPage />} />
          <Route path="banquets" element={<ManageBanquetsPage />} />
        </Route>

        <Route
          path="/admin"
          element={
            <RequireRole roles={ADMIN_ROLES}>
              <AdminLayout />
            </RequireRole>
          }
        >
          <Route path="users" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminUsersPage /></RequireRole>} />
          <Route path="venues" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminVenuesPage /></RequireRole>} />
          <Route path="moderation" element={<RequireRole roles={ADMIN_POLICY_ROLES.ModerationAccess} fallback="/admin"><AdminModerationPage /></RequireRole>} />
          <Route path="reviews" element={<RequireRole roles={ADMIN_POLICY_ROLES.ModerationAccess} fallback="/admin"><AdminReviewsPage /></RequireRole>} />
          <Route path="dictionaries" element={<RequireRole roles={ADMIN_POLICY_ROLES.ContentManagement} fallback="/admin"><AdminDictionariesPage /></RequireRole>} />
          <Route path="collections" element={<RequireRole roles={ADMIN_POLICY_ROLES.ContentManagement} fallback="/admin"><AdminCollectionsPage /></RequireRole>} />
          <Route path="banners" element={<RequireRole roles={ADMIN_POLICY_ROLES.ContentManagement} fallback="/admin"><AdminBannersPage /></RequireRole>} />
          <Route path="billing" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminBillingPage /></RequireRole>} />
          <Route path="experts" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminExpertVerificationsPage /></RequireRole>} />
          <Route path="translations" element={<RequireRole roles={ADMIN_POLICY_ROLES.ContentManagement} fallback="/admin"><AdminTranslationsPage /></RequireRole>} />
          <Route path="feature-flags" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminFeatureFlagsPage /></RequireRole>} />
          <Route path="audit-log" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminAuditLogPage /></RequireRole>} />
          <Route path="stats" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminStatsPage /></RequireRole>} />
          <Route path="analytics" element={<RequireRole roles={ADMIN_POLICY_ROLES.Admin} fallback="/admin"><AdminAnalyticsPage /></RequireRole>} />
        </Route>

        <Route path="*" element={<NotFoundPage />} />
      </Routes>
      </Suspense>
      <BottomNav />
      </div>
    </BrowserRouter>
  );
}

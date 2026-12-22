import { baseApi } from '../../api/baseApi';

export interface PagedResult<T> {
  totalCount: number;
  page: number;
  pageSize: number;
  items: T[];
}

export interface AdminUser {
  id: string;
  phone: string;
  nickname: string;
  level: number;
  isExpert: boolean;
  status: string;
  roles: string[];
  createdAt: string;
}

export interface AdminVenue {
  id: string;
  name: string;
  categoryCode: string;
  status: string;
  isVerified: boolean;
  ownerId: string | null;
  createdAt: string;
}

export interface AdminReview {
  id: string;
  venueId: string;
  venueName: string;
  userId: string;
  userNickname: string;
  text: string | null;
  ratingFood: number;
  ratingService: number;
  ratingAtmosphere: number;
  ratingPrice: number;
  ratingCleanliness: number;
  status: string;
  createdAt: string;
}

export interface ModerationItem {
  id: number;
  entityType: string;
  entityId: string;
  reason: string | null;
  status: string;
  createdAt: string;
}

export interface ReportItem {
  id: number;
  reviewId: string;
  reporterId: string;
  reason: string;
  status: string;
  createdAt: string;
}

export interface DictionaryItem {
  id: number;
  code: string | null;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  extra: string | null;
}

export type UpsertDictionaryItemPayload = Omit<DictionaryItem, 'id'>;

export interface Collection {
  id: number;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  type: string;
  isPublished: boolean;
  venueIds: string[];
}

export type UpsertCollectionPayload = Omit<Collection, 'id' | 'venueIds'>;

export interface Banner {
  id: number;
  imageUrl: string;
  link: string | null;
  placement: string;
  isActive: boolean;
  startsAt: string | null;
  endsAt: string | null;
}

export type UpsertBannerPayload = Omit<Banner, 'id'>;

export interface TopVenue {
  id: string;
  name: string;
  ratingOverall: number;
  views: number;
}

export interface StatsOverview {
  totalUsers: number;
  activeUsers: number;
  newUsersInPeriod: number;
  totalVenues: number;
  publishedVenues: number;
  verifiedVenues: number;
  totalReviews: number;
  pendingReviews: number;
  topByViews: TopVenue[];
  topByRating: TopVenue[];
}

export interface FunnelStep {
  eventType: string;
  sessionCount: number;
  conversionFromPrevious: number;
  conversionFromFirst: number;
}

export interface FunnelResult {
  from: string;
  to: string;
  steps: FunnelStep[];
}

export interface EventCount {
  eventType: string;
  count: number;
}

export interface DailyEventCount {
  date: string;
  eventType: string;
  count: number;
}

export interface TopVenueEvent {
  venueId: string;
  venueName: string;
  count: number;
}

export interface AnalyticsOverview {
  from: string;
  to: string;
  totalsByType: EventCount[];
  dailySeries: DailyEventCount[];
  topVenuesByViews: TopVenueEvent[];
  topVenuesByBookings: TopVenueEvent[];
}

export const dictionaryTypes = ['cuisines', 'features', 'dishes', 'categories', 'cities', 'districts'] as const;
export type DictionaryType = (typeof dictionaryTypes)[number];

export interface AdminSubscription {
  id: number;
  venueId: string;
  venueName: string;
  plan: string;
  status: string;
  startedAt: string;
  expiresAt: string | null;
}

export interface AdminCampaign {
  id: number;
  venueId: string;
  venueName: string;
  type: string;
  status: string;
  budget: number;
  startsAt: string;
  endsAt: string | null;
  impressions: number;
  clicks: number;
}

export interface ExpertVerification {
  id: number;
  userId: string;
  userNickname: string;
  status: string;
  comment: string | null;
  documentsUrl: string | null;
  createdAt: string;
  reviewedAt: string | null;
}

export interface Translation {
  id: number;
  entityType: string;
  entityId: string;
  field: string;
  locale: string;
  value: string;
}

export type UpsertTranslationPayload = Omit<Translation, 'id'>;

export interface FeatureFlag {
  id: number;
  key: string;
  isEnabled: boolean;
  description: string | null;
}

export type UpsertFeatureFlagPayload = Omit<FeatureFlag, 'id'>;

export interface AuditLogEntry {
  id: number;
  actorId: string | null;
  actorNickname: string | null;
  action: string;
  entityType: string;
  entityId: string;
  diff: string | null;
  ip: string | null;
  createdAt: string;
}

export const adminApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getAdminUsers: builder.query<PagedResult<AdminUser>, { phone?: string; role?: string; status?: string; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/users', params: { page: params.page ?? 1, ...params } }),
    }),
    updateAdminUser: builder.mutation<void, { id: string; roles?: string[]; status?: string }>({
      query: ({ id, ...body }) => ({ url: `/api/v1/admin/users/${id}`, method: 'PATCH', body }),
    }),
    setAdminUserExpert: builder.mutation<void, { id: string; isExpert: boolean }>({
      query: ({ id, isExpert }) => ({ url: `/api/v1/admin/users/${id}/make-expert`, method: 'POST', body: { isExpert } }),
    }),

    getAdminVenues: builder.query<PagedResult<AdminVenue>, { status?: string; verified?: boolean; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/venues', params: { page: params.page ?? 1, ...params } }),
      providesTags: ['Venue'],
    }),
    verifyAdminVenue: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/admin/venues/${id}/verify`, method: 'POST' }),
      invalidatesTags: ['Venue'],
    }),
    unverifyAdminVenue: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/admin/venues/${id}/unverify`, method: 'POST' }),
      invalidatesTags: ['Venue'],
    }),
    assignAdminVenueManager: builder.mutation<void, { id: string; userId: string }>({
      query: ({ id, userId }) => ({ url: `/api/v1/admin/venues/${id}/assign-manager`, method: 'POST', body: { userId } }),
      invalidatesTags: ['Venue'],
    }),
    updateAdminVenue: builder.mutation<void, { id: string; name?: string; description?: string; status?: string }>({
      query: ({ id, ...body }) => ({ url: `/api/v1/admin/venues/${id}`, method: 'PATCH', body }),
      invalidatesTags: ['Venue'],
    }),
    deleteAdminVenue: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/admin/venues/${id}`, method: 'DELETE' }),
      invalidatesTags: ['Venue'],
    }),

    getAdminReviews: builder.query<PagedResult<AdminReview>, { status?: string; venueId?: string; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/reviews', params: { page: params.page ?? 1, ...params } }),
      providesTags: ['Review'],
    }),
    deleteAdminReview: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/admin/reviews/${id}`, method: 'DELETE' }),
      invalidatesTags: ['Review'],
    }),
    updateAdminReviewStatus: builder.mutation<void, { id: string; status: string }>({
      query: ({ id, status }) => ({ url: `/api/v1/admin/reviews/${id}`, method: 'PATCH', body: { status } }),
      invalidatesTags: ['Review'],
    }),

    getModerationQueue: builder.query<PagedResult<ModerationItem>, { status?: string; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/moderation/queue', params: { page: params.page ?? 1, ...params } }),
      providesTags: ['ModerationQueue'],
    }),
    decideModerationItem: builder.mutation<void, { id: number; approve: boolean; reason?: string }>({
      query: ({ id, ...body }) => ({ url: `/api/v1/admin/moderation/${id}`, method: 'PATCH', body }),
      invalidatesTags: ['ModerationQueue'],
    }),
    getAdminReports: builder.query<PagedResult<ReportItem>, { page?: number } | void>({
      query: (params) => ({ url: '/api/v1/admin/reports', params: { page: params?.page ?? 1 } }),
    }),

    getDictionary: builder.query<DictionaryItem[], DictionaryType>({
      query: (type) => `/api/v1/admin/dictionaries/${type}`,
      providesTags: (_r, _e, type) => [{ type: 'Dictionary', id: type }],
    }),
    createDictionaryItem: builder.mutation<DictionaryItem, { type: DictionaryType; body: UpsertDictionaryItemPayload }>({
      query: ({ type, body }) => ({ url: `/api/v1/admin/dictionaries/${type}`, method: 'POST', body }),
      invalidatesTags: (_r, _e, { type }) => [{ type: 'Dictionary', id: type }],
    }),
    updateDictionaryItem: builder.mutation<void, { type: DictionaryType; id: number; body: UpsertDictionaryItemPayload }>({
      query: ({ type, id, body }) => ({ url: `/api/v1/admin/dictionaries/${type}/${id}`, method: 'PUT', body }),
      invalidatesTags: (_r, _e, { type }) => [{ type: 'Dictionary', id: type }],
    }),
    deleteDictionaryItem: builder.mutation<void, { type: DictionaryType; id: number }>({
      query: ({ type, id }) => ({ url: `/api/v1/admin/dictionaries/${type}/${id}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { type }) => [{ type: 'Dictionary', id: type }],
    }),

    getCollections: builder.query<Collection[], void>({
      query: () => '/api/v1/admin/collections',
      providesTags: ['Collection'],
    }),
    createCollection: builder.mutation<Collection, UpsertCollectionPayload>({
      query: (body) => ({ url: '/api/v1/admin/collections', method: 'POST', body }),
      invalidatesTags: ['Collection'],
    }),
    updateCollection: builder.mutation<void, { id: number; body: UpsertCollectionPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/admin/collections/${id}`, method: 'PUT', body }),
      invalidatesTags: ['Collection'],
    }),
    deleteCollection: builder.mutation<void, number>({
      query: (id) => ({ url: `/api/v1/admin/collections/${id}`, method: 'DELETE' }),
      invalidatesTags: ['Collection'],
    }),
    addCollectionItem: builder.mutation<void, { id: number; venueId: string }>({
      query: ({ id, venueId }) => ({ url: `/api/v1/admin/collections/${id}/items`, method: 'POST', body: { venueId } }),
      invalidatesTags: ['Collection'],
    }),
    removeCollectionItem: builder.mutation<void, { id: number; venueId: string }>({
      query: ({ id, venueId }) => ({ url: `/api/v1/admin/collections/${id}/items/${venueId}`, method: 'DELETE' }),
      invalidatesTags: ['Collection'],
    }),

    getBanners: builder.query<Banner[], void>({
      query: () => '/api/v1/admin/banners',
      providesTags: ['Banner'],
    }),
    createBanner: builder.mutation<Banner, UpsertBannerPayload>({
      query: (body) => ({ url: '/api/v1/admin/banners', method: 'POST', body }),
      invalidatesTags: ['Banner'],
    }),
    updateBanner: builder.mutation<void, { id: number; body: UpsertBannerPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/admin/banners/${id}`, method: 'PUT', body }),
      invalidatesTags: ['Banner'],
    }),
    deleteBanner: builder.mutation<void, number>({
      query: (id) => ({ url: `/api/v1/admin/banners/${id}`, method: 'DELETE' }),
      invalidatesTags: ['Banner'],
    }),

    getAdminStatsOverview: builder.query<StatsOverview, { from?: string; to?: string } | void>({
      query: (params) => ({ url: '/api/v1/admin/stats/overview', params: params ?? undefined }),
    }),

    getAnalyticsFunnel: builder.query<FunnelResult, { steps?: string; from?: string; to?: string } | void>({
      query: (params) => ({ url: '/api/v1/admin/analytics/funnel', params: params ?? undefined }),
    }),
    getAnalyticsOverview: builder.query<AnalyticsOverview, { from?: string; to?: string } | void>({
      query: (params) => ({ url: '/api/v1/admin/analytics/overview', params: params ?? undefined }),
    }),

    getAdminSubscriptions: builder.query<PagedResult<AdminSubscription>, { plan?: string; status?: string; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/billing/subscriptions', params: { page: params.page ?? 1, ...params } }),
      providesTags: ['Subscription'],
    }),
    updateAdminSubscription: builder.mutation<void, { id: number; plan: string; status: string; expiresAt?: string | null }>({
      query: ({ id, ...body }) => ({ url: `/api/v1/admin/billing/subscriptions/${id}`, method: 'PATCH', body }),
      invalidatesTags: ['Subscription'],
    }),

    getAdminCampaigns: builder.query<PagedResult<AdminCampaign>, { status?: string; page?: number }>({
      query: (params) => ({ url: '/api/v1/admin/campaigns', params: { page: params.page ?? 1, ...params } }),
      providesTags: ['Campaign'],
    }),
    updateAdminCampaignStatus: builder.mutation<void, { id: number; status: string }>({
      query: ({ id, status }) => ({ url: `/api/v1/admin/campaigns/${id}`, method: 'PATCH', body: { status } }),
      invalidatesTags: ['Campaign'],
    }),

    getExpertVerifications: builder.query<PagedResult<ExpertVerification>, { status?: string; page?: number } | void>({
      query: (params) => ({ url: '/api/v1/admin/expert-verifications', params: { page: params?.page ?? 1, status: params?.status } }),
      providesTags: ['ExpertVerification'],
    }),
    decideExpertVerification: builder.mutation<void, { id: number; approve: boolean; comment?: string }>({
      query: ({ id, ...body }) => ({ url: `/api/v1/admin/expert-verifications/${id}`, method: 'PATCH', body }),
      invalidatesTags: ['ExpertVerification'],
    }),

    getTranslations: builder.query<Translation[], { entityType?: string; entityId?: string } | void>({
      query: (params) => ({ url: '/api/v1/admin/translations', params: params ?? undefined }),
      providesTags: ['Translation'],
    }),
    upsertTranslation: builder.mutation<Translation, UpsertTranslationPayload>({
      query: (body) => ({ url: '/api/v1/admin/translations', method: 'PUT', body }),
      invalidatesTags: ['Translation'],
    }),
    deleteTranslation: builder.mutation<void, number>({
      query: (id) => ({ url: `/api/v1/admin/translations/${id}`, method: 'DELETE' }),
      invalidatesTags: ['Translation'],
    }),

    getFeatureFlags: builder.query<FeatureFlag[], void>({
      query: () => '/api/v1/admin/feature-flags',
      providesTags: ['FeatureFlag'],
    }),
    upsertFeatureFlag: builder.mutation<FeatureFlag, UpsertFeatureFlagPayload>({
      query: (body) => ({ url: '/api/v1/admin/feature-flags', method: 'PUT', body }),
      invalidatesTags: ['FeatureFlag'],
    }),
    deleteFeatureFlag: builder.mutation<void, number>({
      query: (id) => ({ url: `/api/v1/admin/feature-flags/${id}`, method: 'DELETE' }),
      invalidatesTags: ['FeatureFlag'],
    }),

    getAuditLog: builder.query<
      PagedResult<AuditLogEntry>,
      { actorId?: string; entityType?: string; from?: string; to?: string; page?: number } | void
    >({
      query: (params) => ({ url: '/api/v1/admin/audit-log', params: { page: params?.page ?? 1, ...params } }),
    }),
  }),
});

export const {
  useGetAdminUsersQuery,
  useUpdateAdminUserMutation,
  useSetAdminUserExpertMutation,
  useGetAdminVenuesQuery,
  useVerifyAdminVenueMutation,
  useUnverifyAdminVenueMutation,
  useAssignAdminVenueManagerMutation,
  useUpdateAdminVenueMutation,
  useDeleteAdminVenueMutation,
  useGetAdminReviewsQuery,
  useDeleteAdminReviewMutation,
  useUpdateAdminReviewStatusMutation,
  useGetModerationQueueQuery,
  useDecideModerationItemMutation,
  useGetAdminReportsQuery,
  useGetDictionaryQuery,
  useCreateDictionaryItemMutation,
  useUpdateDictionaryItemMutation,
  useDeleteDictionaryItemMutation,
  useGetCollectionsQuery,
  useCreateCollectionMutation,
  useUpdateCollectionMutation,
  useDeleteCollectionMutation,
  useAddCollectionItemMutation,
  useRemoveCollectionItemMutation,
  useGetBannersQuery,
  useCreateBannerMutation,
  useUpdateBannerMutation,
  useDeleteBannerMutation,
  useGetAdminStatsOverviewQuery,
  useGetAnalyticsFunnelQuery,
  useGetAnalyticsOverviewQuery,
  useGetAdminSubscriptionsQuery,
  useUpdateAdminSubscriptionMutation,
  useGetAdminCampaignsQuery,
  useUpdateAdminCampaignStatusMutation,
  useGetExpertVerificationsQuery,
  useDecideExpertVerificationMutation,
  useGetTranslationsQuery,
  useUpsertTranslationMutation,
  useDeleteTranslationMutation,
  useGetFeatureFlagsQuery,
  useUpsertFeatureFlagMutation,
  useDeleteFeatureFlagMutation,
  useGetAuditLogQuery,
} = adminApi;

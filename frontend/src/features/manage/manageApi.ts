import { baseApi } from '../../api/baseApi';

export interface ManageVenueListItem {
  id: string;
  name: string;
  categoryCode: string;
  status: string;
  isVerified: boolean;
}

export interface ManageVenueDetail {
  id: string;
  name: string;
  description: string | null;
  address: string | null;
  lat: number | null;
  lng: number | null;
  phone: string | null;
  avgCheck: number | null;
  priceLevel: number | null;
  isHalal: boolean;
  hasAlcohol: boolean;
  capacity: number | null;
  categoryId: number;
  districtId: number | null;
  status: string;
  isVerified: boolean;
  cuisineIds: number[];
  featureIds: number[];
}

export type UpdateVenueProfilePayload = Omit<ManageVenueDetail, 'id' | 'isVerified'>;

export interface MenuItemUpsert {
  id?: string | null;
  name: string;
  description?: string | null;
  price: number;
  dishId?: number | null;
  photoUrl?: string | null;
  isAvailable: boolean;
  isHalal: boolean;
}

export interface MenuCategoryUpsert {
  id?: number | null;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  sortOrder: number;
  items: MenuItemUpsert[];
}

export interface HoursUpsert {
  weekday: number;
  openTime: string;
  closeTime: string;
  isRamadan: boolean;
}

export interface ManageMedia {
  id: number;
  type: string;
  url: string;
  isCover: boolean;
  sortOrder: number;
}

export interface Vacancy {
  id: number;
  position: string;
  description: string | null;
  salary: string | null;
  contact: string | null;
  status: string;
  createdAt: string;
}

export interface UpsertVacancyPayload {
  position: string;
  description?: string | null;
  salary?: string | null;
  contact?: string | null;
  status?: string | null;
}

export interface Subscription {
  plan: string;
  status: string;
  startedAt: string;
  expiresAt: string | null;
}

export interface Campaign {
  id: number;
  type: string;
  status: string;
  budget: number;
  startsAt: string;
  endsAt: string | null;
  impressions: number;
  clicks: number;
  createdAt: string;
}

export interface CreateCampaignPayload {
  type: string;
  budget: number;
  startsAt: string;
  endsAt?: string | null;
}

export interface ManageBooking {
  id: string;
  userNickname: string;
  date: string;
  time: string;
  guests: number;
  status: string;
  prepaymentAmount: number | null;
  paymentStatus: string | null;
  note: string | null;
  createdAt: string;
}

export interface AvailabilityBlock {
  id: number;
  blockedDate: string;
  fromTime: string | null;
  toTime: string | null;
  reason: string | null;
}

export interface CreateAvailabilityBlockPayload {
  blockedDate: string;
  fromTime?: string | null;
  toTime?: string | null;
  reason?: string | null;
}

export interface ManageBanquetRequest {
  id: string;
  userNickname: string;
  occasion: string;
  guests: number;
  eventDate: string;
  budget: number | null;
  needs: string[];
  status: string;
  createdAt: string;
}

export interface StatsDayPoint {
  date: string;
  views: number;
  calls: number;
  routes: number;
  clicks: number;
  bookings: number;
}

export interface StatsSummary {
  totalViews: number;
  totalCalls: number;
  totalRoutes: number;
  totalClicks: number;
  totalBookings: number;
  conversionRate: number;
  series: StatsDayPoint[];
}

export interface ManagePromotion {
  id: number;
  titleRu: string;
  titleTj: string;
  titleEn: string;
  description: string | null;
  discountPercent: number | null;
  startsAt: string;
  endsAt: string | null;
  isPaid: boolean;
  isActive: boolean;
}

export interface UpsertPromotionPayload {
  titleRu: string;
  titleTj: string;
  titleEn: string;
  description: string | null;
  discountPercent: number | null;
  startsAt: string;
  endsAt: string | null;
  isActive: boolean;
}

export interface ManageReview {
  id: string;
  userNickname: string;
  ratingFood: number;
  ratingService: number;
  ratingAtmosphere: number;
  ratingPrice: number;
  ratingCleanliness: number;
  text: string | null;
  status: string;
  visitVerified: boolean;
  createdAt: string;
  replyText: string | null;
}

export const manageApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyManagedVenues: builder.query<ManageVenueListItem[], void>({
      query: () => '/api/v1/manage/venues',
      providesTags: ['Venue'],
    }),
    getManageVenue: builder.query<ManageVenueDetail, string>({
      query: (id) => `/api/v1/manage/venues/${id}`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id }],
    }),
    updateManageVenue: builder.mutation<void, { id: string; body: UpdateVenueProfilePayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/manage/venues/${id}`, method: 'PUT', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id }],
    }),
    updateManageMenu: builder.mutation<void, { id: string; categories: MenuCategoryUpsert[] }>({
      query: ({ id, categories }) => ({ url: `/api/v1/manage/venues/${id}/menu`, method: 'PUT', body: { categories } }),
    }),
    updateManageHours: builder.mutation<void, { id: string; hours: HoursUpsert[] }>({
      query: ({ id, hours }) => ({ url: `/api/v1/manage/venues/${id}/hours`, method: 'PUT', body: { hours } }),
    }),
    updateManageOccupancy: builder.mutation<void, { id: string; status: 'free' | 'busy' | 'full' }>({
      query: ({ id, status }) => ({ url: `/api/v1/manage/venues/${id}/occupancy`, method: 'PUT', body: { status } }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id }],
    }),
    getManageMedia: builder.query<ManageMedia[], string>({
      query: (id) => `/api/v1/manage/venues/${id}/media`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id: `media-${id}` }],
    }),
    uploadManageMedia: builder.mutation<ManageMedia[], { id: string; file: File }>({
      query: ({ id, file }) => {
        const formData = new FormData();
        formData.append('file', file);
        return { url: `/api/v1/manage/venues/${id}/media`, method: 'POST', body: formData };
      },
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `media-${id}` }],
    }),
    deleteManageMedia: builder.mutation<void, { id: string; mediaId: number }>({
      query: ({ id, mediaId }) => ({ url: `/api/v1/manage/venues/${id}/media/${mediaId}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `media-${id}` }],
    }),
    setManageCoverMedia: builder.mutation<void, { id: string; mediaId: number }>({
      query: ({ id, mediaId }) => ({ url: `/api/v1/manage/venues/${id}/media/${mediaId}/cover`, method: 'POST' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `media-${id}` }],
    }),
    getManageReviews: builder.query<ManageReview[], { id: string; status?: string }>({
      query: ({ id, status }) => ({ url: `/api/v1/manage/venues/${id}/reviews`, params: status ? { status } : undefined }),
      providesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `reviews-${id}` }],
    }),
    replyToManageReview: builder.mutation<void, { venueId: string; reviewId: string; text: string }>({
      query: ({ reviewId, text }) => ({ url: `/api/v1/manage/reviews/${reviewId}/reply`, method: 'POST', body: { text } }),
      invalidatesTags: (_r, _e, { venueId }) => [{ type: 'Venue', id: `reviews-${venueId}` }],
    }),
    getManageStats: builder.query<StatsSummary, { id: string; from?: string; to?: string; days?: number }>({
      query: ({ id, from, to, days }) => ({ url: `/api/v1/manage/venues/${id}/stats`, params: { from, to, days } }),
    }),
    getManageVacancies: builder.query<Vacancy[], string>({
      query: (id) => `/api/v1/manage/venues/${id}/vacancies`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id: `vacancies-${id}` }],
    }),
    createManageVacancy: builder.mutation<Vacancy, { id: string; body: UpsertVacancyPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/manage/venues/${id}/vacancies`, method: 'POST', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `vacancies-${id}` }],
    }),
    updateManageVacancy: builder.mutation<void, { id: string; vacancyId: number; body: UpsertVacancyPayload }>({
      query: ({ id, vacancyId, body }) => ({ url: `/api/v1/manage/venues/${id}/vacancies/${vacancyId}`, method: 'PUT', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `vacancies-${id}` }],
    }),
    deleteManageVacancy: builder.mutation<void, { id: string; vacancyId: number }>({
      query: ({ id, vacancyId }) => ({ url: `/api/v1/manage/venues/${id}/vacancies/${vacancyId}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `vacancies-${id}` }],
    }),
    getManageSubscription: builder.query<Subscription, string>({
      query: (id) => `/api/v1/manage/venues/${id}/subscription`,
    }),
    getManageCampaigns: builder.query<Campaign[], string>({
      query: (id) => `/api/v1/manage/venues/${id}/campaigns`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id: `campaigns-${id}` }],
    }),
    createManageCampaign: builder.mutation<Campaign, { id: string; body: CreateCampaignPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/manage/venues/${id}/campaigns`, method: 'POST', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `campaigns-${id}` }],
    }),
    cancelManageCampaign: builder.mutation<void, { id: string; campaignId: number }>({
      query: ({ id, campaignId }) => ({ url: `/api/v1/manage/venues/${id}/campaigns/${campaignId}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `campaigns-${id}` }],
    }),

    getManageBookings: builder.query<ManageBooking[], { id: string; status?: string }>({
      query: ({ id, status }) => ({ url: `/api/v1/manage/venues/${id}/bookings`, params: status ? { status } : undefined }),
      providesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `bookings-${id}` }],
    }),
    updateManageBookingStatus: builder.mutation<void, { id: string; bookingId: string; status: string }>({
      query: ({ id, bookingId, status }) => ({ url: `/api/v1/manage/venues/${id}/bookings/${bookingId}/status`, method: 'POST', body: { status } }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `bookings-${id}` }],
    }),

    getManageAvailabilityBlocks: builder.query<AvailabilityBlock[], string>({
      query: (id) => `/api/v1/manage/venues/${id}/availability-blocks`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id: `availability-${id}` }],
    }),
    createManageAvailabilityBlock: builder.mutation<AvailabilityBlock, { id: string; body: CreateAvailabilityBlockPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/manage/venues/${id}/availability-blocks`, method: 'POST', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `availability-${id}` }],
    }),
    deleteManageAvailabilityBlock: builder.mutation<void, { id: string; blockId: number }>({
      query: ({ id, blockId }) => ({ url: `/api/v1/manage/venues/${id}/availability-blocks/${blockId}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `availability-${id}` }],
    }),

    getManageBanquetRequests: builder.query<ManageBanquetRequest[], { id: string; status?: string }>({
      query: ({ id, status }) => ({ url: `/api/v1/manage/venues/${id}/banquet-requests`, params: status ? { status } : undefined }),
      providesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `banquets-${id}` }],
    }),
    updateManageBanquetRequestStatus: builder.mutation<void, { id: string; requestId: string; status: string }>({
      query: ({ id, requestId, status }) => ({ url: `/api/v1/manage/venues/${id}/banquet-requests/${requestId}/status`, method: 'POST', body: { status } }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `banquets-${id}` }],
    }),

    getManagePromotions: builder.query<ManagePromotion[], string>({
      query: (id) => `/api/v1/manage/venues/${id}/promotions`,
      providesTags: (_r, _e, id) => [{ type: 'Venue', id: `promotions-${id}` }],
    }),
    createManagePromotion: builder.mutation<ManagePromotion, { id: string; body: UpsertPromotionPayload }>({
      query: ({ id, body }) => ({ url: `/api/v1/manage/venues/${id}/promotions`, method: 'POST', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `promotions-${id}` }],
    }),
    updateManagePromotion: builder.mutation<void, { id: string; promotionId: number; body: UpsertPromotionPayload }>({
      query: ({ id, promotionId, body }) => ({ url: `/api/v1/manage/venues/${id}/promotions/${promotionId}`, method: 'PUT', body }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `promotions-${id}` }],
    }),
    deleteManagePromotion: builder.mutation<void, { id: string; promotionId: number }>({
      query: ({ id, promotionId }) => ({ url: `/api/v1/manage/venues/${id}/promotions/${promotionId}`, method: 'DELETE' }),
      invalidatesTags: (_r, _e, { id }) => [{ type: 'Venue', id: `promotions-${id}` }],
    }),
  }),
});

export const {
  useGetMyManagedVenuesQuery,
  useGetManageVenueQuery,
  useUpdateManageVenueMutation,
  useUpdateManageMenuMutation,
  useUpdateManageHoursMutation,
  useUpdateManageOccupancyMutation,
  useGetManageMediaQuery,
  useUploadManageMediaMutation,
  useDeleteManageMediaMutation,
  useSetManageCoverMediaMutation,
  useGetManageReviewsQuery,
  useReplyToManageReviewMutation,
  useGetManageStatsQuery,
  useGetManageVacanciesQuery,
  useCreateManageVacancyMutation,
  useUpdateManageVacancyMutation,
  useDeleteManageVacancyMutation,
  useGetManageSubscriptionQuery,
  useGetManageCampaignsQuery,
  useCreateManageCampaignMutation,
  useCancelManageCampaignMutation,
  useGetManageBookingsQuery,
  useUpdateManageBookingStatusMutation,
  useGetManageAvailabilityBlocksQuery,
  useCreateManageAvailabilityBlockMutation,
  useDeleteManageAvailabilityBlockMutation,
  useGetManageBanquetRequestsQuery,
  useUpdateManageBanquetRequestStatusMutation,
  useGetManagePromotionsQuery,
  useCreateManagePromotionMutation,
  useUpdateManagePromotionMutation,
  useDeleteManagePromotionMutation,
} = manageApi;

import { baseApi } from '../../api/baseApi';
import type { PagedResult } from '../catalog/venuesApi';

export interface MyReviewItem {
  id: string;
  venueId: string;
  venueName: string;
  venueCoverUrl: string | null;
  ratings: Ratings;
  text: string | null;
  purpose: string | null;
  visitVerified: boolean;
  status: 'published' | 'pending' | 'rejected';
  createdAt: string;
}

export interface Ratings {
  food: number;
  service: number;
  atmosphere: number;
  price: number;
  cleanliness: number;
}

export interface CreateReviewPayload {
  venueId: string;
  ratings: Ratings;
  text?: string;
  purpose?: string;
  tags?: string[];
  geo?: { lat: number; lng: number };
  mediaIds?: string[];
}

export interface ReviewCreatedResponse {
  id: string;
  visitVerified: boolean;
  status: 'published' | 'pending';
  createdAt: string;
}

export interface UploadedMedia {
  mediaId: string;
  url: string;
  thumbnailUrl: string | null;
}

export const reviewsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    createReview: builder.mutation<ReviewCreatedResponse, CreateReviewPayload>({
      query: ({ venueId, ...body }) => ({ url: `/api/v1/venues/${venueId}/reviews`, method: 'POST', body }),
      invalidatesTags: (_result, _error, arg) => [
        { type: 'VenueReviews', id: arg.venueId },
        { type: 'Venue', id: arg.venueId },
      ],
    }),
    uploadMedia: builder.mutation<UploadedMedia, { type: 'photo' | 'video' | 'voice'; file: File }>({
      query: ({ type, file }) => {
        const formData = new FormData();
        formData.append('type', type);
        formData.append('file', file);
        return { url: '/api/v1/media', method: 'POST', body: formData };
      },
    }),
    editReview: builder.mutation<void, { id: string; venueId: string; text?: string; ratings?: Ratings; tags?: string[] }>({
      query: ({ id, venueId: _venueId, ...body }) => ({ url: `/api/v1/reviews/${id}`, method: 'PATCH', body }),
      invalidatesTags: (_result, _error, arg) => [{ type: 'VenueReviews', id: arg.venueId }, { type: 'Venue', id: arg.venueId }],
    }),
    deleteReview: builder.mutation<void, { id: string; venueId: string }>({
      query: ({ id }) => ({ url: `/api/v1/reviews/${id}`, method: 'DELETE' }),
      invalidatesTags: (_result, _error, arg) => [{ type: 'VenueReviews', id: arg.venueId }, { type: 'Venue', id: arg.venueId }],
    }),
    likeReview: builder.mutation<{ likesCount: number; liked: boolean }, { id: string; venueId: string; like: boolean }>({
      query: ({ id, like }) => ({ url: `/api/v1/reviews/${id}/like`, method: like ? 'POST' : 'DELETE' }),
      invalidatesTags: (_result, _error, arg) => [{ type: 'VenueReviews', id: arg.venueId }],
    }),
    reportReview: builder.mutation<void, { id: string; reason: string }>({
      query: ({ id, reason }) => ({ url: `/api/v1/reviews/${id}/report`, method: 'POST', body: { reason } }),
    }),
    replyToReview: builder.mutation<void, { id: string; venueId: string; text: string }>({
      query: ({ id, text }) => ({ url: `/api/v1/reviews/${id}/reply`, method: 'POST', body: { text } }),
      invalidatesTags: (_result, _error, arg) => [{ type: 'VenueReviews', id: arg.venueId }],
    }),
    getMyReviews: builder.query<PagedResult<MyReviewItem>, { page?: number } | void>({
      query: (arg) => ({ url: '/api/v1/users/me/reviews', params: { page: arg?.page ?? 1 } }),
    }),
  }),
});

export const {
  useCreateReviewMutation,
  useUploadMediaMutation,
  useEditReviewMutation,
  useDeleteReviewMutation,
  useLikeReviewMutation,
  useReportReviewMutation,
  useReplyToReviewMutation,
  useGetMyReviewsQuery,
} = reviewsApi;

import { baseApi } from '../../api/baseApi';
import type { PagedResult, VenueListItem } from '../catalog/venuesApi';

export const favoritesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    toggleFavorite: builder.mutation<{ favorited: boolean }, { venueId: string; favorite: boolean }>({
      query: ({ venueId, favorite }) => ({ url: `/api/v1/venues/${venueId}/favorite`, method: favorite ? 'POST' : 'DELETE' }),
      invalidatesTags: (_result, _error, arg) => [{ type: 'Venue', id: arg.venueId }, 'Favorites'],
    }),
    getMyFavorites: builder.query<PagedResult<VenueListItem>, { page?: number } | void>({
      query: (arg) => ({ url: '/api/v1/users/me/favorites', params: { page: arg?.page ?? 1 } }),
      providesTags: ['Favorites'],
    }),
    addVisit: builder.mutation<{ verified: boolean }, { venueId: string; lat?: number; lng?: number }>({
      query: (body) => ({ url: '/api/v1/visits', method: 'POST', body }),
      invalidatesTags: ['Visits'],
    }),
    getMyVisits: builder.query<
      PagedResult<{ id: number; venueId: string; venueName: string; visitedAt: string; verified: boolean }>,
      { page?: number } | void
    >({
      query: (arg) => ({ url: '/api/v1/users/me/visits', params: { page: arg?.page ?? 1 } }),
      providesTags: ['Visits'],
    }),
  }),
});

export const { useToggleFavoriteMutation, useGetMyFavoritesQuery, useAddVisitMutation, useGetMyVisitsQuery } = favoritesApi;

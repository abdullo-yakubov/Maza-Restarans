import { baseApi } from '../../api/baseApi';

export interface PublicPromotion {
  id: number;
  venueId: string;
  venueName: string;
  titleRu: string;
  titleTj: string;
  titleEn: string;
  description: string | null;
  discountPercent: number | null;
  startsAt: string;
  endsAt: string | null;
}

export const promotionsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getPromotionsByVenue: builder.query<PublicPromotion[], string>({
      query: (venueId) => ({ url: '/api/v1/promotions', params: { venueId } }),
      providesTags: (_r, _e, venueId) => [{ type: 'Promotion', id: venueId }],
    }),
  }),
});

export const { useGetPromotionsByVenueQuery } = promotionsApi;

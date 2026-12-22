import { baseApi } from '../../api/baseApi';

export interface PriceHistoryPoint {
  date: string;
  avgCheck: number;
}

export const priceHistoryApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getVenuePriceHistory: builder.query<{ points: PriceHistoryPoint[] }, string>({
      query: (id) => `/api/v1/venues/${id}/price-history`,
    }),
  }),
});

export const { useGetVenuePriceHistoryQuery } = priceHistoryApi;

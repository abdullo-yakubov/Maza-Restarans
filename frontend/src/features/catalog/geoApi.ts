import { baseApi } from '../../api/baseApi';

export interface City {
  id: number;
  nameRu: string;
  nameTj: string;
  nameEn: string;
}

export interface District {
  id: number;
  cityId: number;
  nameRu: string;
  nameTj: string;
  nameEn: string;
}

export const geoApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getCities: builder.query<City[], void>({
      query: () => '/api/v1/cities',
    }),
    getDistricts: builder.query<District[], number | void>({
      query: (cityId) => ({ url: '/api/v1/districts', params: cityId ? { cityId } : undefined }),
    }),
  }),
});

export const { useGetCitiesQuery, useGetDistrictsQuery } = geoApi;

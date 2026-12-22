import { baseApi } from '../../api/baseApi';

export interface CollectionSummary {
  id: number;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  type: string;
}

export interface CollectionVenue {
  id: string;
  name: string;
  categoryCode: string;
  ratingOverall: number;
  reviewsCount: number;
  coverUrl: string | null;
}

export interface CollectionDetail extends CollectionSummary {
  venues: CollectionVenue[];
}

export const collectionsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getCollections: builder.query<CollectionSummary[], void>({
      query: () => '/api/v1/collections',
      providesTags: ['Collection'],
    }),
    getCollectionById: builder.query<CollectionDetail, number>({
      query: (id) => `/api/v1/collections/${id}`,
      providesTags: (_r, _e, id) => [{ type: 'Collection', id }],
    }),
  }),
});

export const { useGetCollectionsQuery, useGetCollectionByIdQuery } = collectionsApi;

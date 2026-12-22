import { baseApi } from '../../api/baseApi';

export interface GiftCertificate {
  id: string;
  recipientPhone: string;
  amount: number;
  code: string;
  status: string;
  createdAt: string;
}

export interface CreateGiftCertificatePayload {
  recipientPhone: string;
  amount: number;
}

export const giftsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyGiftCertificates: builder.query<GiftCertificate[], void>({
      query: () => '/api/v1/gift-certificates/me',
      providesTags: ['GiftCertificate'],
    }),
    createGiftCertificate: builder.mutation<GiftCertificate, CreateGiftCertificatePayload>({
      query: (body) => ({ url: '/api/v1/gift-certificates', method: 'POST', body }),
      invalidatesTags: ['GiftCertificate'],
    }),
  }),
});

export const { useGetMyGiftCertificatesQuery, useCreateGiftCertificateMutation } = giftsApi;

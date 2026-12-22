import { baseApi } from '../../api/baseApi';

export interface PointTransaction {
  id: number;
  amount: number;
  type: string;
  refId: string | null;
  createdAt: string;
}

export interface LoyaltyAccount {
  pointsBalance: number;
  recentTransactions: PointTransaction[];
}

export interface ScanReceiptPayload {
  qrOrReceipt: string;
  venueId: string;
}

export const loyaltyApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyLoyaltyAccount: builder.query<LoyaltyAccount, void>({
      query: () => '/api/v1/loyalty/me',
      providesTags: ['Loyalty'],
    }),
    scanReceipt: builder.mutation<LoyaltyAccount, ScanReceiptPayload>({
      query: (body) => ({ url: '/api/v1/loyalty/scan', method: 'POST', body }),
      invalidatesTags: ['Loyalty'],
    }),
  }),
});

export const { useGetMyLoyaltyAccountQuery, useScanReceiptMutation } = loyaltyApi;

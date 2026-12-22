import { baseApi } from '../../api/baseApi';

export interface CreateBookingPayload {
  venueId: string;
  date: string; // YYYY-MM-DD
  time: string; // HH:mm
  guests: number;
  note?: string;
  requestPrepayment?: boolean;
  prepaymentAmount?: number;
  pointsToRedeem?: number;
}

export interface BookingCreatedResponse {
  id: string;
  status: string;
  prepaymentAmount: number | null;
  createdAt: string;
}

export interface Booking {
  id: string;
  venueId: string;
  venueName: string;
  date: string;
  time: string;
  guests: number;
  status: 'pending' | 'confirmed' | 'seated' | 'completed' | 'cancelled' | 'no_show';
  prepaymentAmount: number | null;
  paymentStatus: string | null;
  note: string | null;
  createdAt: string;
}

export interface CreateBanquetPayload {
  venueId: string;
  occasion: string;
  guests: number;
  date: string;
  budget?: number;
  needs?: string[];
}

export interface BanquetRequest {
  id: string;
  venueId: string;
  venueName: string;
  occasion: string;
  guests: number;
  eventDate: string;
  budget: number | null;
  needs: string[];
  status: 'pending' | 'confirmed' | 'rejected' | 'cancelled';
  createdAt: string;
}

export const bookingsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    createBooking: builder.mutation<BookingCreatedResponse, CreateBookingPayload>({
      query: (body) => ({ url: '/api/v1/bookings', method: 'POST', body }),
      invalidatesTags: ['Booking'],
    }),
    getMyBookings: builder.query<Booking[], void>({
      query: () => '/api/v1/bookings/me',
      providesTags: ['Booking'],
    }),
    cancelBooking: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/bookings/${id}/cancel`, method: 'POST' }),
      invalidatesTags: ['Booking'],
    }),
    createBanquetRequest: builder.mutation<{ id: string }, CreateBanquetPayload>({
      query: (body) => ({ url: '/api/v1/banquets', method: 'POST', body }),
      invalidatesTags: ['BanquetRequest'],
    }),
    getMyBanquetRequests: builder.query<BanquetRequest[], void>({
      query: () => '/api/v1/banquets/me',
      providesTags: ['BanquetRequest'],
    }),
  }),
});

export const {
  useCreateBookingMutation,
  useGetMyBookingsQuery,
  useCancelBookingMutation,
  useCreateBanquetRequestMutation,
  useGetMyBanquetRequestsQuery,
} = bookingsApi;

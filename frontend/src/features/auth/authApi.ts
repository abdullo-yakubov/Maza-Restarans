import { baseApi } from '../../api/baseApi';
import type { AuthUser } from './authSlice';

export interface OtpRequestPayload {
  phone: string;
}

export interface OtpVerifyPayload {
  phone: string;
  code: string;
}

export interface TokenResponse {
  accessToken: string;
  expiresIn: number;
  user: AuthUser;
}

export interface MeResponse {
  id: string;
  phone: string;
  email: string | null;
  nickname: string;
  avatarUrl: string | null;
  level: number;
  isExpert: boolean;
  locale: string;
  theme: string;
  defaultCityId: number | null;
  status: string;
}

export interface UpdateMePayload {
  nickname?: string;
  avatarUrl?: string;
  locale?: string;
  theme?: string;
  defaultCityId?: number;
}

export interface PreferencesPayload {
  cuisineIds: number[];
  spicyLevel?: number | null;
  budgetMin?: number | null;
  budgetMax?: number | null;
  allergies: string[];
}

export interface ExpertVerificationStatus {
  id: number;
  status: string;
  comment: string | null;
  createdAt: string;
  reviewedAt: string | null;
}

/** Raw payload handed to the `data-onauth` callback by the Telegram Login Widget script. */
export interface TelegramAuthPayload {
  id: number;
  first_name?: string;
  last_name?: string;
  username?: string;
  photo_url?: string;
  auth_date: number;
  hash: string;
}

export const authApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    requestOtp: builder.mutation<{ ttlSeconds: number }, OtpRequestPayload>({
      query: (body) => ({ url: '/api/v1/auth/otp/request', method: 'POST', body }),
    }),
    verifyOtp: builder.mutation<TokenResponse, OtpVerifyPayload>({
      query: (body) => ({ url: '/api/v1/auth/otp/verify', method: 'POST', body }),
    }),
    refresh: builder.mutation<TokenResponse, void>({
      query: () => ({ url: '/api/v1/auth/refresh', method: 'POST' }),
    }),
    logout: builder.mutation<void, void>({
      query: () => ({ url: '/api/v1/auth/logout', method: 'POST' }),
    }),
    getMe: builder.query<MeResponse, void>({
      query: () => '/api/v1/users/me',
    }),
    updateMe: builder.mutation<void, UpdateMePayload>({
      query: (body) => ({ url: '/api/v1/users/me', method: 'PATCH', body }),
    }),
    getPreferences: builder.query<PreferencesPayload, void>({
      query: () => '/api/v1/users/me/preferences',
    }),
    updatePreferences: builder.mutation<void, PreferencesPayload>({
      query: (body) => ({ url: '/api/v1/users/me/preferences', method: 'PUT', body }),
    }),
    deleteMe: builder.mutation<void, void>({
      query: () => ({ url: '/api/v1/users/me', method: 'DELETE' }),
    }),
    getExpertVerificationStatus: builder.query<ExpertVerificationStatus | null, void>({
      query: () => '/api/v1/users/me/expert-verification',
    }),
    submitExpertVerification: builder.mutation<ExpertVerificationStatus, { comment?: string; documentsUrl?: string }>({
      query: (body) => ({ url: '/api/v1/users/me/expert-verification', method: 'POST', body }),
    }),
    oauthLogin: builder.mutation<TokenResponse, { provider: string; idToken: string }>({
      query: ({ provider, idToken }) => ({
        url: `/api/v1/auth/oauth/${provider}`,
        method: 'POST',
        body: { idToken },
      }),
    }),
    // Telegram's Login Widget doesn't issue an idToken string — it hands back discrete fields
    // (id, first_name, username, auth_date, hash, ...) which the backend verifies via HMAC.
    // See backend Maza.Api/Contracts/Auth/AuthDtos.cs OAuthLoginDto.Telegram.
    loginWithTelegram: builder.mutation<TokenResponse, TelegramAuthPayload>({
      query: (telegram) => ({
        url: '/api/v1/auth/oauth/telegram',
        method: 'POST',
        body: { telegram },
      }),
    }),
    uploadAvatar: builder.mutation<{ url: string }, File>({
      query: (file) => {
        const formData = new FormData();
        formData.append('type', 'photo');
        formData.append('file', file);
        return { url: '/api/v1/media', method: 'POST', body: formData };
      },
    }),
  }),
});

export const {
  useRequestOtpMutation,
  useVerifyOtpMutation,
  useRefreshMutation,
  useLogoutMutation,
  useGetMeQuery,
  useUpdateMeMutation,
  useGetPreferencesQuery,
  useUpdatePreferencesMutation,
  useDeleteMeMutation,
  useGetExpertVerificationStatusQuery,
  useSubmitExpertVerificationMutation,
  useOauthLoginMutation,
  useLoginWithTelegramMutation,
  useUploadAvatarMutation,
} = authApi;

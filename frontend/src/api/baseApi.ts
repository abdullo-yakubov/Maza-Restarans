import { createApi, fetchBaseQuery, type BaseQueryFn, type FetchArgs, type FetchBaseQueryError } from '@reduxjs/toolkit/query/react';
import type { RootState } from '../app/store';
import { accessTokenRefreshed, loggedOut, type AuthUser } from '../features/auth/authSlice';
import { ANALYTICS_SESSION_HEADER, getAnalyticsSessionId } from './analyticsSession';

const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080';

function serializeParams(params: Record<string, unknown>): string {
  const search = new URLSearchParams();
  for (const [key, value] of Object.entries(params)) {
    if (value === undefined || value === null) continue;
    if (Array.isArray(value)) {
      value.forEach((v) => search.append(key, String(v)));
    } else {
      search.append(key, String(value));
    }
  }
  return search.toString();
}

const rawBaseQuery = fetchBaseQuery({
  baseUrl,
  credentials: 'include',
  paramsSerializer: serializeParams,
  prepareHeaders: (headers, { getState }) => {
    const token = (getState() as RootState).auth.accessToken;
    if (token) {
      headers.set('Authorization', `Bearer ${token}`);
    }
    const locale = localStorage.getItem('maza-locale');
    if (locale) {
      headers.set('Accept-Language', locale);
    }
    headers.set(ANALYTICS_SESSION_HEADER, getAnalyticsSessionId());
    return headers;
  },
});

let refreshPromise: Promise<{ data?: unknown; error?: FetchBaseQueryError }> | null = null;

const REFRESH_URL = '/api/v1/auth/refresh';

const baseQueryWithReauth: BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError> = async (args, api, extraOptions) => {
  let result = await rawBaseQuery(args, api, extraOptions);

  const requestUrl = typeof args === 'string' ? args : args.url;
  if (result.error?.status === 401 && requestUrl !== REFRESH_URL) {
    if (!refreshPromise) {
      refreshPromise = Promise.resolve(rawBaseQuery({ url: '/api/v1/auth/refresh', method: 'POST' }, api, extraOptions)).finally(() => {
        refreshPromise = null;
      });
    }

    const refreshResult = await refreshPromise;

    if (refreshResult.data) {
      const data = refreshResult.data as { accessToken: string; user: AuthUser };
      api.dispatch(accessTokenRefreshed({ accessToken: data.accessToken, user: data.user }));
      result = await rawBaseQuery(args, api, extraOptions);
    } else {
      api.dispatch(loggedOut());
    }
  }

  return result;
};

export const baseApi = createApi({
  reducerPath: 'api',
  baseQuery: baseQueryWithReauth,
  tagTypes: [
    'Venue',
    'VenueReviews',
    'Review',
    'Favorites',
    'Visits',
    'Booking',
    'BanquetRequest',
    'ModerationQueue',
    'Dictionary',
    'Collection',
    'Banner',
    'Subscription',
    'Campaign',
    'ExpertVerification',
    'Translation',
    'FeatureFlag',
    'Loyalty',
    'Following',
    'GiftCertificate',
    'VotingRoom',
    'Promotion',
    'FilterPreset',
  ],
  endpoints: () => ({}),
});

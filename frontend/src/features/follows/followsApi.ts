import { baseApi } from '../../api/baseApi';

export interface FollowedUser {
  id: string;
  nickname: string;
  avatarUrl: string | null;
  isExpert: boolean;
}

export const followsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyFollowing: builder.query<FollowedUser[], void>({
      query: () => '/api/v1/users/me/following',
      providesTags: ['Following'],
    }),
    followUser: builder.mutation<void, string>({
      query: (userId) => ({ url: `/api/v1/users/${userId}/follow`, method: 'POST' }),
      invalidatesTags: ['Following'],
    }),
    unfollowUser: builder.mutation<void, string>({
      query: (userId) => ({ url: `/api/v1/users/${userId}/follow`, method: 'DELETE' }),
      invalidatesTags: ['Following'],
    }),
  }),
});

export const { useGetMyFollowingQuery, useFollowUserMutation, useUnfollowUserMutation } = followsApi;

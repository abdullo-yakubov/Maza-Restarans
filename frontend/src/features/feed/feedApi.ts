import { baseApi } from '../../api/baseApi';

export interface FeedVideoItem {
  id: string;
  videoUrl: string;
  thumbnailUrl: string | null;
  venueId: string;
  venueName: string;
  venueCategoryCode: string;
  venueRatingOverall: number;
  venueAvgCheck: number | null;
  venueIsVerified: boolean;
  venueOpenNow: boolean;
  sourceType: 'venue' | 'review';
  reviewerNickname: string | null;
  reviewTextSnippet: string | null;
}

export interface FeedPageResult {
  items: FeedVideoItem[];
  nextCursor: string | null;
}

export const feedApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getFeedVideos: builder.query<FeedPageResult, { cursor?: string | null; pageSize?: number } | void>({
      query: (arg) => ({
        url: '/api/v1/feed/videos',
        params: { cursor: arg?.cursor ?? undefined, pageSize: arg?.pageSize ?? 20 },
      }),
      // Cache key ignores the cursor so consecutive "load more" calls append into one cache
      // entry instead of starting a fresh list each time (same merge pattern as venuesApi).
      serializeQueryArgs: ({ endpointName }) => endpointName,
      merge: (currentCache, newPage, { arg }) => {
        if (!arg || !arg.cursor) {
          return newPage;
        }
        return { ...newPage, items: [...currentCache.items, ...newPage.items] };
      },
      forceRefetch: ({ currentArg, previousArg }) => currentArg?.cursor !== previousArg?.cursor,
    }),
    trackFeedView: builder.mutation<void, string>({
      query: (id) => ({ url: `/api/v1/feed/videos/${id}/view`, method: 'POST' }),
    }),
  }),
});

export const { useGetFeedVideosQuery, useTrackFeedViewMutation } = feedApi;

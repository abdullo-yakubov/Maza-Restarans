import { baseApi } from '../../api/baseApi';

export interface VotingRoomCreated {
  shareCode: string;
}

export interface VotingCandidateResult {
  venueId: string;
  venueName: string;
  votesFor: number;
  votesAgainst: number;
  categoryCode: string | null;
  priceLevel: number | null;
  ratingOverall: number;
  coverUrl: string | null;
  isHalal: boolean;
}

export interface VotingResult {
  shareCode: string;
  status: string;
  candidates: VotingCandidateResult[];
}

export const votingApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    createVotingRoom: builder.mutation<VotingRoomCreated, { venueIds: string[] }>({
      query: (body) => ({ url: '/api/v1/voting-rooms', method: 'POST', body }),
    }),
    castVote: builder.mutation<void, { code: string; venueId: string; vote: boolean }>({
      query: ({ code, venueId, vote }) => ({ url: `/api/v1/voting-rooms/${code}/vote`, method: 'POST', body: { venueId, vote } }),
      invalidatesTags: (_r, _e, { code }) => [{ type: 'VotingRoom', id: code }],
    }),
    getVotingResult: builder.query<VotingResult, string>({
      query: (code) => `/api/v1/voting-rooms/${code}/result`,
      providesTags: (_r, _e, code) => [{ type: 'VotingRoom', id: code }],
    }),
  }),
});

export const { useCreateVotingRoomMutation, useCastVoteMutation, useGetVotingResultQuery } = votingApi;

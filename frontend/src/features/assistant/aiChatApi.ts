import { baseApi } from '../../api/baseApi';
import type { VenueListItem } from '../catalog/venuesApi';

export interface ChatHistoryMessage {
  role: 'user' | 'assistant';
  content: string;
}

export interface AiChatRequest {
  message: string;
  history: ChatHistoryMessage[];
  lat?: number;
  lng?: number;
  budget?: number;
  locale?: string;
}

export interface AiChatResponse {
  reply: string;
  venues: VenueListItem[];
}

interface SuggestApiResponse {
  suggestions: VenueListItem[];
  filters: Record<string, unknown>;
  explanation: string;
}

export const aiChatApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    aiChat: builder.mutation<AiChatResponse, AiChatRequest>({
      query: ({ message, lat, lng, budget, locale }) => ({
        url: '/api/v1/assistant/suggest',
        method: 'POST',
        body: { query: message, lat, lng, budget, locale },
      }),
      transformResponse: (res: SuggestApiResponse): AiChatResponse => ({
        reply: res.explanation,
        venues: res.suggestions,
      }),
    }),
    aiSurprise: builder.mutation<VenueListItem | null, { lat?: number; lng?: number }>({
      query: ({ lat, lng }) => ({
        url: '/api/v1/assistant/surprise',
        method: 'POST',
        body: { lat, lng },
      }),
    }),
  }),
});

export const { useAiChatMutation, useAiSurpriseMutation } = aiChatApi;

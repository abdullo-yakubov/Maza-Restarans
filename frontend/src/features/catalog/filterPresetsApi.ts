import { baseApi } from '../../api/baseApi';

export interface FilterPreset {
  id: number;
  name: string;
  filtersJson: string;
  createdAt: string;
}

export const filterPresetsApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyFilterPresets: builder.query<FilterPreset[], void>({
      query: () => '/api/v1/filter-presets',
      providesTags: ['FilterPreset'],
    }),
    createFilterPreset: builder.mutation<FilterPreset, { name: string; filtersJson: string }>({
      query: (body) => ({ url: '/api/v1/filter-presets', method: 'POST', body }),
      invalidatesTags: ['FilterPreset'],
    }),
    deleteFilterPreset: builder.mutation<void, number>({
      query: (id) => ({ url: `/api/v1/filter-presets/${id}`, method: 'DELETE' }),
      invalidatesTags: ['FilterPreset'],
    }),
  }),
});

export const {
  useGetMyFilterPresetsQuery,
  useCreateFilterPresetMutation,
  useDeleteFilterPresetMutation,
} = filterPresetsApi;

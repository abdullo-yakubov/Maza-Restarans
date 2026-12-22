import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

export type VenueSort = 'popularity' | 'price_asc' | 'price_desc' | 'new' | 'distance' | 'rating';

export interface GeoFilter {
  lat: number | null;
  lng: number | null;
  radius: number | null;
}

export interface FiltersState {
  q: string;
  category: string | null;
  cuisines: string[];
  priceLevel: number | null;
  minPrice: number | null;
  maxPrice: number | null;
  ratingMin: number | null;
  features: string[];
  purpose: string | null;
  dish: string | null;
  halal: boolean | null;
  hasAlcohol: boolean | null;
  districtId: number | null;
  openNow: boolean | null;
  isRamadanMenu: boolean | null;
  sort: VenueSort;
  geo: GeoFilter;
  page: number;
}

export const initialFiltersState: FiltersState = {
  q: '',
  category: null,
  cuisines: [],
  priceLevel: null,
  minPrice: null,
  maxPrice: null,
  ratingMin: null,
  features: [],
  purpose: null,
  dish: null,
  halal: null,
  hasAlcohol: null,
  districtId: null,
  openNow: null,
  isRamadanMenu: null,
  sort: 'popularity',
  geo: { lat: null, lng: null, radius: null },
  page: 1,
};

const filtersSlice = createSlice({
  name: 'filters',
  initialState: initialFiltersState,
  reducers: {
    filtersReplaced(_state, action: PayloadAction<FiltersState>) {
      return action.payload;
    },
    filterChanged(state, action: PayloadAction<Partial<FiltersState>>) {
      Object.assign(state, action.payload);
      if (!('page' in action.payload)) {
        state.page = 1;
      }
    },
    toggleArrayValue(state, action: PayloadAction<{ key: 'cuisines' | 'features'; value: string }>) {
      const { key, value } = action.payload;
      const arr = state[key];
      state[key] = arr.includes(value) ? arr.filter((v) => v !== value) : [...arr, value];
      state.page = 1;
    },
    pageChanged(state, action: PayloadAction<number>) {
      state.page = action.payload;
    },
    filtersReset() {
      return initialFiltersState;
    },
    geoSet(state, action: PayloadAction<GeoFilter>) {
      state.geo = action.payload;
      state.page = 1;
    },
  },
});

export const { filtersReplaced, filterChanged, toggleArrayValue, pageChanged, filtersReset, geoSet } = filtersSlice.actions;
export default filtersSlice.reducer;

export function countActiveFilters(f: FiltersState): number {
  let count = 0;
  if (f.category) count += 1;
  count += f.cuisines.length;
  if (f.priceLevel != null) count += 1;
  if (f.minPrice != null || f.maxPrice != null) count += 1;
  if (f.ratingMin != null) count += 1;
  count += f.features.length;
  if (f.purpose) count += 1;
  if (f.dish) count += 1;
  if (f.halal) count += 1;
  if (f.hasAlcohol) count += 1;
  if (f.districtId != null) count += 1;
  if (f.openNow) count += 1;
  if (f.isRamadanMenu) count += 1;
  return count;
}

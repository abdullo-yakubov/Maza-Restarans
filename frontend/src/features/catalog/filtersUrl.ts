import { initialFiltersState, type FiltersState, type VenueSort } from './filtersSlice';

const SORTS: VenueSort[] = ['popularity', 'price_asc', 'price_desc', 'new', 'distance', 'rating'];

export function filtersToSearchParams(filters: FiltersState): URLSearchParams {
  const params = new URLSearchParams();
  if (filters.q) params.set('q', filters.q);
  if (filters.category) params.set('category', filters.category);
  filters.cuisines.forEach((c) => params.append('cuisine', c));
  if (filters.priceLevel != null) params.set('priceLevel', String(filters.priceLevel));
  if (filters.minPrice != null) params.set('minPrice', String(filters.minPrice));
  if (filters.maxPrice != null) params.set('maxPrice', String(filters.maxPrice));
  if (filters.ratingMin != null) params.set('ratingMin', String(filters.ratingMin));
  filters.features.forEach((f) => params.append('features', f));
  if (filters.purpose) params.set('purpose', filters.purpose);
  if (filters.dish) params.set('dish', filters.dish);
  if (filters.halal != null) params.set('halal', String(filters.halal));
  if (filters.openNow != null) params.set('openNow', String(filters.openNow));
  if (filters.sort !== 'popularity') params.set('sort', filters.sort);
  if (filters.geo.lat != null) params.set('lat', String(filters.geo.lat));
  if (filters.geo.lng != null) params.set('lng', String(filters.geo.lng));
  if (filters.geo.radius != null) params.set('radius', String(filters.geo.radius));
  if (filters.page > 1) params.set('page', String(filters.page));
  return params;
}

export function searchParamsToFilters(params: URLSearchParams): FiltersState {
  const sort = params.get('sort');
  const halal = params.get('halal');
  const openNow = params.get('openNow');
  const lat = params.get('lat');
  const lng = params.get('lng');
  const radius = params.get('radius');

  return {
    ...initialFiltersState,
    q: params.get('q') ?? '',
    category: params.get('category'),
    cuisines: params.getAll('cuisine'),
    priceLevel: params.has('priceLevel') ? Number(params.get('priceLevel')) : null,
    minPrice: params.has('minPrice') ? Number(params.get('minPrice')) : null,
    maxPrice: params.has('maxPrice') ? Number(params.get('maxPrice')) : null,
    ratingMin: params.has('ratingMin') ? Number(params.get('ratingMin')) : null,
    features: params.getAll('features'),
    purpose: params.get('purpose'),
    dish: params.get('dish'),
    halal: halal != null ? halal === 'true' : null,
    openNow: openNow != null ? openNow === 'true' : null,
    sort: sort && SORTS.includes(sort as VenueSort) ? (sort as VenueSort) : 'popularity',
    geo: {
      lat: lat != null ? Number(lat) : null,
      lng: lng != null ? Number(lng) : null,
      radius: radius != null ? Number(radius) : null,
    },
    page: params.has('page') ? Number(params.get('page')) : 1,
  };
}

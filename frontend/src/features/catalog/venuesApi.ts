import { baseApi } from '../../api/baseApi';
import type { FiltersState } from './filtersSlice';

export interface VenueListItem {
  id: string;
  name: string;
  categoryCode: string;
  priceLevel: number | null;
  avgCheck: number | null;
  ratingOverall: number;
  reviewsCount: number;
  distanceMeters: number | null;
  isHalal: boolean;
  isVerified: boolean;
  isNew?: boolean;
  isFavorited?: boolean;
  coverUrl: string | null;
  openNow: boolean;
  cuisineCodes: string[];
  featureCodes: string[];
  occupancyStatus: 'free' | 'busy' | 'full' | null;
  isSecretGuestVerified: boolean;
}

export interface PagedResult<T> {
  totalCount: number;
  page: number;
  pageSize: number;
  items: T[];
}

export interface RatingBreakdown {
  food: number;
  service: number;
  atmosphere: number;
  price: number;
  cleanliness: number;
}

export interface VenueMedia {
  id: number;
  type: string;
  url: string;
  isCover: boolean;
  sortOrder: number;
}

export interface VenueHours {
  weekday: number;
  openTime: string;
  closeTime: string;
  isRamadan: boolean;
}

export interface VenueFeature {
  code: string;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  icon: string | null;
}

export interface VenueCuisine {
  code: string;
  nameRu: string;
  nameTj: string;
  nameEn: string;
}

export interface VenueDetail {
  id: string;
  name: string;
  categoryCode: string;
  description: string | null;
  address: string | null;
  lat: number | null;
  lng: number | null;
  avgCheck: number | null;
  priceLevel: number | null;
  phone: string | null;
  isHalal: boolean;
  hasAlcohol: boolean;
  isVerified: boolean;
  capacity: number | null;
  pricesMatchMenuScore: number | null;
  portionsMatchPhotoScore: number | null;
  ratingOverall: number;
  reviewsCount: number;
  ratings: RatingBreakdown;
  media: VenueMedia[];
  hours: VenueHours[];
  openNow: boolean;
  features: VenueFeature[];
  cuisines: VenueCuisine[];
  occupancyStatus: 'free' | 'busy' | 'full' | null;
  isSecretGuestVerified: boolean;
}

export interface MenuItem {
  id: string;
  name: string;
  description: string | null;
  price: number;
  photoUrl: string | null;
  dishCode: string | null;
  isHalal: boolean;
}

export interface MenuCategory {
  categoryId: number;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  items: MenuItem[];
}

export interface ReviewItem {
  id: string;
  user: { nickname: string; avatarUrl: string | null; isExpert: boolean };
  ratings: RatingBreakdown;
  text: string | null;
  tags: string[];
  purpose: string | null;
  mediaUrls: string[];
  likesCount: number;
  likedByMe: boolean;
  visitVerified: boolean;
  createdAt: string;
  reply: { text: string; createdAt: string } | null;
}

export interface AvailabilitySlot {
  time: string;
  available: boolean;
}

export interface VenueAvailability {
  date: string;
  slots: AvailabilitySlot[];
}

export interface MapPoint {
  id: string;
  name: string;
  lat: number;
  lng: number;
  categoryCode: string;
  priceLevel: number | null;
  ratingOverall: number;
  isVerified: boolean;
}

function buildListParams(filters: FiltersState) {
  const params: Record<string, unknown> = {
    q: filters.q || undefined,
    category: filters.category || undefined,
    cuisine: filters.cuisines.length ? filters.cuisines : undefined,
    priceLevel: filters.priceLevel ?? undefined,
    minPrice: filters.minPrice ?? undefined,
    maxPrice: filters.maxPrice ?? undefined,
    ratingMin: filters.ratingMin ?? undefined,
    features: filters.features.length ? filters.features : undefined,
    purpose: filters.purpose || undefined,
    dish: filters.dish || undefined,
    halal: filters.halal ?? undefined,
    hasAlcohol: filters.hasAlcohol ?? undefined,
    district: filters.districtId ?? undefined,
    openNow: filters.openNow ?? undefined,
    isRamadanMenu: filters.isRamadanMenu ?? undefined,
    sort: filters.sort,
    lat: filters.geo.lat ?? undefined,
    lng: filters.geo.lng ?? undefined,
    radius: filters.geo.radius ?? undefined,
    page: filters.page,
    pageSize: 20,
  };
  return params;
}

export const venuesApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getVenues: builder.query<PagedResult<VenueListItem>, FiltersState>({
      query: (filters) => ({ url: '/api/v1/venues', params: buildListParams(filters) }),
      // Cache key excludes `page` so that changing any other filter starts a fresh query,
      // while page increments (infinite scroll) reuse the same entry and get merged below.
      serializeQueryArgs: ({ endpointName, queryArgs }) => {
        const { page: _page, ...rest } = queryArgs;
        return `${endpointName}-${JSON.stringify(rest)}`;
      },
      merge: (currentCache, newItems, { arg }) => {
        if (arg.page <= 1) {
          return newItems;
        }
        return { ...newItems, items: [...currentCache.items, ...newItems.items] };
      },
      forceRefetch: ({ currentArg, previousArg }) => JSON.stringify(currentArg) !== JSON.stringify(previousArg),
    }),
    getVenuesMap: builder.query<
      { points: MapPoint[]; total: number },
      { bbox: { minLat: number; minLng: number; maxLat: number; maxLng: number }; filters: FiltersState }
    >({
      query: ({ bbox, filters }) => ({
        url: '/api/v1/venues/map',
        params: {
          minLat: bbox.minLat,
          minLng: bbox.minLng,
          maxLat: bbox.maxLat,
          maxLng: bbox.maxLng,
          category: filters.category || undefined,
          cuisine: filters.cuisines.length ? filters.cuisines : undefined,
          priceLevel: filters.priceLevel ?? undefined,
          ratingMin: filters.ratingMin ?? undefined,
          purpose: filters.purpose || undefined,
          features: filters.features.length ? filters.features : undefined,
          dish: filters.dish || undefined,
          halal: filters.halal ?? undefined,
          hasAlcohol: filters.hasAlcohol ?? undefined,
          openNow: filters.openNow ?? undefined,
          isRamadanMenu: filters.isRamadanMenu ?? undefined,
        },
      }),
    }),
    getVenueById: builder.query<VenueDetail, string>({
      query: (id) => `/api/v1/venues/${id}`,
      providesTags: (_result, _error, id) => [{ type: 'Venue', id }],
    }),
    getVenueMenu: builder.query<MenuCategory[], string>({
      query: (id) => `/api/v1/venues/${id}/menu`,
    }),
    getVenueReviews: builder.query<PagedResult<ReviewItem>, { id: string; sort?: 'helpful' | 'new'; page?: number }>({
      query: ({ id, sort = 'new', page = 1 }) => ({ url: `/api/v1/venues/${id}/reviews`, params: { sort, page } }),
      providesTags: (_result, _error, arg) => [{ type: 'VenueReviews', id: arg.id }],
    }),
    getVenueAvailability: builder.query<VenueAvailability, { id: string; date: string }>({
      query: ({ id, date }) => ({ url: `/api/v1/venues/${id}/availability`, params: { date } }),
      providesTags: (_result, _error, arg) => [{ type: 'Venue', id: `availability-${arg.id}` }],
    }),
  }),
});

export const {
  useGetVenuesQuery,
  useGetVenuesMapQuery,
  useGetVenueByIdQuery,
  useGetVenueMenuQuery,
  useGetVenueReviewsQuery,
  useGetVenueAvailabilityQuery,
} = venuesApi;

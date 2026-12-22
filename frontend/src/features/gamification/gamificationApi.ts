import { baseApi } from '../../api/baseApi';

export interface Badge {
  code: string;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  icon: string;
  awardedAt: string;
  descriptionRu: string | null;
  descriptionTj: string | null;
  descriptionEn: string | null;
}

export interface GastroPassportItem {
  dishId: number;
  code: string;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  unlockedAt: string;
}

export interface GastroPassportCatalogItem {
  dishId: number;
  code: string;
  nameRu: string;
  nameTj: string;
  nameEn: string;
  isUnlocked: boolean;
  unlockedAt: string | null;
}

export interface LevelProgress {
  level: number;
  xp: number;
  xpIntoLevel: number;
  xpForNextLevel: number;
}

export interface Passport {
  badges: Badge[];
  dishes: GastroPassportItem[];
  dishCatalog: GastroPassportCatalogItem[];
  level: LevelProgress;
}

export const gamificationApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getMyPassport: builder.query<Passport, void>({
      query: () => '/api/v1/users/me/passport',
    }),
  }),
});

export const { useGetMyPassportQuery } = gamificationApi;

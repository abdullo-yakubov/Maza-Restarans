export const CATEGORIES = ['restaurant', 'teahouse', 'banquet_hall', 'recreation', 'cafe', 'bakery', 'fastfood'] as const;
export const CUISINES = ['tajik', 'uzbek', 'european', 'asian', 'fastfood', 'coffee'] as const;
export const FEATURES = [
  'parking', 'wifi', 'delivery', 'terrace', 'hookah', 'live_music',
  'cabins', 'kids_zone', 'namozxona', 'tapchan', 'river', 'pool', 'night_open',
] as const;
export const PURPOSES = ['date', 'family', 'kids', 'business', 'company', 'birthday', 'toy'] as const;
export const DISHES = ['osh_palav', 'qurutob', 'shakarob', 'mastoba', 'manti', 'samboca', 'kabob', 'lagman'] as const;

export const CATEGORY_COLORS: Record<string, string> = {
  restaurant: 'bg-lapis-100 text-lapis-700 dark:bg-lapis-700/25 dark:text-lapis-100',
  teahouse: 'bg-saffron-100 text-saffron-700 dark:bg-saffron-500/20 dark:text-saffron-300',
  banquet_hall: 'bg-pomegranate-500/10 text-pomegranate-700 dark:bg-pomegranate-500/20 dark:text-pomegranate-500',
  recreation: 'bg-halal/10 text-halal dark:bg-halal/20 dark:text-green-300',
  cafe: 'bg-cream-200 text-lapis-700 dark:bg-cream-200/10 dark:text-cream-100',
  bakery: 'bg-saffron-100 text-saffron-700 dark:bg-saffron-500/20 dark:text-saffron-300',
  fastfood: 'bg-pomegranate-500/10 text-pomegranate-700 dark:bg-pomegranate-500/20 dark:text-pomegranate-500',
};

export const CATEGORY_ICONS: Record<string, string> = {
  restaurant: '🍽️',
  teahouse: '🫖',
  banquet_hall: '🎉',
  recreation: '🌳',
  cafe: '☕',
  bakery: '🥐',
  fastfood: '🥪',
};

export const PURPOSE_ICONS: Record<string, string> = {
  date: '💑',
  family: '👨‍👩‍👧',
  kids: '🧒',
  business: '💼',
  company: '🎊',
  birthday: '🎂',
  toy: '🙏',
};

export const DISH_ICONS: Record<string, string> = {
  osh_palav: '🍛',
  qurutob: '🥗',
  shakarob: '🍅',
  mastoba: '🍲',
  manti: '🥟',
  samboca: '🥐',
  kabob: '🍢',
  lagman: '🍜',
};

export const FEATURE_ICONS: Record<string, string> = {
  parking: '🅿️',
  wifi: '📶',
  delivery: '🛵',
  terrace: '🌿',
  hookah: '💨',
  live_music: '🎵',
  cabins: '🚪',
  kids_zone: '🧸',
  namozxona: '🕌',
  tapchan: '🛋️',
  river: '🏞️',
  pool: '🏊',
  night_open: '🌙',
};

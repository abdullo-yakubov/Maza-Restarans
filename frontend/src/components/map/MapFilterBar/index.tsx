import { useTranslation } from 'react-i18next';

interface MapFilterBarProps {
  searchQuery: string;
  onSearchChange: (query: string) => void;
  selectedCategory: string;
  onCategoryChange: (category: string) => void;
}

const CATEGORIES = [
  { code: '', label: 'Все', emoji: '✨' },
  { code: 'restaurant', label: 'Рестораны', emoji: '🍽' },
  { code: 'teahouse', label: 'Чойхона', emoji: '🫖' },
  { code: 'cafe', label: 'Кафе', emoji: '☕' },
  { code: 'fastfood', label: 'Фастфуд', emoji: '🥙' },
  { code: 'banquet_hall', label: 'Тойхона', emoji: '🎊' },
  { code: 'recreation', label: 'Зоны отдыха', emoji: '🌳' },
];

export default function MapFilterBar({
  searchQuery,
  onSearchChange,
  selectedCategory,
  onCategoryChange,
}: MapFilterBarProps) {
  const { t } = useTranslation();

  return (
    <div className="absolute top-4 left-4 right-4 z-10 flex flex-col gap-2 pointer-events-auto">
      {/* Search Input Container */}
      <div className="flex w-full items-center rounded-2xl border border-lapis-100 bg-[var(--color-surface)] px-4 py-2.5 shadow-warm-lg dark:border-lapis-900/50">
        <span className="mr-2 text-lg">🔍</span>
        <input
          type="text"
          value={searchQuery}
          onChange={(e) => onSearchChange(e.target.value)}
          placeholder={t('map.search', 'Поиск на карте...')}
          className="w-full bg-transparent text-sm text-lapis-900 focus:outline-none dark:text-cream-100"
        />
      </div>

      {/* Category Horizontal Chips (layer switcher) */}
      <div className="flex w-full overflow-x-auto pb-1 scrollbar-none">
        <div className="flex gap-2">
          {CATEGORIES.map((cat) => {
            const isSelected = selectedCategory === cat.code;
            return (
              <button
                key={cat.code}
                onClick={() => onCategoryChange(cat.code)}
                className={`flex-shrink-0 rounded-full border px-4 py-1.5 text-xs font-semibold shadow-warm-sm transition-all cursor-pointer ${
                  isSelected
                    ? 'border-lapis-700 bg-lapis-700 text-white dark:border-saffron-500 dark:bg-saffron-500 dark:text-lapis-900'
                    : 'border-lapis-100 bg-[var(--color-surface)] text-lapis-950 dark:border-lapis-900/50 dark:text-cream-100'
                }`}
              >
                <span className="mr-1">{cat.emoji}</span>
                {cat.label}
              </button>
            );
          })}
        </div>
      </div>
    </div>
  );
}

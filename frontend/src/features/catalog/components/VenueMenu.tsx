import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import type { MenuCategory } from '../venuesApi';
import { IkatDivider } from '../../../shared/ui/IkatDivider';

export default function VenueMenu({ categories }: { categories: MenuCategory[] }) {
  const { t } = useTranslation();
  const [halalOnly, setHalalOnly] = useState(false);

  const filteredCategories = halalOnly
    ? categories.map((cat) => ({ ...cat, items: cat.items.filter((item) => item.isHalal) })).filter((cat) => cat.items.length > 0)
    : categories;

  return (
    <div className="space-y-6">
      <button
        type="button"
        onClick={() => setHalalOnly((v) => !v)}
        aria-pressed={halalOnly}
        className={`inline-flex items-center gap-1.5 rounded-pill border px-3 py-1.5 text-xs font-semibold transition-colors ${
          halalOnly ? 'border-halal bg-halal/10 text-halal' : 'border-[var(--color-border)] text-[var(--color-text-muted)]'
        }`}
      >
        🅗 {t('venue.menuHalalFilter')}
      </button>

      {filteredCategories.map((cat) => (
        <div key={cat.categoryId} className="space-y-3">
          <div className="space-y-1.5">
            <h3 className="text-xs font-bold uppercase tracking-wider text-lapis-700 dark:text-saffron-300">
              {cat.nameRu}
            </h3>
            <IkatDivider className="justify-start" />
          </div>
          <ul className="space-y-3">
            {cat.items.map((item) => (
              <li key={item.id} className="flex items-center gap-3">
                {item.photoUrl ? (
                  <img
                    src={item.photoUrl}
                    alt={item.name}
                    loading="lazy"
                    className="h-20 w-20 flex-shrink-0 rounded-card object-cover"
                  />
                ) : (
                  <div className="h-20 w-20 flex-shrink-0 rounded-card bg-lapis-100 dark:bg-lapis-900" />
                )}
                <div className="min-w-0 flex-1">
                  <p className="flex items-center gap-1.5 font-medium leading-tight">
                    {item.name}
                    {item.isHalal && <span className="text-halal" aria-label="halal" title="halal">🅗</span>}
                  </p>
                  {item.description && (
                    <p className="truncate text-sm text-[var(--color-text-muted)]">{item.description}</p>
                  )}
                </div>
                <span className="flex-shrink-0 font-semibold text-lapis-700 dark:text-saffron-300">
                  {item.price} с.
                </span>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </div>
  );
}

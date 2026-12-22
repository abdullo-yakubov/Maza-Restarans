import { useTranslation } from 'react-i18next';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../../app/store';
import { geoSet } from '../filtersSlice';
import { IkatDivider } from '../../../shared/ui/IkatDivider';
import { Button } from '../../../shared/ui/button';

export default function EmptyState({ onReset }: { onReset: () => void }) {
  const { t } = useTranslation();
  const dispatch = useDispatch();
  const geo = useSelector((s: RootState) => s.filters.geo);

  const handleExpandRadius = () => {
    if (geo.lat == null || geo.lng == null) return;
    dispatch(geoSet({ lat: geo.lat, lng: geo.lng, radius: 10000 }));
  };

  return (
    <div className="flex flex-col items-center justify-center gap-4 py-16 text-center">
      <IkatDivider />
      <p className="font-display text-lg font-semibold text-lapis-900 dark:text-cream-50">{t('search.empty.title')}</p>
      <p className="max-w-xs text-sm text-[var(--color-text-muted)]">{t('search.empty.text')}</p>
      <div className="flex flex-wrap justify-center gap-2">
        <Button variant="outline" onClick={onReset}>
          {t('search.empty.reset')}
        </Button>
        {geo.lat != null && geo.radius != null && geo.radius < 10000 && (
          <Button variant="secondary" onClick={handleExpandRadius}>
            {t('search.empty.expandRadius')}
          </Button>
        )}
      </div>
    </div>
  );
}

import { useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useNavigate } from 'react-router-dom';
import { motion, AnimatePresence } from 'framer-motion';
import { useGetVenuesMapQuery, useGetVenueByIdQuery, type MapPoint } from '../features/catalog/venuesApi';
import MapView, { type MapViewHandle } from '../components/map/MapView';
import VenuePinPopup from '../components/map/VenuePinPopup';
import MapFilterBar from '../components/map/MapFilterBar';
import { Button } from '../shared/ui/button';
import type { FiltersState } from '../features/catalog/filtersSlice';

const DUSHANBE_CENTER: [number, number] = [68.787, 38.5598];

export default function MapPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();

  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('');
  const [selectedVenueId, setSelectedVenueId] = useState<string | null>(null);

  const [mapCenter, setMapCenter] = useState<[number, number]>(DUSHANBE_CENTER);
  const [mapZoom, setMapZoom] = useState(12);
  const [userLocation, setUserLocation] = useState<[number, number] | null>(null);
  const [bbox, setBbox] = useState<{ minLat: number; minLng: number; maxLat: number; maxLng: number } | null>(null);
  const [hasMoved, setHasMoved] = useState(false);
  const [locating, setLocating] = useState(false);
  const mapViewRef = useRef<MapViewHandle>(null);

  // Mock filters for getVenuesMap
  const filters: FiltersState = {
    q: searchQuery,
    category: selectedCategory,
    cuisines: [],
    priceLevel: null,
    minPrice: null,
    maxPrice: null,
    ratingMin: null,
    features: [],
    purpose: '',
    dish: '',
    halal: null,
    hasAlcohol: null,
    districtId: null,
    openNow: null,
    isRamadanMenu: null,
    sort: 'rating',
    geo: { lat: null, lng: null, radius: null },
    page: 1,
  };

  const { data: venuesData } = useGetVenuesMapQuery(
    bbox ? { bbox, filters } : undefined!,
    { skip: !bbox }
  );

  const { data: selectedVenue } = useGetVenueByIdQuery(selectedVenueId!, {
    skip: !selectedVenueId,
  });

  const handleMyLocation = () => {
    if (!navigator.geolocation) return;
    setLocating(true);
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        const { latitude, longitude } = pos.coords;
        setUserLocation([longitude, latitude]);
        setMapCenter([longitude, latitude]);
        setMapZoom(15);
        setLocating(false);
      },
      () => setLocating(false),
    );
  };

  const filteredPoints: MapPoint[] = (venuesData?.points || []).filter((p) => {
    if (searchQuery) {
      return p.name.toLowerCase().includes(searchQuery.toLowerCase());
    }
    return true;
  });

  return (
    <div className="relative flex h-screen w-full overflow-hidden bg-[var(--color-bg)]">
      {/* Desktop Sidebar */}
      <aside className="hidden w-[360px] flex-col border-r border-lapis-100 bg-[var(--color-surface)] dark:border-lapis-900/50 sm:flex">
        {/* Header / Brand */}
        <header className="border-b border-lapis-100 p-4 dark:border-lapis-900/50">
          <h2 className="font-display text-xl font-bold text-lapis-900 dark:text-cream-100">
            {t('map.listView', 'Карта заведений')}
          </h2>
        </header>

        {/* Selected Venue or List of points */}
        <div className="flex-1 overflow-y-auto p-4 space-y-3">
          {selectedVenue ? (
            <div className="rounded-2xl border border-lapis-100 bg-[var(--color-surface)] p-3 shadow-warm-md dark:border-lapis-900/50">
              {selectedVenue.media && selectedVenue.media.length > 0 && (
                <img
                  src={selectedVenue.media[0].url}
                  alt={selectedVenue.name}
                  className="mb-3 h-40 w-full rounded-xl object-cover"
                />
              )}
              <h3 className="font-display text-lg font-bold text-lapis-900 dark:text-cream-100">
                {selectedVenue.name}
              </h3>
              <p className="text-xs text-[var(--color-text-muted)] mt-1">
                ⭐ {selectedVenue.ratingOverall.toFixed(1)} • {selectedVenue.priceLevel ? '$'.repeat(selectedVenue.priceLevel) : ''}
              </p>
              <p className="text-sm text-[var(--color-text-muted)] mt-2">
                {selectedVenue.address}
              </p>
              <Button
                onClick={() => navigate(`/venue/${selectedVenue.id}`)}
                className="mt-4 w-full bg-lapis-700 hover:bg-lapis-900 text-white dark:bg-saffron-500 dark:text-lapis-900 dark:hover:bg-saffron-700 cursor-pointer"
              >
                {t('map.openVenue', 'Открыть карточку')} →
              </Button>
            </div>
          ) : (
            <div className="space-y-2">
              <p className="text-xs font-semibold text-[var(--color-text-muted)] uppercase tracking-wider">
                Заведения в этой области ({filteredPoints.length})
              </p>
              <div className="flex flex-col gap-2">
                {filteredPoints.map((p) => (
                  <button
                    key={p.id}
                    onClick={() => {
                      setSelectedVenueId(p.id);
                      setMapCenter([p.lng, p.lat]);
                    }}
                    className="flex flex-col items-start rounded-xl border border-lapis-100 bg-[var(--color-surface)] p-3 text-left transition-all hover:border-lapis-300 dark:border-lapis-900/50 hover:shadow-warm-sm cursor-pointer"
                  >
                    <span className="font-display text-sm font-bold text-lapis-900 dark:text-cream-100">
                      {p.name}
                    </span>
                    <span className="text-xs text-saffron-500 mt-1 font-semibold">
                      ⭐ {p.ratingOverall.toFixed(1)}
                    </span>
                  </button>
                ))}
              </div>
            </div>
          )}
        </div>
      </aside>

      {/* Main Map Content Area */}
      <main className="relative flex-1 h-full">
        {/* Floating Top Filters */}
        <MapFilterBar
          searchQuery={searchQuery}
          onSearchChange={setSearchQuery}
          selectedCategory={selectedCategory}
          onCategoryChange={setSelectedCategory}
        />

        {/* Mapbox / Maplibre View Component */}
        <MapView
          ref={mapViewRef}
          points={filteredPoints}
          center={mapCenter}
          zoom={mapZoom}
          onBboxChange={setBbox}
          onSelectVenue={setSelectedVenueId}
          userLocation={userLocation}
          onMapMoved={setHasMoved}
        />

        {/* "Search this area" pill — appears once the user pans/zooms away from the last search */}
        <AnimatePresence>
          {hasMoved && (
            <motion.button
              initial={{ opacity: 0, y: -12, scale: 0.9 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              exit={{ opacity: 0, y: -12, scale: 0.9 }}
              transition={{ type: 'spring', damping: 22, stiffness: 300 }}
              onClick={() => mapViewRef.current?.searchHere()}
              className="absolute top-24 left-1/2 z-10 -translate-x-1/2 flex items-center gap-1.5 rounded-full bg-lapis-900 px-4 py-2 text-xs font-bold text-white shadow-warm-lg hover:bg-lapis-700 dark:bg-saffron-500 dark:text-lapis-900 cursor-pointer"
            >
              🔄 {t('map.searchArea', 'Искать в этой области')}
            </motion.button>
          )}
        </AnimatePresence>

        {/* Floating Toggle View Buttons */}
        <div className="absolute bottom-6 left-6 z-10">
          <Button
            onClick={() => navigate('/search')}
            className="flex items-center gap-1.5 rounded-full bg-lapis-700 px-4 py-2.5 text-xs font-bold text-white shadow-warm-lg hover:bg-lapis-900 dark:bg-saffron-500 dark:text-lapis-900 dark:hover:bg-saffron-700 cursor-pointer"
          >
            📋 {t('map.listView', 'Список')}
          </Button>
        </div>

        {/* Floating Location Button — pulses while acquiring a fix */}
        <div className="absolute bottom-6 right-6 z-10">
          <button
            onClick={handleMyLocation}
            className="relative flex h-12 w-12 items-center justify-center rounded-full border border-lapis-100 bg-[var(--color-surface)] shadow-warm-lg hover:bg-lapis-50 dark:border-lapis-900/50 dark:hover:bg-lapis-900/80 cursor-pointer"
            title={t('map.myLocation', 'Я здесь')}
          >
            {locating && (
              <span className="absolute inset-0 rounded-full border-2 border-lapis-500 animate-ping dark:border-saffron-500" />
            )}
            📍
          </button>
        </div>
      </main>

      {/* Mobile Venue Card Popup (Bottom Sheet) */}
      <VenuePinPopup
        venue={selectedVenue || null}
        onClose={() => setSelectedVenueId(null)}
      />
    </div>
  );
}

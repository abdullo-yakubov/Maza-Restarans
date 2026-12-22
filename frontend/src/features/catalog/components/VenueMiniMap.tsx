import { useEffect, useRef } from 'react';
import maplibregl from 'maplibre-gl';
import 'maplibre-gl/dist/maplibre-gl.css';
import { useTranslation } from 'react-i18next';

const MAP_STYLE: maplibregl.StyleSpecification = {
  version: 8,
  sources: {
    osm: {
      type: 'raster',
      tiles: ['https://tile.openstreetmap.org/{z}/{x}/{y}.png'],
      tileSize: 256,
      attribution: '© OpenStreetMap contributors',
    },
  },
  layers: [{ id: 'osm', type: 'raster', source: 'osm' }],
};

export default function VenueMiniMap({
  lat,
  lng,
  routeUrl,
  taxiUrl,
}: {
  lat: number;
  lng: number;
  routeUrl?: string;
  taxiUrl?: string;
}) {
  const { t } = useTranslation();
  const containerRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (!containerRef.current) return;
    const map = new maplibregl.Map({
      container: containerRef.current,
      style: MAP_STYLE,
      center: [lng, lat],
      zoom: 15,
      interactive: false,
      attributionControl: false,
    });

    const marker = document.createElement('div');
    marker.style.width = '18px';
    marker.style.height = '18px';
    marker.style.borderRadius = '50%';
    marker.style.background = '#e8a020';
    marker.style.border = '3px solid #1b3a6b';
    new maplibregl.Marker({ element: marker }).setLngLat([lng, lat]).addTo(map);

    return () => map.remove();
  }, [lat, lng]);

  return (
    <div className="space-y-3">
      <div ref={containerRef} className="h-[200px] w-full overflow-hidden rounded-card md:h-[250px]" />
      <div className="flex gap-2">
        {routeUrl && (
          <a
            href={routeUrl}
            target="_blank"
            rel="noreferrer"
            className="flex-1 rounded-pill bg-lapis-700 py-2 text-center text-sm font-semibold text-cream-50"
          >
            🧭 {t('venue.routeButton')}
          </a>
        )}
        {taxiUrl && (
          <a
            href={taxiUrl}
            target="_blank"
            rel="noreferrer"
            className="flex-1 rounded-pill border border-[var(--color-border)] py-2 text-center text-sm font-semibold"
          >
            🚕 {t('venue.taxiButton')}
          </a>
        )}
      </div>
    </div>
  );
}

/* eslint-disable @typescript-eslint/no-explicit-any */
import { useEffect, useRef, useState, useMemo, forwardRef, useImperativeHandle } from 'react';
import Supercluster from 'supercluster';
import type { MapPoint } from '../../../features/catalog/venuesApi';

export interface MapViewHandle {
  /** Re-runs the bbox search using the map's current viewport (used by the "search this area" button). */
  searchHere: () => void;
}

interface MapViewProps {
  points: MapPoint[];
  center: [number, number];
  zoom: number;
  onBboxChange: (bbox: { minLat: number; minLng: number; maxLat: number; maxLng: number } | null) => void;
  onSelectVenue: (venueId: string) => void;
  userLocation: [number, number] | null;
  /** Shows/hides the floating "search this area" pill once the viewport has moved away from the last search. */
  onMapMoved?: (moved: boolean) => void;
}

const PIN_ICONS: Record<string, string> = {
  restaurant: '🍽',
  teahouse: '🫖',
  banquet_hall: '🎊',
  recreation: '🌳',
  cafe: '☕',
  fastfood: '🥙',
};

const PIN_COLORS: Record<string, string> = {
  restaurant: '#1B3A6B',
  teahouse: '#E8A020',
  banquet_hall: '#8B5CF6',
  recreation: '#10B981',
  cafe: '#F97316',
  fastfood: '#EF4444',
};

function renderPinSVG(category: string, isVerified: boolean, priceLevel: number | null) {
  const color = PIN_COLORS[category] || '#1B3A6B';
  const icon = PIN_ICONS[category] || '🍽';
  const priceLabel = priceLevel ? '$'.repeat(priceLevel) : '';
  const badgeWidth = 8 + priceLabel.length * 6;
  const priceBadge = priceLabel
    ? `<g>
        <rect x="${18 - badgeWidth / 2}" y="29" width="${badgeWidth}" height="12" rx="6" fill="#1B3A6B" stroke="white" stroke-width="1"/>
        <text x="18" y="38" font-size="8" font-weight="700" text-anchor="middle" fill="white" font-family="sans-serif">${priceLabel}</text>
      </g>`
    : '';
  return `
    <svg width="36" height="44" viewBox="0 0 36 44" fill="none" xmlns="http://www.w3.org/2000/svg" class="transition-transform duration-200 cursor-pointer hover:scale-110" style="overflow:visible">
      <path d="M18 0C8.05888 0 0 8.05888 0 18C0 29.544 18 44 18 44C18 44 36 29.544 36 18C36 8.05888 27.9411 0 18 0Z" fill="${color}"/>
      <circle cx="18" cy="18" r="13" fill="white"/>
      <text x="18" y="23" font-size="14" text-anchor="middle" font-family="sans-serif">${icon}</text>
      ${isVerified ? '<circle cx="28" cy="10" r="5" fill="#3B67B0" stroke="white" stroke-width="1"/>' : ''}
      ${priceBadge}
    </svg>
  `;
}

function renderClusterSVG(count: number) {
  const size = count < 10 ? 40 : count < 50 ? 48 : 56;
  const fontSize = count < 10 ? 14 : 16;
  return `
    <div style="
      width:${size}px;height:${size}px;border-radius:50%;
      background:radial-gradient(circle at 30% 30%, #E8A020, #1B3A6B);
      display:flex;align-items:center;justify-content:center;
      color:white;font-weight:700;font-size:${fontSize}px;
      box-shadow:0 4px 14px rgba(27,58,107,0.4);
      border:2px solid white;cursor:pointer;
      transition:transform 0.15s ease;
    " class="hover:scale-110">${count}</div>
  `;
}

const MapView = forwardRef<MapViewHandle, MapViewProps>(function MapView({
  points,
  center,
  zoom,
  onBboxChange,
  onSelectVenue,
  userLocation,
  onMapMoved,
}: MapViewProps, ref) {
  const mapContainer = useRef<HTMLDivElement | null>(null);
  const mapRef = useRef<any>(null);
  const markersRef = useRef<Record<string, any>>({});
  const userMarkerRef = useRef<any>(null);
  const [mapLoaded, setMapLoaded] = useState(false);
  const [currentZoom, setCurrentZoom] = useState(zoom);
  const [currentBounds, setCurrentBounds] = useState<[number, number, number, number] | null>(null);
  const lastSearchedBbox = useRef<{ minLat: number; minLng: number; maxLat: number; maxLng: number } | null>(null);

  const isDark = document.documentElement.classList.contains('dark');
  const mapStyle = isDark
    ? 'https://tiles.openfreemap.org/styles/dark'
    : 'https://tiles.openfreemap.org/styles/positron';

  const index = useMemo(() => {
    const sc = new Supercluster({ radius: 50, maxZoom: 16 });
    sc.load(
      points.map((p) => ({
        type: 'Feature' as const,
        properties: { id: p.id, point: p },
        geometry: { type: 'Point' as const, coordinates: [p.lng, p.lat] },
      })),
    );
    return sc;
  }, [points]);

  const clusters = useMemo(() => {
    if (!currentBounds) return [];
    return index.getClusters(currentBounds, Math.round(currentZoom));
  }, [index, currentBounds, currentZoom]);

  useEffect(() => {
    let active = true;

    async function initMap() {
      if (!mapContainer.current || mapRef.current) return;

      const maplibregl = await import('maplibre-gl');
      await import('maplibre-gl/dist/maplibre-gl.css');

      if (!active) return;

      const map = new maplibregl.Map({
        container: mapContainer.current,
        style: mapStyle,
        center: center,
        zoom: zoom,
      });

      mapRef.current = map;

      map.on('load', () => {
        if (!active) return;
        setMapLoaded(true);

        const updateBbox = (notifyMoved: boolean) => {
          const bounds = map.getBounds();
          const bbox = {
            minLat: bounds.getSouth(),
            minLng: bounds.getWest(),
            maxLat: bounds.getNorth(),
            maxLng: bounds.getEast(),
          };
          setCurrentBounds([bbox.minLng, bbox.minLat, bbox.maxLng, bbox.maxLat]);
          setCurrentZoom(map.getZoom());
          onBboxChange(bbox);
          if (notifyMoved && lastSearchedBbox.current) {
            const moved =
              Math.abs(bbox.minLat - lastSearchedBbox.current.minLat) > 0.01 ||
              Math.abs(bbox.minLng - lastSearchedBbox.current.minLng) > 0.01;
            onMapMoved?.(moved);
          }
        };

        updateBbox(false);
        lastSearchedBbox.current = {
          minLat: map.getBounds().getSouth(),
          minLng: map.getBounds().getWest(),
          maxLat: map.getBounds().getNorth(),
          maxLng: map.getBounds().getEast(),
        };

        let debounceTimer: ReturnType<typeof setTimeout>;
        map.on('moveend', () => {
          clearTimeout(debounceTimer);
          debounceTimer = setTimeout(() => updateBbox(true), 300);
        });
      });
    }

    initMap();

    return () => {
      active = false;
      if (mapRef.current) {
        mapRef.current.remove();
        mapRef.current = null;
      }
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => {
    if (mapRef.current && mapLoaded) {
      mapRef.current.setStyle(mapStyle);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isDark, mapLoaded]);

  useEffect(() => {
    if (!mapRef.current || !mapLoaded) return;

    async function updateUserMarker() {
      const maplibregl = await import('maplibre-gl');
      if (userLocation) {
        if (!userMarkerRef.current) {
          const el = document.createElement('div');
          el.className = 'maza-user-location';
          el.innerHTML = `
            <span class="maza-user-location__pulse"></span>
            <span class="maza-user-location__dot"></span>
          `;
          userMarkerRef.current = new maplibregl.Marker({ element: el })
            .setLngLat(userLocation)
            .addTo(mapRef.current);
        } else {
          userMarkerRef.current.setLngLat(userLocation);
        }
      } else if (userMarkerRef.current) {
        userMarkerRef.current.remove();
        userMarkerRef.current = null;
      }
    }

    updateUserMarker();
  }, [userLocation, mapLoaded]);

  useImperativeHandle(ref, () => ({
    searchHere: () => {
      if (!mapRef.current) return;
      const bounds = mapRef.current.getBounds();
      const bbox = {
        minLat: bounds.getSouth(),
        minLng: bounds.getWest(),
        maxLat: bounds.getNorth(),
        maxLng: bounds.getEast(),
      };
      lastSearchedBbox.current = bbox;
      onBboxChange(bbox);
      onMapMoved?.(false);
    },
  }));

  useEffect(() => {
    if (mapRef.current && mapLoaded) {
      mapRef.current.easeTo({ center, zoom });
    }
  }, [center, zoom, mapLoaded]);

  // Render cluster + individual venue markers from supercluster output.
  useEffect(() => {
    if (!mapRef.current || !mapLoaded) return;

    async function syncMarkers() {
      const maplibregl = await import('maplibre-gl');
      const currentIds = new Set(clusters.map((c) => String(c.id ?? c.properties.id)));

      Object.keys(markersRef.current).forEach((id) => {
        if (!currentIds.has(id)) {
          markersRef.current[id].remove();
          delete markersRef.current[id];
        }
      });

      clusters.forEach((feature) => {
        const [lng, lat] = feature.geometry.coordinates;
        const isCluster = Boolean(feature.properties.cluster);
        const key = String(isCluster ? feature.id : feature.properties.id);

        if (markersRef.current[key]) return;

        const el = document.createElement('div');
        if (isCluster) {
          el.innerHTML = renderClusterSVG(feature.properties.point_count);
          el.addEventListener('click', () => {
            const expansionZoom = Math.min(index.getClusterExpansionZoom(feature.id as number), 18);
            mapRef.current.easeTo({ center: [lng, lat], zoom: expansionZoom });
          });
          const marker = new maplibregl.Marker({ element: el.firstElementChild as HTMLElement, anchor: 'center' })
            .setLngLat([lng, lat])
            .addTo(mapRef.current);
          markersRef.current[key] = marker;
        } else {
          const point = feature.properties.point as MapPoint;
          el.innerHTML = renderPinSVG(point.categoryCode, point.isVerified, point.priceLevel);
          el.addEventListener('click', () => onSelectVenue(point.id));
          const marker = new maplibregl.Marker({ element: el.firstElementChild as HTMLElement, anchor: 'bottom' })
            .setLngLat([lng, lat])
            .addTo(mapRef.current);
          markersRef.current[key] = marker;
        }
      });
    }

    syncMarkers();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [clusters, mapLoaded]);

  return (
    <div className="relative h-full w-full bg-cream-50 dark:bg-lapis-900">
      <div ref={mapContainer} className="h-full w-full" />
      {!mapLoaded && (
        <div className="absolute inset-0 flex items-center justify-center bg-cream-100/80 dark:bg-lapis-900/80">
          <div className="flex flex-col items-center gap-2">
            <span className="h-8 w-8 animate-spin rounded-full border-4 border-lapis-700 border-t-transparent dark:border-saffron-500" />
            <p className="text-sm font-semibold text-lapis-900 dark:text-cream-100">
              Загружаем карту...
            </p>
          </div>
        </div>
      )}
    </div>
  );
});

export default MapView;

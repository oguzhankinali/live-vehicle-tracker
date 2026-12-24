import { useEffect } from 'react';
import { useMap } from 'react-map-gl/maplibre';
import type { MapPosition } from '../lib/geoJson';
import { getVisibleAreaPadding } from '../lib/visibleArea';

const FOCUS_ZOOM = 14;

/** Moves the camera whenever a new target object is passed. */
export function MapFocus({ target }: { target: MapPosition }) {
  const { current: map } = useMap();

  useEffect(() => {
    if (!map) {
      return;
    }

    const padding = getVisibleAreaPadding(map.getContainer());

    map.flyTo({
      center: [target.longitude, target.latitude],
      zoom: Math.max(map.getZoom(), FOCUS_ZOOM),
      offset: [
        ((padding.left ?? 0) - (padding.right ?? 0)) / 2,
        ((padding.top ?? 0) - (padding.bottom ?? 0)) / 2,
      ],
    });
  }, [map, target]);

  return null;
}

import { useEffect } from 'react';
import { useMap } from 'react-map-gl/maplibre';
import { fitPositions } from '../lib/fitPositions';
import type { MapPosition } from '../lib/geoJson';

const FOCUS_ZOOM = 14;

/** Moves the camera whenever a new array of targets is passed. */
export function MapFocus({ targets }: { targets: readonly MapPosition[] }) {
  const { current: map } = useMap();

  useEffect(() => {
    if (map) {
      fitPositions(map, targets, FOCUS_ZOOM);
    }
  }, [map, targets]);

  return null;
}

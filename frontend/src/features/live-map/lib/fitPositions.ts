import type { MapRef } from 'react-map-gl/maplibre';
import type { MapPosition } from './geoJson';
import { getVisibleAreaPadding } from './visibleArea';

const MAX_ZOOM = 15;

/** Moves the camera so that all positions are visible beside the vehicle panel. */
export function fitPositions(map: MapRef, positions: readonly MapPosition[], maxZoom = MAX_ZOOM): void {
  if (positions.length === 0) {
    return;
  }

  const longitudes = positions.map((position) => position.longitude);
  const latitudes = positions.map((position) => position.latitude);

  map.fitBounds(
    [
      [Math.min(...longitudes), Math.min(...latitudes)],
      [Math.max(...longitudes), Math.max(...latitudes)],
    ],
    { padding: getVisibleAreaPadding(map.getContainer()), maxZoom },
  );
}

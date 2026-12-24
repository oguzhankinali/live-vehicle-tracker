import type { MapLayerMouseEvent } from 'react-map-gl/maplibre';
import { getVisibleAreaPadding } from './visibleArea';

/** Moves the camera, without zooming, when the vehicle panel is about to cover the clicked point. */
export function revealPoint({ target: map, point, lngLat }: MapLayerMouseEvent): void {
  const container = map.getContainer();
  const { top, right, bottom, left } = getVisibleAreaPadding(container);
  const isCovered = point.x > container.clientWidth - right || point.y > container.clientHeight - bottom;

  if (isCovered) {
    map.easeTo({ center: lngLat, offset: [(left - right) / 2, (top - bottom) / 2] });
  }
}

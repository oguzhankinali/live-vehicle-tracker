import type { PaddingOptions } from 'maplibre-gl';

const EDGE_PADDING = 48;
/** Has to match the size of the vehicle panel in TrackingScreen: beside the map or over its lower half. */
const SIDE_PANEL_WIDTH = 384;
const MIN_WIDTH_FOR_SIDE_PANEL = 640;
const BOTTOM_PANEL_SHARE = 0.55;

/** The part of the map that stays visible while the vehicle panel is open. */
export function getVisibleAreaPadding(container: HTMLElement): Required<PaddingOptions> {
  const { clientWidth, clientHeight } = container;
  const padding = { top: EDGE_PADDING, bottom: EDGE_PADDING, left: EDGE_PADDING, right: EDGE_PADDING };

  return clientWidth >= MIN_WIDTH_FOR_SIDE_PANEL
    ? { ...padding, right: padding.right + SIDE_PANEL_WIDTH }
    : { ...padding, bottom: padding.bottom + clientHeight * BOTTOM_PANEL_SHARE };
}

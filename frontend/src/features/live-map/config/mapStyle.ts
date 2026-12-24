import type { RasterLayerSpecification, StyleSpecification } from 'maplibre-gl';
import type { Theme } from '@/shared/theme/useTheme';

/** The whole country: Ruter, the operator of Oslo, publishes no positions in this feed. */
export const INITIAL_VIEW = { longitude: 13, latitude: 64, zoom: 4.2 };

export const TILE_SOURCE_ID = 'osm';

export const MAP_STYLE: StyleSpecification = {
  version: 8,
  sources: {
    [TILE_SOURCE_ID]: {
      type: 'raster',
      tiles: ['https://tile.openstreetmap.org/{z}/{x}/{y}.png'],
      tileSize: 256,
      maxzoom: 19,
      attribution:
        '&copy; <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noreferrer">OpenStreetMap</a>',
    },
  },
  layers: [],
};

/**
 * OpenStreetMap only publishes light tiles. A minimum brightness above the maximum inverts them, and
 * turning the hue by half a circle afterwards keeps water blue and forests green.
 */
export const TILE_PAINT: Record<Theme, RasterLayerSpecification['paint']> = {
  light: { 'raster-brightness-min': 0, 'raster-brightness-max': 1, 'raster-hue-rotate': 0, 'raster-saturation': 0 },
  dark: {
    'raster-brightness-min': 0.9,
    'raster-brightness-max': 0.1,
    'raster-hue-rotate': 180,
    'raster-saturation': -0.6,
  },
};

import type { StyleSpecification } from 'maplibre-gl';

/** The whole country: Ruter, the operator of Oslo, publishes no positions in this feed. */
export const INITIAL_VIEW = { longitude: 13, latitude: 64, zoom: 4.2 };

export const MAP_STYLE: StyleSpecification = {
  version: 8,
  sources: {
    osm: {
      type: 'raster',
      tiles: ['https://tile.openstreetmap.org/{z}/{x}/{y}.png'],
      tileSize: 256,
      maxzoom: 19,
      attribution:
        '&copy; <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noreferrer">OpenStreetMap</a>',
    },
  },
  layers: [{ id: 'osm', type: 'raster', source: 'osm' }],
};

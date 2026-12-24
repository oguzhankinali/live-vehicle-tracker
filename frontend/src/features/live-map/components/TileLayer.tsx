import { Layer } from 'react-map-gl/maplibre';
import type { Theme } from '@/shared/theme/useTheme';
import { TILE_PAINT, TILE_SOURCE_ID } from '../config/mapStyle';

export function TileLayer({ theme }: { theme: Theme }) {
  return <Layer id="tiles" type="raster" source={TILE_SOURCE_ID} paint={TILE_PAINT[theme]} />;
}

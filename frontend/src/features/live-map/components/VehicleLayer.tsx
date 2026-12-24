import { useMemo } from 'react';
import { Layer, Source } from 'react-map-gl/maplibre';
import { readColorToken } from '../lib/colorTokens';
import { toVehicleCollection, type MapVehicle } from '../lib/geoJson';

export const VEHICLE_LAYER_ID = 'vehicles';
/** Invisible and larger than the dot, so that vehicles can be tapped on a phone. */
export const VEHICLE_HIT_LAYER_ID = 'vehicles-hit-area';

export function VehicleLayer({ vehicles }: { vehicles: readonly MapVehicle[] }) {
  const data = useMemo(() => toVehicleCollection(vehicles), [vehicles]);

  return (
    <Source id="vehicles" type="geojson" data={data}>
      <Layer
        id={VEHICLE_LAYER_ID}
        type="circle"
        paint={{
          // Smaller while the whole country is visible, where the dots would cover each other.
          'circle-radius': ['interpolate', ['linear'], ['zoom'], 4, 2.5, 10, 6],
          'circle-color': readColorToken('primary'),
          'circle-stroke-width': ['interpolate', ['linear'], ['zoom'], 4, 0.5, 10, 1.5],
          'circle-stroke-color': readColorToken('surface'),
        }}
      />
      <Layer id={VEHICLE_HIT_LAYER_ID} type="circle" paint={{ 'circle-radius': 14, 'circle-opacity': 0 }} />
    </Source>
  );
}

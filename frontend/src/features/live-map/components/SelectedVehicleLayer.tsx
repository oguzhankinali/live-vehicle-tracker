import { Layer, Source } from 'react-map-gl/maplibre';
import { readColorToken } from '../lib/colorTokens';
import { toPoint, type MapVehicle } from '../lib/geoJson';

export function SelectedVehicleLayer({ vehicle }: { vehicle: MapVehicle }) {
  return (
    <Source id="selected-vehicle" type="geojson" data={toPoint(vehicle, {})}>
      <Layer
        id="selected-vehicle"
        type="circle"
        paint={{
          'circle-radius': 8,
          'circle-color': readColorToken('selected'),
          'circle-stroke-width': 3,
          'circle-stroke-color': readColorToken('surface'),
        }}
      />
    </Source>
  );
}

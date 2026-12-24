import { Popup, useMap } from 'react-map-gl/maplibre';
import type { MapVehicle } from '../lib/geoJson';
import { getVisibleAreaPadding } from '../lib/visibleArea';

const OFFSET = 12;

export function VehicleTooltip({ vehicle }: { vehicle: MapVehicle }) {
  const { current: map } = useMap();

  return (
    <Popup
      longitude={vehicle.longitude}
      latitude={vehicle.latitude}
      offset={OFFSET}
      // Keeps the text out from under the vehicle panel.
      padding={map && getVisibleAreaPadding(map.getContainer())}
      closeButton={false}
      closeOnClick={false}
      // The stylesheet of MapLibre lets the content catch the pointer, which would end the hover.
      className="[&_.maplibregl-popup-content]:pointer-events-none! [&_.maplibregl-popup-tip]:hidden"
    >
      <span className="text-sm text-foreground">{vehicle.title}</span>
    </Popup>
  );
}

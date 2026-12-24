'use client';

import 'maplibre-gl/dist/maplibre-gl.css';
import * as maplibregl from 'maplibre-gl';
import { useState } from 'react';
import Map, { AttributionControl, NavigationControl, type MapLayerMouseEvent } from 'react-map-gl/maplibre';
import { INITIAL_VIEW, MAP_STYLE } from '../config/mapStyle';
import type { MapPosition, MapVehicle, VehicleProperties } from '../lib/geoJson';
import { MapFocus } from './MapFocus';
import { SelectedVehicleLayer } from './SelectedVehicleLayer';
import { TrailLayer, type MapTrail } from './TrailLayer';
import { VEHICLE_HIT_LAYER_ID, VehicleLayer } from './VehicleLayer';

// The bundler moves the library, so MapLibre cannot find its worker file on its own.
maplibregl.setWorkerUrl(new URL('maplibre-gl/dist/maplibre-gl-worker.mjs', import.meta.url).toString());

const INTERACTIVE_LAYERS = [VEHICLE_HIT_LAYER_ID];

export interface LiveMapProps {
  vehicles: readonly MapVehicle[];
  selectedVehicle: MapVehicle | null;
  trail: MapTrail | null;
  focus: MapPosition | null;
  onSelect: (vehicleId: string) => void;
}

export function LiveMap({ vehicles, selectedVehicle, trail, focus, onSelect }: LiveMapProps) {
  const [isOverVehicle, setIsOverVehicle] = useState(false);

  const handleClick = (event: MapLayerMouseEvent) => {
    const properties = event.features?.[0]?.properties as VehicleProperties | undefined;

    if (properties) {
      onSelect(properties.vehicleId);
    }
  };

  return (
    <Map
      mapLib={maplibregl}
      mapStyle={MAP_STYLE}
      initialViewState={INITIAL_VIEW}
      attributionControl={false}
      cursor={isOverVehicle ? 'pointer' : 'grab'}
      interactiveLayerIds={INTERACTIVE_LAYERS}
      onClick={handleClick}
      onMouseEnter={() => setIsOverVehicle(true)}
      onMouseLeave={() => setIsOverVehicle(false)}
    >
      <NavigationControl position="top-left" showCompass={false} />
      {/* The vehicle panel covers the default corner, and the attribution always has to be visible. */}
      <AttributionControl position="top-left" />
      <VehicleLayer vehicles={vehicles} />
      {trail && <TrailLayer trail={trail} />}
      {selectedVehicle && <SelectedVehicleLayer vehicle={selectedVehicle} />}
      {focus && <MapFocus target={focus} />}
    </Map>
  );
}

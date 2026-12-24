'use client';

import 'maplibre-gl/dist/maplibre-gl.css';
import * as maplibregl from 'maplibre-gl';
import { useTranslations } from 'next-intl';
import { useState } from 'react';
import Map, { AttributionControl, NavigationControl, type MapLayerMouseEvent } from 'react-map-gl/maplibre';
import { INITIAL_VIEW, MAP_STYLE } from '../config/mapStyle';
import type { MapPosition, MapVehicle, VehicleProperties } from '../lib/geoJson';
import { revealPoint } from '../lib/revealPoint';
import { MapFocus } from './MapFocus';
import { SelectedVehicleLayer } from './SelectedVehicleLayer';
import { TrailLayer, type MapTrail } from './TrailLayer';
import { VEHICLE_HIT_LAYER_ID, VehicleLayer } from './VehicleLayer';
import { VehicleTooltip } from './VehicleTooltip';

// The bundler moves the library, so MapLibre cannot find its worker file on its own.
maplibregl.setWorkerUrl(new URL('maplibre-gl/dist/maplibre-gl-worker.mjs', import.meta.url).toString());

const INTERACTIVE_LAYERS = [VEHICLE_HIT_LAYER_ID];

export interface LiveMapProps {
  vehicles: readonly MapVehicle[];
  selectedPosition: MapPosition | null;
  trail: MapTrail | null;
  /** The camera moves to these positions whenever a new array is passed. */
  focus: readonly MapPosition[];
  onSelect: (vehicleId: string) => void;
}

const findVehicle = (event: MapLayerMouseEvent) =>
  event.features?.[0]?.properties as VehicleProperties | undefined;

export function LiveMap({ vehicles, selectedPosition, trail, focus, onSelect }: LiveMapProps) {
  const t = useTranslations('map');
  const [hoveredId, setHoveredId] = useState<string | null>(null);
  const hovered = vehicles.find(({ vehicleId }) => vehicleId === hoveredId);

  const handleClick = (event: MapLayerMouseEvent) => {
    const vehicle = findVehicle(event);
    setHoveredId(null);

    if (vehicle) {
      onSelect(vehicle.vehicleId);
      revealPoint(event);
    }
  };

  return (
    <Map
      mapLib={maplibregl}
      mapStyle={MAP_STYLE}
      initialViewState={INITIAL_VIEW}
      attributionControl={false}
      locale={{
        'Map.Title': t('label'),
        'NavigationControl.ZoomIn': t('zoomIn'),
        'NavigationControl.ZoomOut': t('zoomOut'),
        'AttributionControl.ToggleAttribution': t('attribution'),
      }}
      cursor={hovered ? 'pointer' : 'grab'}
      interactiveLayerIds={INTERACTIVE_LAYERS}
      onClick={handleClick}
      onMouseMove={(event) => setHoveredId(findVehicle(event)?.vehicleId ?? null)}
      onMouseOut={() => setHoveredId(null)}
    >
      <NavigationControl position="top-left" showCompass={false} />
      {/* The vehicle panel covers the default corner, and the attribution always has to be visible. */}
      <AttributionControl position="top-left" />
      <VehicleLayer vehicles={vehicles} />
      {trail && <TrailLayer trail={trail} />}
      {selectedPosition && <SelectedVehicleLayer position={selectedPosition} />}
      {hovered && <VehicleTooltip vehicle={hovered} />}
      <MapFocus targets={focus} />
    </Map>
  );
}

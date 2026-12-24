import type { Feature, FeatureCollection, LineString, Point } from 'geojson';

export interface MapPosition {
  longitude: number;
  latitude: number;
}

export interface MapVehicle extends MapPosition {
  vehicleId: string;
}

export interface VehicleProperties {
  vehicleId: string;
}

const toCoordinates = ({ longitude, latitude }: MapPosition) => [longitude, latitude];

export const toPoint = <P extends object>(position: MapPosition, properties: P): Feature<Point, P> => ({
  type: 'Feature',
  geometry: { type: 'Point', coordinates: toCoordinates(position) },
  properties,
});

export const toLine = (positions: readonly MapPosition[]): Feature<LineString> => ({
  type: 'Feature',
  geometry: { type: 'LineString', coordinates: positions.map(toCoordinates) },
  properties: {},
});

export const toVehicleCollection = (
  vehicles: readonly MapVehicle[],
): FeatureCollection<Point, VehicleProperties> => ({
  type: 'FeatureCollection',
  features: vehicles.map((vehicle) => toPoint(vehicle, { vehicleId: vehicle.vehicleId })),
});

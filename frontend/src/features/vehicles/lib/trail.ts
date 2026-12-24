import type { Vehicle } from '@/shared/api/types';

export interface TrailPoint {
  longitude: number;
  latitude: number;
  timestamp: string;
}

const toPoint = ({ longitude, latitude, timestamp }: Vehicle): TrailPoint => ({ longitude, latitude, timestamp });

/** Adds a live position to the end of a trail. Standing still or an older position changes nothing. */
export function appendToTrail(trail: readonly TrailPoint[], vehicle: Vehicle): readonly TrailPoint[] {
  const last = trail.at(-1);

  if (last) {
    const hasMoved = last.longitude !== vehicle.longitude || last.latitude !== vehicle.latitude;
    const isNewer = Date.parse(vehicle.timestamp) > Date.parse(last.timestamp);

    if (!hasMoved || !isNewer) {
      return trail;
    }
  }

  return [...trail, toPoint(vehicle)];
}

export const toTrail = (positions: readonly Vehicle[]): readonly TrailPoint[] => positions.map(toPoint);

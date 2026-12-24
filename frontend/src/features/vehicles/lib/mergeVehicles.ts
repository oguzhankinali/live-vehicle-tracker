import type { Vehicle } from '@/shared/api/types';

export type VehiclesById = Readonly<Record<string, Vehicle>>;

/** Vehicles without a newer position disappear from the map after this time. */
export const VEHICLE_EXPIRY_MS = 30 * 60_000;

/**
 * Applies incoming positions and drops expired vehicles. An older position never replaces a newer
 * one. Returns the same object when nothing changed, so that components do not render again.
 */
export function mergeVehicles(current: VehiclesById, incoming: readonly Vehicle[], now: number): VehiclesById {
  const isExpired = (vehicle: Vehicle) => now - Date.parse(vehicle.timestamp) > VEHICLE_EXPIRY_MS;

  const remaining = Object.entries(current).filter(([, vehicle]) => !isExpired(vehicle));
  const merged: Record<string, Vehicle> = Object.fromEntries(remaining);
  let hasChanged = remaining.length !== Object.keys(current).length;

  for (const vehicle of incoming) {
    const existing = merged[vehicle.vehicleId];
    const isNewer = !existing || Date.parse(vehicle.timestamp) > Date.parse(existing.timestamp);

    if (isNewer && !isExpired(vehicle)) {
      merged[vehicle.vehicleId] = vehicle;
      hasChanged = true;
    }
  }

  return hasChanged ? merged : current;
}

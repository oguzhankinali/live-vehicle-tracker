import type { Vehicle } from '@/shared/api/types';
import { includesText } from '@/shared/lib/includesText';

export interface VehicleFilter {
  search: string;
  route: string;
}

export const hasActiveFilter = ({ search, route }: VehicleFilter) =>
  search.trim() !== '' || route.trim() !== '';

/**
 * The same rule as VehicleFilter.cs in the backend, needed here because live updates arrive
 * unfiltered. Both test suites cover the same cases.
 */
export function matchesFilter(vehicle: Vehicle, { search, route }: VehicleFilter): boolean {
  const matchesRoute = route.trim() === '' || includesText(vehicle.routeId, route);
  const matchesSearch =
    search.trim() === '' ||
    includesText(vehicle.vehicleId, search) ||
    includesText(vehicle.vehicleLabel, search) ||
    includesText(vehicle.routeId, search);

  return matchesRoute && matchesSearch;
}

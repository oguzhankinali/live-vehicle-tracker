import type { Line, Vehicle } from '@/shared/api/types';
import { containsWord, toSearchText, toSearchWords } from '@/shared/lib/searchText';
import type { TransportMode } from '@/shared/transit';

export interface VehicleFilter {
  /** Words that all have to match the line number, line name, authority or vehicle number. */
  search: string;
  /** A line identifier ("VKT:Line:54") or a line number ("54"). */
  route: string;
  mode: TransportMode | null;
}

export const EMPTY_FILTER: VehicleFilter = { search: '', route: '', mode: null };

/** Vehicle numbers are long: shorter terms would match nearly all of them. */
const MIN_VEHICLE_NUMBER_TERM_LENGTH = 3;

export const hasActiveFilter = ({ search, route, mode }: VehicleFilter) =>
  search.trim() !== '' || route.trim() !== '' || mode !== null;

/**
 * Search and route follow the same rules as VehicleFilter.cs in the backend, needed here because
 * live updates arrive unfiltered. Both test suites cover the same cases.
 */
export function matchesFilter(vehicle: Vehicle, line: Line | undefined, filter: VehicleFilter): boolean {
  return (
    (filter.mode === null || line?.transportMode === filter.mode) &&
    matchesRoute(vehicle, line, filter.route) &&
    toSearchWords(filter.search).every((word) => matchesWord(vehicle, line, word))
  );
}

function matchesRoute(vehicle: Vehicle, line: Line | undefined, route: string): boolean {
  const term = route.trim().toLowerCase();

  return term === '' || vehicle.routeId?.toLowerCase() === term || line?.publicCode?.toLowerCase() === term;
}

function matchesWord(vehicle: Vehicle, line: Line | undefined, word: string): boolean {
  const matchesNumber =
    word.length >= MIN_VEHICLE_NUMBER_TERM_LENGTH &&
    (containsWord(vehicle.vehicleId, word) || containsWord(vehicle.vehicleLabel, word));

  return (
    matchesNumber ||
    toSearchText(line?.publicCode ?? '').startsWith(word) ||
    containsWord(line?.name, word) ||
    containsWord(line?.authority, word)
  );
}

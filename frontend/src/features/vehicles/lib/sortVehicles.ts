import type { Vehicle } from '@/shared/api/types';
import { toSearchWords } from '@/shared/lib/searchText';
import type { LinesById } from '@/shared/transit';

/** "2" comes before "10". */
const collator = new Intl.Collator('no', { numeric: true });

/** By line number, with lines whose whole number was searched for first and unknown lines last. */
export function sortVehicles(vehicles: readonly Vehicle[], lines: LinesById, search: string): Vehicle[] {
  const words = toSearchWords(search);

  const rows = vehicles.map((vehicle) => {
    const line = vehicle.routeId ? lines.get(vehicle.routeId) : undefined;
    const code = line?.publicCode ?? '';

    return {
      vehicle,
      code,
      rank: words.includes(code.toLowerCase()) ? 0 : code ? 1 : 2,
      authority: line?.authority ?? '',
    };
  });

  return rows
    .sort(
      (a, b) =>
        a.rank - b.rank ||
        collator.compare(a.code, b.code) ||
        collator.compare(a.authority, b.authority) ||
        collator.compare(a.vehicle.vehicleId, b.vehicle.vehicleId),
    )
    .map(({ vehicle }) => vehicle);
}

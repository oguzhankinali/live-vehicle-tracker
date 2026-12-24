import type { Vehicle } from '@/shared/api/types';
import type { VehicleNames } from './vehicleNames';

export interface VehicleGroup {
  key: string;
  names: VehicleNames;
  vehicles: { vehicle: Vehicle; label: string }[];
}

/** Keeps the order of the vehicles. Those without a line are grouped by what is known instead. */
export function groupByLine(
  vehicles: readonly Vehicle[],
  getNames: (vehicle: Vehicle) => VehicleNames,
): VehicleGroup[] {
  const groups = new Map<string, VehicleGroup>();

  for (const vehicle of vehicles) {
    const names = getNames(vehicle);
    const key = `${names.line?.id ?? ''}|${names.title}`;
    const group = groups.get(key) ?? { key, names, vehicles: [] };

    group.vehicles.push({ vehicle, label: names.vehicleLabel });
    groups.set(key, group);
  }

  return [...groups.values()];
}

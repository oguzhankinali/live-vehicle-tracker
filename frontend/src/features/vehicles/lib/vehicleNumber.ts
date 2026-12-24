import type { Vehicle } from '@/shared/api/types';

/**
 * The number without what operators add for uniqueness: "MOR:Vehicle:231_2417" is 231_2417 and
 * train "810-2026-12-24" is 810.
 */
export const getVehicleNumber = ({ vehicleId, vehicleLabel }: Vehicle) =>
  vehicleLabel ?? vehicleId.replace(/^.*:/, '').replace(/-\d{4}-\d{2}-\d{2}$/, '');

/** Entur calls runs without passengers, for example to the depot, dead runs. */
export const isOutOfService = ({ tripId }: Vehicle) => tripId?.includes(':DeadRun:') ?? false;

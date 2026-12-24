import type { HistoryWindow } from '../lib/historyWindow';

export interface ReferenceIds {
  routeId: string | null;
  stopId: string | null;
  tripId: string | null;
}

export const vehicleKeys = {
  all: ['vehicles'] as const,
  latest: () => [...vehicleKeys.all, 'latest'] as const,
  reference: (ids: ReferenceIds) => [...vehicleKeys.all, 'reference', ids] as const,
  tripProgress: (tripId: string, serviceDate: string | null) =>
    [...vehicleKeys.all, 'trip-progress', tripId, serviceDate] as const,
  history: (vehicleId: string, window: HistoryWindow, page: number) =>
    [...vehicleKeys.all, 'history', vehicleId, window, page] as const,
  trails: (vehicleId: string | null) => [...vehicleKeys.all, 'trail', vehicleId] as const,
  trail: (vehicleId: string | null, window: HistoryWindow | null) =>
    [...vehicleKeys.trails(vehicleId), window] as const,
};

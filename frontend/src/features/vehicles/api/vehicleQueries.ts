import { keepPreviousData, queryOptions, skipToken } from '@tanstack/react-query';
import type { HistoryWindow } from '../lib/historyWindow';
import { mergeVehicles, type VehiclesById } from '../lib/mergeVehicles';
import { toTrail } from '../lib/trail';
import {
  fetchAllPositions,
  fetchLatestVehicles,
  fetchTripProgress,
  fetchVehicleHistory,
  fetchVehicleReference,
} from './vehicleApi';
import { vehicleKeys, type ReferenceIds } from './vehicleKeys';

const TRIP_PROGRESS_REFRESH_MS = 30_000;
const REFERENCE_STALE_TIME_MS = 12 * 60 * 60 * 1000;
const HISTORY_PAGE_SIZE = 50;

/** Loaded once over HTTP; hub events keep the cache entry up to date (see useVehicleFeed). */
export const latestVehiclesQuery = () =>
  queryOptions({
    queryKey: vehicleKeys.latest(),
    queryFn: async ({ client, signal }): Promise<VehiclesById> => {
      const incoming = await fetchLatestVehicles(signal);
      // Hub updates can arrive while the request is running and must not be overwritten.
      const current = client.getQueryData<VehiclesById>(vehicleKeys.latest()) ?? {};

      return mergeVehicles(current, incoming, Date.now());
    },
    staleTime: Infinity,
    // mergeVehicles already keeps unchanged vehicles, a deep comparison would only cost time.
    structuralSharing: false,
  });

export const vehicleReferenceQuery = (ids: ReferenceIds) =>
  queryOptions({
    queryKey: vehicleKeys.reference(ids),
    queryFn: ({ signal }) => fetchVehicleReference(ids, signal),
    enabled: Boolean(ids.routeId || ids.stopId || ids.tripId),
    staleTime: REFERENCE_STALE_TIME_MS,
    placeholderData: keepPreviousData,
  });

export const tripProgressQuery = (tripId: string, serviceDate: string | null) =>
  queryOptions({
    queryKey: vehicleKeys.tripProgress(tripId, serviceDate),
    queryFn: ({ signal }) => fetchTripProgress(tripId, serviceDate, signal),
    refetchInterval: TRIP_PROGRESS_REFRESH_MS,
  });

export const vehicleHistoryQuery = (vehicleId: string, window: HistoryWindow, page: number) =>
  queryOptions({
    queryKey: vehicleKeys.history(vehicleId, window, page),
    queryFn: ({ signal }) => fetchVehicleHistory(vehicleId, window, page, HISTORY_PAGE_SIZE, signal),
    staleTime: Infinity,
    placeholderData: keepPreviousData,
  });

/** Does nothing until a vehicle and a window are chosen. */
export const vehicleTrailQuery = (vehicleId: string | null, window: HistoryWindow | null) =>
  queryOptions({
    queryKey: vehicleKeys.trail(vehicleId, window),
    queryFn:
      vehicleId && window
        ? async ({ signal }) => toTrail(await fetchAllPositions(vehicleId, window, signal))
        : skipToken,
    staleTime: Infinity,
  });

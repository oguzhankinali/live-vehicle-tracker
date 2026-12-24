import { ApiError, apiGet } from '@/shared/api/apiClient';
import type { TripProgress, Vehicle } from '@/shared/api/types';
import type { HistoryWindow } from '../lib/historyWindow';
import type { ReferenceIds } from './vehicleKeys';
import {
  tripProgressSchema,
  vehicleHistoryPageSchema,
  vehicleListSchema,
  vehicleReferenceSchema,
} from './vehicleSchemas';

const NOT_FOUND = 404;
/** The largest page the backend accepts (PagingLimits.MaxPageSize). */
const MAX_PAGE_SIZE = 500;

export const fetchLatestVehicles = (signal?: AbortSignal) =>
  apiGet('/api/vehicles/latest', vehicleListSchema, { signal });

export const fetchVehicleReference = (ids: ReferenceIds, signal?: AbortSignal) =>
  apiGet('/api/vehicles/reference', vehicleReferenceSchema, { params: { ...ids }, signal });

export const fetchVehicleHistory = (
  vehicleId: string,
  window: HistoryWindow,
  page: number,
  pageSize: number,
  signal?: AbortSignal,
) =>
  apiGet(`/api/vehicles/${encodeURIComponent(vehicleId)}/history`, vehicleHistoryPageSchema, {
    params: { from: window.from, to: window.to, page, pageSize },
    signal,
  });

/** Every position in the window, oldest first. */
export async function fetchAllPositions(
  vehicleId: string,
  window: HistoryWindow,
  signal?: AbortSignal,
): Promise<Vehicle[]> {
  const loadPage = (page: number) => fetchVehicleHistory(vehicleId, window, page, MAX_PAGE_SIZE, signal);

  const first = await loadPage(1);
  const remainingPages = Array.from({ length: Math.max(0, first.totalPages - 1) }, (_, index) => index + 2);
  const others = await Promise.all(remainingPages.map(loadPage));

  return [first, ...others].flatMap((page) => page.items).reverse();
}

/** Null when no realtime data is published for the trip, which is common and not an error. */
export async function fetchTripProgress(
  tripId: string,
  serviceDate: string | null,
  signal?: AbortSignal,
): Promise<TripProgress | null> {
  try {
    return await apiGet(`/api/trips/${encodeURIComponent(tripId)}/progress`, tripProgressSchema, {
      params: { serviceDate },
      signal,
    });
  } catch (error) {
    if (error instanceof ApiError && error.status === NOT_FOUND) {
      return null;
    }

    throw error;
  }
}

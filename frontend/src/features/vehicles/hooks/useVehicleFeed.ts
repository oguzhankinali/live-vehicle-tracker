import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useEffect } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { HUB_EVENTS, useConnectionStore, useHubEvent } from '@/shared/realtime';
import { vehicleKeys } from '../api/vehicleKeys';
import { latestVehiclesQuery } from '../api/vehicleQueries';
import { vehicleListSchema } from '../api/vehicleSchemas';
import { mergeVehicles, type VehiclesById } from '../lib/mergeVehicles';
import { appendToTrail, type TrailPoint } from '../lib/trail';

const EXPIRY_CHECK_INTERVAL_MS = 60_000;
const OFFLINE_POLL_INTERVAL_MS = 10_000;

/**
 * Loads all vehicles and writes hub events into the query cache. While the hub is unreachable the
 * vehicles are polled over HTTP instead.
 */
export function useVehicleFeed() {
  const queryClient = useQueryClient();
  const isConnected = useConnectionStore((state) => state.status === 'connected');

  const mergeIntoCache = (incoming: readonly Vehicle[]) =>
    queryClient.setQueryData<VehiclesById>(vehicleKeys.latest(), (current = {}) =>
      mergeVehicles(current, incoming, Date.now()),
    );

  useHubEvent(HUB_EVENTS.receiveSnapshot, (payload) => {
    mergeIntoCache(vehicleListSchema.parse(payload));
  });

  useHubEvent(HUB_EVENTS.receiveUpdates, (payload) => {
    const updates = vehicleListSchema.parse(payload);
    mergeIntoCache(updates);

    for (const vehicle of updates) {
      queryClient.setQueriesData<readonly TrailPoint[]>(
        { queryKey: vehicleKeys.trails(vehicle.vehicleId) },
        (trail) => trail && appendToTrail(trail, vehicle),
      );
    }
  });

  useEffect(() => {
    const timer = setInterval(() => {
      queryClient.setQueryData<VehiclesById>(
        vehicleKeys.latest(),
        (current) => current && mergeVehicles(current, [], Date.now()),
      );
    }, EXPIRY_CHECK_INTERVAL_MS);

    return () => clearInterval(timer);
  }, [queryClient]);

  return useQuery({
    ...latestVehiclesQuery(),
    refetchInterval: isConnected ? false : OFFLINE_POLL_INTERVAL_MS,
  });
}

import { queryOptions } from '@tanstack/react-query';
import { z } from 'zod';
import { apiGet } from '@/shared/api/apiClient';
import type { ServiceAlert } from '@/shared/api/types';

/** The hub reports changed alerts. Alerts that start or end on their own are found by this refresh. */
const REFRESH_INTERVAL_MS = 5 * 60_000;

const alertTextSchema = z.object({ text: z.string(), language: z.string().nullable() });

const alertListSchema: z.ZodType<ServiceAlert[]> = z.array(
  z.object({
    id: z.string(),
    header: z.array(alertTextSchema),
    description: z.array(alertTextSchema),
    informedEntities: z.array(
      z.object({
        routeId: z.string().nullable(),
        stopId: z.string().nullable(),
        stopName: z.string().nullable(),
        tripId: z.string().nullable(),
      }),
    ),
    startsAtUtc: z.string().nullable(),
    endsAtUtc: z.string().nullable(),
    url: z.string().nullable(),
  }),
);

export const alertKeys = {
  all: ['alerts'] as const,
  active: () => [...alertKeys.all, 'active'] as const,
};

export const activeAlertsQuery = () =>
  queryOptions({
    queryKey: alertKeys.active(),
    queryFn: ({ signal }) => apiGet('/api/alerts', alertListSchema, { signal }),
    refetchInterval: REFRESH_INTERVAL_MS,
  });

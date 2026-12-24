import { queryOptions } from '@tanstack/react-query';
import { z } from 'zod';
import { apiGet } from '@/shared/api/apiClient';
import type { SystemStatus } from '@/shared/api/types';

const REFRESH_INTERVAL_MS = 5_000;

const systemStatusSchema: z.ZodType<SystemStatus> = z.object({
  lastSuccessfulPollUtc: z.string().nullable(),
  recordsWrittenLastHour: z.number(),
  totalRecordsWritten: z.number(),
  failedPollAttempts: z.number(),
  connectedClientCount: z.number(),
  uptimeSeconds: z.number(),
});

export const systemKeys = {
  all: ['system'] as const,
  status: () => [...systemKeys.all, 'status'] as const,
};

export const systemStatusQuery = () =>
  queryOptions({
    queryKey: systemKeys.status(),
    queryFn: ({ signal }) => apiGet('/api/system/status', systemStatusSchema, { signal }),
    refetchInterval: REFRESH_INTERVAL_MS,
  });

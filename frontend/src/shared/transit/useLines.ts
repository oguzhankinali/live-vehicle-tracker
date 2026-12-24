import { queryOptions, useQuery } from '@tanstack/react-query';
import { z } from 'zod';
import { apiGet } from '@/shared/api/apiClient';
import type { Line } from '@/shared/api/types';

const STALE_TIME_MS = 12 * 60 * 60 * 1000;
const RETRY_INTERVAL_MS = 60_000;

export type LinesById = ReadonlyMap<string, Line>;

const NO_LINES: LinesById = new Map();

const lineListSchema: z.ZodType<Line[]> = z.array(
  z.object({
    id: z.string(),
    publicCode: z.string().nullable(),
    name: z.string().nullable(),
    transportMode: z.string().nullable(),
    authority: z.string().nullable(),
    operator: z.string().nullable(),
  }),
);

const linesQuery = () =>
  queryOptions({
    queryKey: ['lines'],
    queryFn: async ({ signal }): Promise<LinesById> => {
      const lines = await apiGet('/api/lines', lineListSchema, { signal });

      return new Map(lines.map((line) => [line.id, line]));
    },
    staleTime: STALE_TIME_MS,
    refetchInterval: ({ state }) => (state.data ? false : RETRY_INTERVAL_MS),
    structuralSharing: false,
  });

/** Numbers and names of all lines. Empty until they are loaded, since vehicles are useful without them. */
export const useLines = (): LinesById => useQuery(linesQuery()).data ?? NO_LINES;

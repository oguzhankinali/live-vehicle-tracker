const MINUTE_MS = 60_000;

const RANGE_DURATIONS_MS = {
  '30m': 30 * MINUTE_MS,
  '1h': 60 * MINUTE_MS,
  '3h': 180 * MINUTE_MS,
} as const;

export type HistoryRange = keyof typeof RANGE_DURATIONS_MS;

export const HISTORY_RANGES = Object.keys(RANGE_DURATIONS_MS) as HistoryRange[];

/** Fixed when the user picks a range, so the pages do not shift while new positions arrive. */
export interface HistoryWindow {
  range: HistoryRange;
  from: string;
  to: string;
}

export function createHistoryWindow(range: HistoryRange, now: number): HistoryWindow {
  return {
    range,
    from: new Date(now - RANGE_DURATIONS_MS[range]).toISOString(),
    to: new Date(now).toISOString(),
  };
}

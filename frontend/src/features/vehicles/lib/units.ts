const KMH_PER_METER_PER_SECOND = 3.6;
const SECONDS_PER_MINUTE = 60;

export const toKilometersPerHour = (metersPerSecond: number) =>
  Math.round(metersPerSecond * KMH_PER_METER_PER_SECOND);

export type Delay = { kind: 'onTime' } | { kind: 'late' | 'early'; minutes: number };

/** Deviations of less than a minute count as on time. */
export function describeDelay(delaySeconds: number): Delay {
  const minutes = Math.floor(Math.abs(delaySeconds) / SECONDS_PER_MINUTE);

  if (minutes === 0) {
    return { kind: 'onTime' };
  }

  return { kind: delaySeconds > 0 ? 'late' : 'early', minutes };
}

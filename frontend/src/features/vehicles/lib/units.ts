const KMH_PER_METER_PER_SECOND = 3.6;
const SECONDS_PER_MINUTE = 60;
const FULL_CIRCLE = 360;

const COMPASS_POINTS = ['n', 'ne', 'e', 'se', 's', 'sw', 'w', 'nw'] as const;

export const toKilometersPerHour = (metersPerSecond: number) =>
  Math.round(metersPerSecond * KMH_PER_METER_PER_SECOND);

export const toCompassPoint = (degrees: number) =>
  COMPASS_POINTS[Math.round(degrees / (FULL_CIRCLE / COMPASS_POINTS.length)) % COMPASS_POINTS.length] ?? 'n';

export type Delay = { kind: 'onTime' } | { kind: 'late' | 'early'; minutes: number };

/** Deviations of less than a minute count as on time. */
export function describeDelay(delaySeconds: number): Delay {
  const minutes = Math.floor(Math.abs(delaySeconds) / SECONDS_PER_MINUTE);

  if (minutes === 0) {
    return { kind: 'onTime' };
  }

  return { kind: delaySeconds > 0 ? 'late' : 'early', minutes };
}

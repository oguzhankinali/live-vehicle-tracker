import type { ServiceAlert } from '@/shared/api/types';
import { containsWord, toSearchWords } from '@/shared/lib/searchText';
import type { LinesById } from '@/shared/transit';

/** Every word has to appear in a line, a stop or the text of the alert, in any language. */
export function filterAlerts(alerts: readonly ServiceAlert[], term: string, lines: LinesById): readonly ServiceAlert[] {
  const words = toSearchWords(term);

  return alerts.filter((alert) => {
    const searchable = [
      ...[...alert.header, ...alert.description].map(({ text }) => text),
      ...alert.informedEntities.flatMap(({ routeId, stopName }) => {
        const line = routeId ? lines.get(routeId) : undefined;

        return [stopName, line?.publicCode, line?.name, line?.authority];
      }),
    ];

    return words.every((word) => searchable.some((value) => containsWord(value, word)));
  });
}

export interface TripReference {
  routeId: string | null;
  stopId: string | null;
  tripId: string | null;
}

/** GTFS-Realtime: every field that is set in an informed entity has to match. */
export function findAlertsFor(alerts: readonly ServiceAlert[], reference: TripReference): readonly ServiceAlert[] {
  const matches = (expected: string | null, actual: string | null) => expected === null || expected === actual;

  return alerts.filter((alert) =>
    alert.informedEntities.some(
      (entity) =>
        (entity.routeId !== null || entity.stopId !== null || entity.tripId !== null) &&
        matches(entity.routeId, reference.routeId) &&
        matches(entity.stopId, reference.stopId) &&
        matches(entity.tripId, reference.tripId),
    ),
  );
}

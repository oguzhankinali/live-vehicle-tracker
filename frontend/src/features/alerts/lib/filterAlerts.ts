import type { ServiceAlert } from '@/shared/api/types';
import { includesText } from '@/shared/lib/includesText';

/** Finds alerts by line, stop or any part of their text in any language. */
export function filterAlerts(alerts: readonly ServiceAlert[], term: string): readonly ServiceAlert[] {
  if (term.trim() === '') {
    return alerts;
  }

  return alerts.filter(
    (alert) =>
      alert.informedEntities.some(({ routeId, stopId }) => includesText(routeId, term) || includesText(stopId, term)) ||
      [...alert.header, ...alert.description].some(({ text }) => includesText(text, term)),
  );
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

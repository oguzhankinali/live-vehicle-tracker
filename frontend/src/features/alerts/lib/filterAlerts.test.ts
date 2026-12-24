import { describe, expect, test } from 'vitest';
import { createAlert } from '@/test/fixtures';
import { filterAlerts, findAlertsFor } from './filterAlerts';

const entity = (ids: { routeId?: string; stopId?: string; tripId?: string }) => ({
  routeId: null,
  stopId: null,
  tripId: null,
  ...ids,
});

const lineAlert = createAlert({ id: 'line', informedEntities: [entity({ routeId: 'RUT:Line:31' })] });
const stopAlert = createAlert({ id: 'stop', informedEntities: [entity({ stopId: 'NSR:Quay:7' })] });
const lineAtStopAlert = createAlert({
  id: 'line-at-stop',
  informedEntities: [entity({ routeId: 'RUT:Line:31', stopId: 'NSR:Quay:9' })],
});
const generalAlert = createAlert({ id: 'general', header: [{ text: 'Snøstorm', language: 'no' }] });
const alerts = [lineAlert, stopAlert, lineAtStopAlert, generalAlert];

const getIds = (result: readonly { id: string }[]) => result.map(({ id }) => id);

describe('filterAlerts', () => {
  test.each([
    ['', ['line', 'stop', 'line-at-stop', 'general']],
    ['line:31', ['line', 'line-at-stop']],
    ['quay:7', ['stop']],
    ['snøstorm', ['general']],
    ['missing', []],
  ])('"%s"', (term, expected) => {
    expect(getIds(filterAlerts(alerts, term))).toEqual(expected);
  });
});

describe('findAlertsFor', () => {
  test('every stated field has to match', () => {
    const vehicle = { routeId: 'RUT:Line:31', stopId: 'NSR:Quay:7', tripId: null };

    expect(getIds(findAlertsFor(alerts, vehicle))).toEqual(['line', 'stop']);
  });

  test('a vehicle without a line has no line alerts', () => {
    expect(findAlertsFor([lineAlert], { routeId: null, stopId: null, tripId: null })).toEqual([]);
  });
});

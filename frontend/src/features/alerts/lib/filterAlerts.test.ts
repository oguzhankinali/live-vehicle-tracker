import { describe, expect, test } from 'vitest';
import { createAlert, createLine } from '@/test/fixtures';
import { filterAlerts, findAlertsFor } from './filterAlerts';

const entity = (ids: { routeId?: string; stopId?: string; stopName?: string; tripId?: string }) => ({
  routeId: null,
  stopId: null,
  stopName: null,
  tripId: null,
  ...ids,
});

const line = createLine({ id: 'MOR:Line:31', publicCode: '31', name: 'Moa - Vigra', authority: 'FRAM' });
const lines = new Map([[line.id, line]]);

const lineAlert = createAlert({ id: 'line', informedEntities: [entity({ routeId: line.id })] });
const stopAlert = createAlert({
  id: 'stop',
  informedEntities: [entity({ stopId: 'NSR:Quay:7', stopName: 'Ålesund sentrum' })],
});
const lineAtStopAlert = createAlert({
  id: 'line-at-stop',
  informedEntities: [entity({ routeId: line.id, stopId: 'NSR:Quay:9' })],
});
const generalAlert = createAlert({ id: 'general', header: [{ text: 'Snøstorm', language: 'no' }] });
const alerts = [lineAlert, stopAlert, lineAtStopAlert, generalAlert];

const getIds = (result: readonly { id: string }[]) => result.map(({ id }) => id);

describe('filterAlerts', () => {
  test.each([
    ['', ['line', 'stop', 'line-at-stop', 'general']],
    ['31', ['line', 'line-at-stop']],
    ['fram vigra', ['line', 'line-at-stop']],
    ['alesund', ['stop']],
    ['snostorm', ['general']],
    ['missing', []],
  ])('"%s"', (term, expected) => {
    expect(getIds(filterAlerts(alerts, term, lines))).toEqual(expected);
  });
});

describe('findAlertsFor', () => {
  test('every stated field has to match', () => {
    const vehicle = { routeId: line.id, stopId: 'NSR:Quay:7', tripId: null };

    expect(getIds(findAlertsFor(alerts, vehicle))).toEqual(['line', 'stop']);
  });

  test('a vehicle without a line has no line alerts', () => {
    expect(findAlertsFor([lineAlert], { routeId: null, stopId: null, tripId: null })).toEqual([]);
  });
});

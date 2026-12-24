import { expect, test } from 'vitest';
import { createLine, createVehicle } from '@/test/fixtures';
import { EMPTY_FILTER, matchesFilter } from './matchesFilter';

const line = createLine({ id: 'NOR:Line:12_54', publicCode: '54', name: 'Bodø - Ålesund', authority: 'Nordland' });
const vehicle = createVehicle({ vehicleId: '71001', vehicleLabel: 'Express', routeId: line.id });

// The same cases as VehicleFilterTests.cs in the backend.
test.each([
  ['', '', true],
  ['  ', '  ', true],
  ['NOR:Line:12_54', '', true],
  [' nor:line:12_54 ', '', true],
  ['54', '', true],
  ['5', '', false],
  ['NOR:Line:12', '', false],
  ['', '5', true],
  ['', '4', false],
  ['', 'bodo', true],
  ['', 'ÅLESUND', true],
  ['', 'alesund', true],
  ['', 'nordland 54', true],
  ['', 'nordland 99', false],
  ['', '10', false],
  ['', '7100', true],
  ['', 'express', true],
  ['', 'missing', false],
  ['54', 'missing', false],
  ['99', '7100', false],
])('route "%s" and search "%s" match: %s', (route, search, expected) => {
  expect(matchesFilter(vehicle, line, { ...EMPTY_FILTER, route, search })).toBe(expected);
});

test('without line names the identifiers still match', () => {
  expect(matchesFilter(vehicle, undefined, { ...EMPTY_FILTER, route: line.id, search: '71001' })).toBe(true);
  expect(matchesFilter(vehicle, undefined, { ...EMPTY_FILTER, route: '54' })).toBe(false);
});

test('the kind of transport has to match', () => {
  expect(matchesFilter(vehicle, line, { ...EMPTY_FILTER, mode: 'bus' })).toBe(true);
  expect(matchesFilter(vehicle, line, { ...EMPTY_FILTER, mode: 'rail' })).toBe(false);
  expect(matchesFilter(vehicle, undefined, { ...EMPTY_FILTER, mode: 'bus' })).toBe(false);
});

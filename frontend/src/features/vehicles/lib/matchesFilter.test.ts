import { expect, test } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { matchesFilter } from './matchesFilter';

// The same cases as VehicleFilterTests.cs in the backend.
test.each([
  ['', '', true],
  ['  ', '  ', true],
  ['VKT:Line:54', '', true],
  ['line:5', '', true],
  [' LINE:54 ', '', true],
  ['Line:99', '', false],
  ['', '1001', true],
  ['', 'express', true],
  ['', 'vkt', true],
  ['', 'missing', false],
  ['Line:54', 'missing', false],
  ['Line:99', '1001', false],
])('route "%s" and search "%s" match: %s', (route, search, expected) => {
  const vehicle = createVehicle({ vehicleLabel: 'Express' });

  expect(matchesFilter(vehicle, { route, search })).toBe(expected);
});

test('a vehicle without a route does not match a route filter', () => {
  expect(matchesFilter(createVehicle({ routeId: null }), { route: 'Line', search: '' })).toBe(false);
});

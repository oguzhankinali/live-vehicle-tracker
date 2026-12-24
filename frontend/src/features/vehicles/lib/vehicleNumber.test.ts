import { expect, test } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { getVehicleNumber, isOutOfService } from './vehicleNumber';

test.each([
  ['8774', '8774'],
  ['MOR:Vehicle:231_2417', '231_2417'],
  ['810-2026-12-24', '810'],
  ['18-2258', '18-2258'],
])('%s is shown as %s', (vehicleId, expected) => {
  expect(getVehicleNumber(createVehicle({ vehicleId }))).toBe(expected);
});

test('a dead run is out of service', () => {
  expect(isOutOfService(createVehicle({ tripId: 'BOR:DeadRun:1' }))).toBe(true);
  expect(isOutOfService(createVehicle({ tripId: null }))).toBe(false);
});

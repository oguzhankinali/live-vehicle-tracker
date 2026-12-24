import { describe, expect, test } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { mergeVehicles, VEHICLE_EXPIRY_MS } from './mergeVehicles';

const NOW = Date.parse('2026-12-24T12:00:00Z');
const at = (ageMs: number, latitude = 59) =>
  createVehicle({ timestamp: new Date(NOW - ageMs).toISOString(), latitude });

describe('mergeVehicles', () => {
  test('adds new vehicles and replaces older positions', () => {
    const current = mergeVehicles({}, [at(5_000, 59)], NOW);

    expect(mergeVehicles(current, [at(1_000, 60)], NOW)['1001']?.latitude).toBe(60);
  });

  test('ignores a position that is older than the known one', () => {
    const current = mergeVehicles({}, [at(1_000)], NOW);

    expect(mergeVehicles(current, [at(5_000, 60)], NOW)).toBe(current);
  });

  test('compares times and not texts', () => {
    const current = { '1001': createVehicle({ timestamp: '2026-12-24T11:59:00.5Z' }) };
    const older = createVehicle({ timestamp: '2026-12-24T11:59:00Z' });

    expect(mergeVehicles(current, [older], NOW)).toBe(current);
  });

  test('drops expired vehicles, also without new data', () => {
    const current = { '1001': at(VEHICLE_EXPIRY_MS + 1) };

    expect(mergeVehicles(current, [], NOW)).toEqual({});
    expect(mergeVehicles({}, [at(VEHICLE_EXPIRY_MS + 1)], NOW)).toEqual({});
  });
});

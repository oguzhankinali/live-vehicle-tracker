import { expect, test } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { appendToTrail, toTrail } from './trail';

const start = createVehicle({ longitude: 10, timestamp: '2026-12-24T12:00:00Z' });
const trail = toTrail([start]);

test('a newer position extends the trail', () => {
  const next = createVehicle({ longitude: 11, timestamp: '2026-12-24T12:00:05Z' });

  expect(appendToTrail(trail, next).map((point) => point.longitude)).toEqual([10, 11]);
});

test('standing still or an older position changes nothing', () => {
  const sameplace = createVehicle({ longitude: 10, timestamp: '2026-12-24T12:00:05Z' });
  const older = createVehicle({ longitude: 9, timestamp: '2026-12-24T11:59:00Z' });

  expect(appendToTrail(trail, sameplace)).toBe(trail);
  expect(appendToTrail(trail, older)).toBe(trail);
});

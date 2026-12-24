import { expect, test } from 'vitest';
import { describeDelay, toCompassPoint, toKilometersPerHour, toShownArrival } from './units';

test('speed is converted to km/h', () => {
  expect(toKilometersPerHour(10)).toBe(36);
});

test.each([
  [0, 'n'],
  [44, 'ne'],
  [180, 's'],
  [315, 'nw'],
  [350, 'n'],
  [360, 'n'],
])('%d degrees point to %s', (degrees, expected) => {
  expect(toCompassPoint(degrees)).toBe(expected);
});

test.each([
  [0, { kind: 'onTime' }],
  [59, { kind: 'onTime' }],
  [-59, { kind: 'onTime' }],
  [150, { kind: 'late', minutes: 2 }],
  [-60, { kind: 'early', minutes: 1 }],
])('a delay of %d seconds', (seconds, expected) => {
  expect(describeDelay(seconds)).toEqual(expected);
});

test.each([
  [-96, '12:07'],
  [-6, '12:08'],
  [0, '12:08'],
  [59, '12:08'],
  [150, '12:10'],
])('a stop planned at 12:08 with a delay of %d seconds is shown at %s', (seconds, expected) => {
  expect(toShownArrival('2026-12-24T12:08:00Z', seconds).toISOString().slice(11, 16)).toBe(expected);
});

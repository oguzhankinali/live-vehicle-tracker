import { expect, test } from 'vitest';
import { describeDelay, toKilometersPerHour } from './units';

test('speed is converted to km/h', () => {
  expect(toKilometersPerHour(10)).toBe(36);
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

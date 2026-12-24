import { expect, test } from 'vitest';
import { createLine, createVehicle } from '@/test/fixtures';
import { sortVehicles } from './sortVehicles';

const lines = new Map(['100', '10', '2'].map((code) => [code, createLine({ id: code, publicCode: code })]));
const vehicles = [null, '100', '10', '2'].map((routeId) =>
  createVehicle({ vehicleId: `on-${routeId}`, routeId }),
);

test('line numbers are sorted as numbers and unknown lines come last', () => {
  expect(sortVehicles(vehicles, lines, '').map(({ routeId }) => routeId)).toEqual(['2', '10', '100', null]);
});

test('the searched line number comes first', () => {
  expect(sortVehicles(vehicles, lines, '10').map(({ routeId }) => routeId)).toEqual(['10', '2', '100', null]);
});

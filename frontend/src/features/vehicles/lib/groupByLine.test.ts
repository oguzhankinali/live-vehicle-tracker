import { expect, test } from 'vitest';
import type { Vehicle } from '@/shared/api/types';
import { createLine, createVehicle } from '@/test/fixtures';
import { groupByLine } from './groupByLine';
import type { VehicleNames } from './vehicleNames';

const getNames = ({ routeId, vehicleId }: Vehicle): VehicleNames => ({
  line: routeId ? createLine({ id: routeId }) : undefined,
  title: routeId ?? (vehicleId === 'depot' ? 'Not carrying passengers' : 'No line information'),
  lineLabel: '',
  vehicleLabel: vehicleId,
});

test('vehicles are listed once under their line, in the given order', () => {
  const vehicles = [
    createVehicle({ vehicleId: '1', routeId: 'line:b' }),
    createVehicle({ vehicleId: '2', routeId: null }),
    createVehicle({ vehicleId: '3', routeId: 'line:a' }),
    createVehicle({ vehicleId: 'depot', routeId: null }),
    createVehicle({ vehicleId: '4', routeId: 'line:b' }),
  ];

  const groups = groupByLine(vehicles, getNames).map(({ names, vehicles: members }) => [
    names.title,
    members.map(({ label }) => label),
  ]);

  expect(groups).toEqual([
    ['line:b', ['1', '4']],
    ['No line information', ['2']],
    ['line:a', ['3']],
    ['Not carrying passengers', ['depot']],
  ]);
});

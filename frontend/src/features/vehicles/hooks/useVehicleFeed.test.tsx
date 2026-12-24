import { screen } from '@testing-library/react';
import { delay, http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import { HUB_EVENTS } from '@/shared/realtime';
import { createVehicle } from '@/test/fixtures';
import { emitHubEvent } from '@/test/hubMock';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { vehicleKeys } from '../api/vehicleKeys';
import { createHistoryWindow } from '../lib/historyWindow';
import { toTrail } from '../lib/trail';
import { useVehicleFeed } from './useVehicleFeed';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const secondsAgo = (seconds: number) => new Date(Date.now() - seconds * 1000).toISOString();

function VehicleLatitudes() {
  const { data = {} } = useVehicleFeed();

  return Object.values(data).map((vehicle) => (
    <p key={vehicle.vehicleId}>
      {vehicle.vehicleId} at {vehicle.latitude}
    </p>
  ));
}

test('hub updates change the vehicles that were loaded over HTTP', async () => {
  server.use(
    http.get('*/api/vehicles/latest', () =>
      HttpResponse.json([createVehicle({ latitude: 59, timestamp: secondsAgo(10) })]),
    ),
  );
  renderWithProviders(<VehicleLatitudes />);
  await screen.findByText('1001 at 59');

  emitHubEvent(HUB_EVENTS.receiveUpdates, [
    createVehicle({ latitude: 60, timestamp: secondsAgo(1) }),
    createVehicle({ vehicleId: '1002', latitude: 61 }),
  ]);

  expect(await screen.findByText('1001 at 60')).toBeTruthy();
  expect(screen.getByText('1002 at 61')).toBeTruthy();
});

test('a slow HTTP answer does not overwrite a newer hub update', async () => {
  server.use(
    http.get('*/api/vehicles/latest', async () => {
      await delay(100);
      return HttpResponse.json([
        createVehicle({ latitude: 59, timestamp: secondsAgo(10) }),
        createVehicle({ vehicleId: '1002', latitude: 61 }),
      ]);
    }),
  );
  renderWithProviders(<VehicleLatitudes />);

  emitHubEvent(HUB_EVENTS.receiveSnapshot, [createVehicle({ latitude: 60, timestamp: secondsAgo(1) })]);

  expect(await screen.findByText('1002 at 61')).toBeTruthy();
  expect(screen.getByText('1001 at 60')).toBeTruthy();
});

test('live positions extend a loaded trail', async () => {
  server.use(http.get('*/api/vehicles/latest', () => HttpResponse.json([])));
  const { queryClient } = renderWithProviders(<VehicleLatitudes />);
  const key = vehicleKeys.trail('1001', createHistoryWindow('1h', Date.now()));
  queryClient.setQueryData(key, toTrail([createVehicle({ longitude: 10, timestamp: secondsAgo(10) })]));

  emitHubEvent(HUB_EVENTS.receiveUpdates, [createVehicle({ longitude: 11, timestamp: secondsAgo(1) })]);

  expect(queryClient.getQueryData(key)).toMatchObject([{ longitude: 10 }, { longitude: 11 }]);
});

import { screen } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { createHistoryWindow } from '../lib/historyWindow';
import { VehicleHistory } from './VehicleHistory';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const HISTORY_URL = '*/api/vehicles/1001/history';
const historyWindow = createHistoryWindow('1h', Date.parse('2026-12-24T12:00:00Z'));

test('loads one page at a time from the server within a fixed window', async () => {
  const requests: URLSearchParams[] = [];
  server.use(
    http.get(HISTORY_URL, ({ request }) => {
      const params = new URL(request.url).searchParams;
      const page = Number(params.get('page'));
      requests.push(params);

      return HttpResponse.json({
        items: [createVehicle({ speed: 10 * page })],
        totalCount: 2,
        page,
        pageSize: 1,
        totalPages: 2,
        hasNextPage: page < 2,
        hasPreviousPage: page > 1,
      });
    }),
  );
  const { user } = renderWithProviders(
    <VehicleHistory vehicleId="1001" window={historyWindow} onRangeChange={vi.fn()} />,
  );
  expect(await screen.findByRole('cell', { name: '36' })).toBeTruthy();

  await user.click(screen.getByRole('button', { name: 'Next' }));

  expect(await screen.findByRole('cell', { name: '72' })).toBeTruthy();
  expect(screen.getByRole('button', { name: 'Next' })).toHaveProperty('disabled', true);
  expect(requests.map((params) => params.get('from'))).toEqual([historyWindow.from, historyWindow.from]);
});

test('explains an empty range and offers another one', async () => {
  server.use(
    http.get(HISTORY_URL, () =>
      HttpResponse.json({
        items: [],
        totalCount: 0,
        page: 1,
        pageSize: 50,
        totalPages: 0,
        hasNextPage: false,
        hasPreviousPage: false,
      }),
    ),
  );
  const onRangeChange = vi.fn();
  const { user } = renderWithProviders(
    <VehicleHistory vehicleId="1001" window={historyWindow} onRangeChange={onRangeChange} />,
  );
  expect(await screen.findByText('No positions were recorded in this range.')).toBeTruthy();

  await user.click(screen.getByRole('button', { name: '3 hours' }));

  expect(onRangeChange).toHaveBeenCalledWith('3h');
});

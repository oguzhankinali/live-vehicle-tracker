import { screen } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import { createVehicle } from '@/test/fixtures';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { VehicleDetails } from './VehicleDetails';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

test('a run without passengers shows its stop but no seats, and asks for no trip', async () => {
  let requestedTrip: string | null = null;
  server.use(
    http.get('*/api/vehicles/reference', ({ request }) => {
      requestedTrip = new URL(request.url).searchParams.get('tripId');

      return HttpResponse.json({ stopName: 'Moa', trip: null });
    }),
  );
  const vehicle = createVehicle({
    tripId: 'BOR:DeadRun:1',
    stopId: 'NSR:Quay:1',
    occupancyStatus: 'FewSeatsAvailable',
  });
  renderWithProviders(<VehicleDetails vehicle={vehicle} line={undefined} />);

  expect(await screen.findByText('Moa')).toBeTruthy();
  expect(screen.queryByText('Few seats available')).toBeNull();
  expect(requestedTrip).toBeNull();
});

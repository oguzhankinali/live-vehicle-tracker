import { screen } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { TripProgressSection } from './TripProgressSection';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const PROGRESS_URL = '*/api/trips/:tripId/progress';
const section = <TripProgressSection tripId="trip:1" serviceDate="2026-12-23" />;

test('shows the delay and the estimated arrival in Norwegian time', async () => {
  let requestedDate: string | null = null;
  server.use(
    http.get(PROGRESS_URL, ({ request }) => {
      requestedDate = new URL(request.url).searchParams.get('serviceDate');

      return HttpResponse.json({
        tripId: 'trip:1',
        isCancelled: false,
        delaySeconds: 180,
        upcomingStops: [
          {
            stopId: 'NSR:Quay:1',
            stopName: 'Jernbanetorget',
            plannedArrivalUtc: '2026-12-24T12:00:00Z',
            estimatedArrivalUtc: '2026-12-24T12:03:00Z',
            delaySeconds: 180,
            isSkipped: false,
          },
          {
            stopId: 'NSR:Quay:2',
            stopName: 'Stortinget',
            plannedArrivalUtc: '2026-12-24T12:05:00Z',
            estimatedArrivalUtc: '2026-12-24T12:04:40Z',
            delaySeconds: -20,
            isSkipped: false,
          },
        ],
      });
    }),
  );
  renderWithProviders(section);

  expect(await screen.findByText('Jernbanetorget')).toBeTruthy();
  expect(screen.getByText('3 min late')).toBeTruthy();
  expect(screen.getByText('13:00').tagName).toBe('S');
  expect(screen.getByText('13:03')).toBeTruthy();
  // 20 seconds early still counts as on time, so the planned minute is shown.
  expect(screen.getByText('13:05').tagName).toBe('TIME');
  expect(requestedDate).toBe('2026-12-23');
});

test('a trip without realtime data is not an error', async () => {
  server.use(http.get(PROGRESS_URL, () => HttpResponse.json({}, { status: 404 })));
  renderWithProviders(section);

  expect(await screen.findByText('No delay information is published for this trip.')).toBeTruthy();
  expect(screen.queryByRole('alert')).toBeNull();
});

test('a failed request can be repeated', async () => {
  server.use(http.get(PROGRESS_URL, () => HttpResponse.json({}, { status: 500 })));
  const { user } = renderWithProviders(section);
  await screen.findByRole('alert');

  server.use(
    http.get(PROGRESS_URL, () =>
      HttpResponse.json({ tripId: 'trip:1', isCancelled: true, delaySeconds: null, upcomingStops: [] }),
    ),
  );
  await user.click(screen.getByRole('button', { name: 'Try again' }));

  expect(await screen.findByText('The trip is cancelled.')).toBeTruthy();
});

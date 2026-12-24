import { screen } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { SystemStatusDialog } from './SystemStatusDialog';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const createStatus = (lastSuccessfulPollUtc: string | null) => ({
  lastSuccessfulPollUtc,
  recordsWrittenLastHour: 531301,
  totalRecordsWritten: 531301,
  failedPollAttempts: 0,
  connectedClientCount: 1,
  uptimeSeconds: 3725,
});

test.each([
  ['Up to date', 1_000],
  ['Delayed', 60_000],
])('reports "%s" by the age of the last poll', async (expected, ageMs) => {
  server.use(
    http.get('*/api/system/status', () =>
      HttpResponse.json(createStatus(new Date(Date.now() - ageMs).toISOString())),
    ),
  );
  const { user } = renderWithProviders(<SystemStatusDialog />);

  await user.click(screen.getByRole('button', { name: 'System status' }));

  expect(await screen.findByText(expected)).toBeTruthy();
  expect(screen.getAllByText('531,301')).toHaveLength(2);
  expect(screen.getByText(/^1h 2m \ds$/)).toBeTruthy();
});

test('explains that there was no poll yet', async () => {
  server.use(http.get('*/api/system/status', () => HttpResponse.json(createStatus(null))));
  const { user } = renderWithProviders(<SystemStatusDialog />);

  await user.click(screen.getByRole('button', { name: 'System status' }));

  expect(await screen.findByText('There has been no successful poll yet.')).toBeTruthy();
});

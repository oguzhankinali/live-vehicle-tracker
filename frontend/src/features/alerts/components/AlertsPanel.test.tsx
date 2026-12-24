import { screen } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { expect, test, vi } from 'vitest';
import type { ServiceAlert } from '@/shared/api/types';
import { HUB_EVENTS } from '@/shared/realtime';
import { createAlert } from '@/test/fixtures';
import { emitHubEvent } from '@/test/hubMock';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { AlertsPanel } from './AlertsPanel';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const respondWith = (alerts: ServiceAlert[]) =>
  server.use(http.get('*/api/alerts', () => HttpResponse.json(alerts)));

test('shows the loading and the empty state', async () => {
  respondWith([]);
  renderWithProviders(<AlertsPanel />);

  expect(screen.getByText('Loading alerts...')).toBeTruthy();
  expect(await screen.findByText('There are no active service alerts.')).toBeTruthy();
});

test('shows an error that can be repeated', async () => {
  server.use(http.get('*/api/alerts', () => HttpResponse.json({}, { status: 500 })));
  const { user } = renderWithProviders(<AlertsPanel />);
  await screen.findByRole('alert');

  respondWith([createAlert()]);
  await user.click(screen.getByRole('button', { name: 'Try again' }));

  expect(await screen.findByText('Stop closed')).toBeTruthy();
});

test('narrows the list and marks the language of a foreign text', async () => {
  respondWith([createAlert(), createAlert({ id: 'alert-2', header: [{ text: 'Stengt vei', language: 'no' }] })]);
  const { user } = renderWithProviders(<AlertsPanel />);
  await screen.findByText('Stop closed');

  await user.type(screen.getByRole('searchbox'), 'vei');

  expect(screen.queryByText('Stop closed')).toBeNull();
  expect(screen.getByText('Stengt vei').getAttribute('lang')).toBe('no');
  expect(screen.getByText('1 active alert')).toBeTruthy();
});

test('does not repeat a description that equals the header', async () => {
  const texts = [{ text: 'Stop closed', language: 'en' }];
  respondWith([createAlert({ header: texts, description: texts })]);
  renderWithProviders(<AlertsPanel />);

  expect(await screen.findAllByText('Stop closed')).toHaveLength(1);
});

test('reloads when the hub reports a change', async () => {
  respondWith([createAlert()]);
  renderWithProviders(<AlertsPanel />);
  await screen.findByText('Stop closed');

  respondWith([createAlert({ header: [{ text: 'Stop open again', language: 'en' }] })]);
  emitHubEvent(HUB_EVENTS.alertsChanged);

  expect(await screen.findByText('Stop open again')).toBeTruthy();
});

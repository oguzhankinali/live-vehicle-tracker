import { screen, within } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import { useState } from 'react';
import { expect, test, vi } from 'vitest';
import type { Vehicle } from '@/shared/api/types';
import { createLine, createVehicle } from '@/test/fixtures';
import { renderWithProviders } from '@/test/renderWithProviders';
import { server } from '@/test/server';
import { EMPTY_FILTER } from '../lib/matchesFilter';
import { VehicleSearchPanel } from './VehicleSearchPanel';

vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock'));

const bus = createVehicle({ vehicleId: '8774', routeId: 'ATB:Line:2_13' });
const ferry = createVehicle({ vehicleId: 'KOL:Vehicle:259678000', routeId: 'KOL:Line:8_5200' });

function Panel({ vehicles = [ferry, bus] }: { vehicles?: Vehicle[] }) {
  const [filter, setFilter] = useState(EMPTY_FILTER);

  return (
    <VehicleSearchPanel
      filter={filter}
      onFilterChange={(changes) => setFilter((current) => ({ ...current, ...changes }))}
      vehicles={vehicles}
      matches={vehicles}
      onSelect={vi.fn()}
    />
  );
}

test('vehicles are described by line, authority and number, without raw identifiers', async () => {
  server.use(
    http.get('*/api/lines', () =>
      HttpResponse.json([
        createLine({ id: bus.routeId!, publicCode: '13', name: 'Lerkendal - Havstad', authority: 'AtB' }),
        createLine({ id: ferry.routeId!, publicCode: '800', name: null, authority: 'Kolumbus', transportMode: 'water' }),
      ]),
    ),
  );
  renderWithProviders(<Panel />);

  await screen.findByText('Lerkendal - Havstad');
  const [first, second] = screen.getAllByRole('listitem');

  within(first!).getByRole('img', { name: 'Bus' });
  within(first!).getByText('13');
  within(first!).getByText('Line 13 · AtB · 1 vehicle');
  within(first!).getByRole('button', { name: 'Vehicle 8774' });
  within(second!).getByRole('img', { name: 'Ferry' });
  within(second!).getByText('Line 800');
  within(second!).getByText('Kolumbus · 1 vehicle');
  expect(document.body.textContent).not.toContain(':Line:');
  expect(screen.getAllByRole('option').map((option) => option.textContent)).toEqual(['All types', 'Bus', 'Ferry']);
});

test('without line names the vehicles stay usable', async () => {
  server.use(http.get('*/api/lines', () => HttpResponse.json({}, { status: 503 })));
  renderWithProviders(<Panel />);

  await screen.findByRole('button', { name: 'Vehicle 8774' });
  expect(screen.getAllByText('No line information')).toHaveLength(1);
});

test('a long list shows more lines on request', async () => {
  const ids = Array.from({ length: 45 }, (_, index) => `ATB:Line:${index}`);
  server.use(
    http.get('*/api/lines', () => HttpResponse.json(ids.map((id, index) => createLine({ id, publicCode: `${index}` })))),
  );
  const vehicles = ids.map((routeId, index) => createVehicle({ vehicleId: `${1000 + index}`, routeId }));
  const { user } = renderWithProviders(<Panel vehicles={vehicles} />);

  await screen.findByText('Showing the first 40 of 45 lines.');
  expect(screen.getAllByRole('listitem')).toHaveLength(40);
  await user.click(screen.getByRole('button', { name: 'Show more lines' }));

  expect(screen.getAllByRole('listitem')).toHaveLength(45);
  expect(screen.queryByRole('button', { name: 'Show more lines' })).toBeNull();
});

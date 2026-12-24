import type { Page, WebSocketRoute } from '@playwright/test';

const RECORD_SEPARATOR = '\u001e';
const INVOCATION = 1;
const TRANSPARENT_PIXEL = Buffer.from(
  'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==',
  'base64',
);

export const createVehicle = (vehicleId: string, routeId: string, changes: object = {}) => ({
  feedEntityId: `entity-${vehicleId}`,
  vehicleId,
  vehicleLabel: null,
  tripId: `trip-${vehicleId}`,
  serviceDate: '2026-12-24',
  routeId,
  directionId: null,
  latitude: 59.9139,
  longitude: 10.7522,
  bearing: null,
  speed: 10,
  stopId: 'NSR:Quay:1',
  currentStopSequence: 1,
  currentStatus: 'InTransitTo',
  occupancyStatus: null,
  timestamp: new Date().toISOString(),
  receivedAtUtc: new Date().toISOString(),
  ...changes,
});

const vehicles = [createVehicle('1001', 'RUT:Line:31'), createVehicle('2002', 'RUT:Line:54')];

const createLine = (id: string, publicCode: string, name: string) => ({
  id,
  publicCode,
  name,
  transportMode: 'bus',
  authority: 'Ruter',
  operator: 'Unibuss',
});

const responses: [pattern: string, body: unknown][] = [
  [
    '**/api/lines',
    [createLine('RUT:Line:31', '31', 'Fornebu - Grorud'), createLine('RUT:Line:54', '54', 'Aker brygge - Kjelsås')],
  ],
  ['**/api/vehicles/latest', vehicles],
  [
    '**/api/vehicles/1001/history*',
    {
      items: [
        createVehicle('1001', 'RUT:Line:31'),
        createVehicle('1001', 'RUT:Line:31', {
          latitude: 59.92,
          timestamp: new Date(Date.now() - 60_000).toISOString(),
        }),
      ],
      totalCount: 2,
      page: 1,
      pageSize: 50,
      totalPages: 1,
      hasNextPage: false,
      hasPreviousPage: false,
    },
  ],
  [
    '**/api/vehicles/reference*',
    {
      stopName: 'Jernbanetorget',
      trip: null,
    },
  ],
  [
    '**/api/trips/*/progress*',
    {
      tripId: 'trip-1001',
      isCancelled: false,
      delaySeconds: 180,
      upcomingStops: [
        {
          stopId: 'NSR:Quay:2',
          stopName: 'Nationaltheatret',
          plannedArrivalUtc: '2026-12-24T12:00:00Z',
          estimatedArrivalUtc: '2026-12-24T12:03:00Z',
          delaySeconds: 180,
          isSkipped: false,
        },
      ],
    },
  ],
  [
    '**/api/alerts',
    [
      {
        id: 'alert-1',
        header: [{ text: 'Linje 31 er forsinket', language: 'no' }],
        description: [],
        informedEntities: [{ routeId: 'RUT:Line:31', stopId: null, stopName: null, tripId: null }],
        startsAtUtc: null,
        endsAtUtc: null,
        url: null,
      },
    ],
  ],
];

/** Answers every request of the page, so that the scenario needs neither the backend nor the internet. */
export async function mockBackend(page: Page) {
  let socket: WebSocketRoute | undefined;

  await page.route('https://tile.openstreetmap.org/**', (route) =>
    route.fulfill({ contentType: 'image/png', body: TRANSPARENT_PIXEL }),
  );

  for (const [pattern, body] of responses) {
    await page.route(`http://api.test/${pattern.replace('**/', '')}`, (route) =>
      route.fulfill({ json: body, headers: { 'Access-Control-Allow-Origin': '*' } }),
    );
  }

  await page.routeWebSocket('ws://api.test/hubs/vehicles', (route) => {
    socket = route;
    route.onMessage((message) => {
      // The first message of the SignalR JSON protocol is a handshake that expects an empty answer.
      if (message.toString().includes('"protocol"')) {
        route.send(`{}${RECORD_SEPARATOR}`);
      }
    });
  });

  return {
    sendHubEvent: (target: string, ...args: unknown[]) =>
      socket?.send(JSON.stringify({ type: INVOCATION, target, arguments: args }) + RECORD_SEPARATOR),
  };
}

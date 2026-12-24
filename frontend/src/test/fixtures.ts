import type { Line, ServiceAlert, Vehicle } from '@/shared/api/types';

export const createVehicle = (overrides: Partial<Vehicle> = {}): Vehicle => ({
  feedEntityId: 'entity-1001',
  vehicleId: '1001',
  vehicleLabel: null,
  tripId: 'VKT:ServiceJourney:1',
  serviceDate: '2026-12-23',
  routeId: 'VKT:Line:54',
  directionId: null,
  latitude: 59.9,
  longitude: 10.7,
  bearing: null,
  speed: null,
  stopId: 'NSR:Quay:1',
  currentStopSequence: null,
  currentStatus: null,
  occupancyStatus: null,
  timestamp: new Date().toISOString(),
  receivedAtUtc: new Date().toISOString(),
  ...overrides,
});

export const createLine = (overrides: Partial<Line> = {}): Line => ({
  id: 'VKT:Line:54',
  publicCode: '54',
  name: 'Kaldnes - Skallev',
  transportMode: 'bus',
  authority: 'VKT',
  operator: 'Tide',
  ...overrides,
});

export const createAlert = (overrides: Partial<ServiceAlert> = {}): ServiceAlert => ({
  id: 'alert-1',
  header: [{ text: 'Stop closed', language: 'en' }],
  description: [],
  informedEntities: [],
  startsAtUtc: null,
  endsAtUtc: null,
  url: null,
  ...overrides,
});

import { z } from 'zod';
import type { TripProgress, Vehicle, VehicleHistoryPage, VehicleReference } from '@/shared/api/types';

// The annotations compare each schema with the types generated from backend/openapi.json.

export const vehicleSchema: z.ZodType<Vehicle> = z.object({
  feedEntityId: z.string(),
  vehicleId: z.string(),
  vehicleLabel: z.string().nullable(),
  tripId: z.string().nullable(),
  serviceDate: z.string().nullable(),
  routeId: z.string().nullable(),
  directionId: z.number().nullable(),
  latitude: z.number(),
  longitude: z.number(),
  bearing: z.number().nullable(),
  speed: z.number().nullable(),
  stopId: z.string().nullable(),
  currentStopSequence: z.number().nullable(),
  currentStatus: z.enum(['IncomingAt', 'StoppedAt', 'InTransitTo']).nullable(),
  occupancyStatus: z
    .enum([
      'Empty',
      'ManySeatsAvailable',
      'FewSeatsAvailable',
      'StandingRoomOnly',
      'CrushedStandingRoomOnly',
      'Full',
      'NotAcceptingPassengers',
      'NoDataAvailable',
      'NotBoardable',
    ])
    .nullable(),
  timestamp: z.string(),
  receivedAtUtc: z.string(),
});

export const vehicleListSchema = z.array(vehicleSchema);

export const vehicleHistoryPageSchema: z.ZodType<VehicleHistoryPage> = z.object({
  items: z.array(vehicleSchema),
  totalCount: z.number(),
  page: z.number(),
  pageSize: z.number(),
  totalPages: z.number(),
  hasNextPage: z.boolean(),
  hasPreviousPage: z.boolean(),
});

export const vehicleReferenceSchema: z.ZodType<VehicleReference> = z.object({
  line: z
    .object({
      id: z.string(),
      publicCode: z.string().nullable(),
      name: z.string().nullable(),
      transportMode: z.string().nullable(),
      operatorName: z.string().nullable(),
    })
    .nullable(),
  stop: z
    .object({
      id: z.string(),
      name: z.string(),
      stopPlaceName: z.string().nullable(),
    })
    .nullable(),
  trip: z
    .object({
      id: z.string(),
      publicCode: z.string().nullable(),
      origin: z.string().nullable(),
      destination: z.string().nullable(),
    })
    .nullable(),
});

export const tripProgressSchema: z.ZodType<TripProgress> = z.object({
  tripId: z.string(),
  isCancelled: z.boolean(),
  delaySeconds: z.number().nullable(),
  upcomingStops: z.array(
    z.object({
      stopId: z.string(),
      stopName: z.string().nullable(),
      plannedArrivalUtc: z.string(),
      estimatedArrivalUtc: z.string(),
      delaySeconds: z.number(),
      isSkipped: z.boolean(),
    }),
  ),
});

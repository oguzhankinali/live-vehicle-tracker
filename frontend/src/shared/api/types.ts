import type { components } from './schema';

type Schemas = components['schemas'];

export type Vehicle = Schemas['VehiclePositionDto'];
export type VehicleHistoryPage = Schemas['VehiclePositionDtoPagedResult'];
export type Line = Schemas['LineDto'];
export type VehicleReference = Schemas['VehicleReferenceDto'];
export type TripProgress = Schemas['TripProgressDto'];
export type UpcomingStop = Schemas['UpcomingStopDto'];
export type ServiceAlert = Schemas['ServiceAlertDto'];
export type AlertText = Schemas['AlertTextDto'];
export type SystemStatus = Schemas['SystemStatusDto'];

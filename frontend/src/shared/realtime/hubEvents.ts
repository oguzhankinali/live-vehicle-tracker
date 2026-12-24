/** Event names of the backend hub (VehicleTracker.WebApi/Hubs/HubEvents.cs). */
export const HUB_EVENTS = {
  receiveSnapshot: 'ReceiveSnapshot',
  receiveUpdates: 'ReceiveUpdates',
  alertsChanged: 'AlertsChanged',
} as const;

export type HubEvent = (typeof HUB_EVENTS)[keyof typeof HUB_EVENTS];

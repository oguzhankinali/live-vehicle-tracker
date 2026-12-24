export const TRANSPORT_MODES = [
  'bus',
  'coach',
  'rail',
  'metro',
  'tram',
  'water',
  'air',
  'taxi',
  'cableway',
] as const;

export type TransportMode = (typeof TRANSPORT_MODES)[number];

/** Null for a missing or unknown mode. */
export const toTransportMode = (value: string | null | undefined): TransportMode | null =>
  TRANSPORT_MODES.find((mode) => mode === value) ?? null;

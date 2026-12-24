import type { Line } from '@/shared/api/types';

export interface VehicleNames {
  line: Line | undefined;
  /** The line name, or what is known instead. */
  title: string;
  /** Tells lines with the same name or number apart: "Line 13 · AtB". */
  lineLabel: string;
  /** "Vehicle 8774" */
  vehicleLabel: string;
}

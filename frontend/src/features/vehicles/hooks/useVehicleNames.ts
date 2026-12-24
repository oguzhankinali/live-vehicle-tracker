import { useTranslations } from 'next-intl';
import { useCallback } from 'react';
import type { Line, Vehicle } from '@/shared/api/types';
import { useLines } from '@/shared/transit';
import { getVehicleNumber, isOutOfService } from '../lib/vehicleNumber';

export interface VehicleNames {
  line: Line | undefined;
  /** The line name, or what is known instead. */
  title: string;
  /** Tells lines with the same number apart: "AtB · Vehicle 8774". */
  subtitle: string;
}

/** Describes a vehicle the way passengers know it, never by its identifiers. */
export function useVehicleNames(): (vehicle: Vehicle) => VehicleNames {
  const t = useTranslations('vehicles');
  const lines = useLines();

  return useCallback(
    (vehicle) => {
      const line = vehicle.routeId ? lines.get(vehicle.routeId) : undefined;

      const getTitle = () => {
        if (isOutOfService(vehicle)) {
          return t('outOfService');
        }

        return line?.name ?? (line?.publicCode ? t('lineNumber', { code: line.publicCode }) : t('noLine'));
      };

      return {
        line,
        title: getTitle(),
        subtitle: [line?.authority, t('vehicleNumber', { number: getVehicleNumber(vehicle) })]
          .filter(Boolean)
          .join(' · '),
      };
    },
    [lines, t],
  );
}

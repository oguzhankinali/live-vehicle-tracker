import { useTranslations } from 'next-intl';
import { useCallback } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { joinParts } from '@/shared/lib/joinParts';
import { useLines } from '@/shared/transit';
import type { VehicleNames } from '../lib/vehicleNames';
import { getVehicleNumber, isOutOfService } from '../lib/vehicleNumber';

/** Describes a vehicle the way passengers know it, never by its identifiers. */
export function useVehicleNames(): (vehicle: Vehicle) => VehicleNames {
  const t = useTranslations('vehicles');
  const lines = useLines();

  return useCallback(
    (vehicle) => {
      const line = vehicle.routeId ? lines.get(vehicle.routeId) : undefined;
      const lineNumber = line?.publicCode ? t('lineNumber', { code: line.publicCode }) : null;
      const title = isOutOfService(vehicle) ? t('outOfService') : (line?.name ?? lineNumber ?? t('noLine'));

      return {
        line,
        title,
        lineLabel: joinParts([lineNumber === title ? null : lineNumber, line?.authority]),
        vehicleLabel: t('vehicleNumber', { number: getVehicleNumber(vehicle) }),
      };
    },
    [lines, t],
  );
}

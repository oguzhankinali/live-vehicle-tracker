import { useTranslations } from 'next-intl';
import { useState } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { cn } from '@/shared/lib/cn';
import { joinParts } from '@/shared/lib/joinParts';
import { Button } from '@/shared/ui/Button';
import { useVehicleNames } from '../hooks/useVehicleNames';
import { groupByLine } from '../lib/groupByLine';
import { useVehicleSelection } from '../store/vehicleSelectionStore';
import { VehicleTitle } from './VehicleTitle';

const LINES_PER_STEP = 40;

interface VehicleListProps {
  vehicles: readonly Vehicle[];
  onSelect: (vehicle: Vehicle) => void;
}

export function VehicleList({ vehicles, onSelect }: VehicleListProps) {
  const t = useTranslations('vehicles');
  const getNames = useVehicleNames();
  const selectedVehicleId = useVehicleSelection((state) => state.selectedVehicleId);
  const [visibleLines, setVisibleLines] = useState(LINES_PER_STEP);
  const groups = groupByLine(vehicles, getNames);

  return (
    <div className="min-h-0 flex-1 overflow-y-auto">
      <ul className="divide-y divide-border">
        {groups.slice(0, visibleLines).map((group) => (
          <li key={group.key} className="space-y-2 p-3">
            <VehicleTitle
              names={group.names}
              subtitle={joinParts([group.names.lineLabel, t('count', { total: group.vehicles.length })])}
            />
            <div className="flex flex-wrap gap-1.5">
              {group.vehicles.map(({ vehicle, label }) => (
                <Button
                  key={vehicle.vehicleId}
                  aria-pressed={vehicle.vehicleId === selectedVehicleId}
                  onClick={() => onSelect(vehicle)}
                  className={cn('px-2 text-xs', vehicle.vehicleId === selectedVehicleId && 'border-primary bg-subtle')}
                >
                  {label}
                </Button>
              ))}
            </div>
          </li>
        ))}
      </ul>
      {groups.length > visibleLines && (
        <div className="space-y-2 border-t border-border p-3 text-xs text-muted">
          <p>{t('listLimit', { limit: visibleLines, total: groups.length })}</p>
          <Button className="w-full" onClick={() => setVisibleLines(visibleLines + LINES_PER_STEP)}>
            {t('showMore')}
          </Button>
        </div>
      )}
    </div>
  );
}

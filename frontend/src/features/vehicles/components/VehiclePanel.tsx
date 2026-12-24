'use client';

import { X } from 'lucide-react';
import { useTranslations } from 'next-intl';
import type { ReactNode } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { joinParts } from '@/shared/lib/joinParts';
import { Button } from '@/shared/ui/Button';
import { SegmentedControl } from '@/shared/ui/SegmentedControl';
import { useVehicleNames } from '../hooks/useVehicleNames';
import type { HistoryRange } from '../lib/historyWindow';
import { isOutOfService } from '../lib/vehicleNumber';
import { useVehicleSelection } from '../store/vehicleSelectionStore';
import { TripProgressSection } from './TripProgressSection';
import { VehicleDetails } from './VehicleDetails';
import { VehicleHistory } from './VehicleHistory';
import { VehicleTitle } from './VehicleTitle';

const DEFAULT_RANGE: HistoryRange = '1h';

interface VehiclePanelProps {
  vehicle: Vehicle;
  /** Left out while the map already shows only this line. */
  onShowLine?: (routeId: string) => void;
  /** Slot for content of other features, such as the alerts that affect this vehicle. */
  children?: ReactNode;
}

export function VehiclePanel({ vehicle, onShowLine, children }: VehiclePanelProps) {
  const t = useTranslations('vehicle');
  const tApp = useTranslations('app');
  const names = useVehicleNames()(vehicle);
  const historyWindow = useVehicleSelection((state) => state.historyWindow);
  const openHistory = useVehicleSelection((state) => state.openHistory);
  const closeHistory = useVehicleSelection((state) => state.closeHistory);
  const clearSelection = useVehicleSelection((state) => state.clearSelection);

  const subtitle = joinParts([names.lineLabel, names.vehicleLabel]);
  const { routeId, tripId, serviceDate } = vehicle;

  return (
    <section aria-label={subtitle} className="flex h-full min-h-0 flex-col">
      <div className="space-y-2 border-b border-border p-3">
        <div className="flex items-start justify-between gap-2">
          <VehicleTitle names={names} subtitle={subtitle} />
          <Button variant="ghost" size="icon" aria-label={tApp('close')} onClick={clearSelection}>
            <X aria-hidden className="size-4" />
          </Button>
        </div>
        <SegmentedControl
          label={t('views')}
          options={[
            { value: 'details', label: t('details') },
            { value: 'history', label: t('history') },
          ]}
          value={historyWindow ? 'history' : 'details'}
          onChange={(view) => (view === 'history' ? openHistory(DEFAULT_RANGE) : closeHistory())}
        />
      </div>
      <div className="min-h-0 flex-1 overflow-y-auto p-3">
        {historyWindow ? (
          <VehicleHistory
            key={historyWindow.from}
            vehicleId={vehicle.vehicleId}
            window={historyWindow}
            onRangeChange={openHistory}
          />
        ) : (
          <div className="space-y-5">
            {tripId && !isOutOfService(vehicle) && <TripProgressSection tripId={tripId} serviceDate={serviceDate} />}
            {children}
            <VehicleDetails vehicle={vehicle} line={names.line} />
            {routeId && onShowLine && (
              <Button className="w-full" onClick={() => onShowLine(routeId)}>
                {t('showLine')}
              </Button>
            )}
          </div>
        )}
      </div>
    </section>
  );
}

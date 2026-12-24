import { useTranslations } from 'next-intl';
import type { Vehicle } from '@/shared/api/types';
import { cn } from '@/shared/lib/cn';
import { useVehicleSelection } from '../store/vehicleSelectionStore';

const MAX_VISIBLE_VEHICLES = 50;

interface VehicleListProps {
  vehicles: readonly Vehicle[];
  onSelect: (vehicle: Vehicle) => void;
}

export function VehicleList({ vehicles, onSelect }: VehicleListProps) {
  const t = useTranslations('vehicles');
  const selectedVehicleId = useVehicleSelection((state) => state.selectedVehicleId);

  return (
    <div className="min-h-0 flex-1 overflow-y-auto">
      <ul className="divide-y divide-border">
        {vehicles.slice(0, MAX_VISIBLE_VEHICLES).map((vehicle) => (
          <li key={vehicle.vehicleId}>
            <button
              type="button"
              aria-pressed={vehicle.vehicleId === selectedVehicleId}
              onClick={() => onSelect(vehicle)}
              className={cn(
                'block w-full px-3 py-2 text-left text-sm hover:bg-subtle',
                vehicle.vehicleId === selectedVehicleId && 'bg-subtle',
              )}
            >
              <span className="block font-medium wrap-anywhere">{vehicle.vehicleLabel ?? vehicle.vehicleId}</span>
              <span className="block text-xs text-muted wrap-anywhere">{vehicle.routeId ?? t('noRoute')}</span>
            </button>
          </li>
        ))}
      </ul>
      {vehicles.length > MAX_VISIBLE_VEHICLES && (
        <p className="border-t border-border px-3 py-2 text-xs text-muted">
          {t('listLimit', { limit: MAX_VISIBLE_VEHICLES })}
        </p>
      )}
    </div>
  );
}

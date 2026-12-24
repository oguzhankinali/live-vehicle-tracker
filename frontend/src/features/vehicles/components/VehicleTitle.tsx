import { LineBadge } from '@/shared/transit';
import type { VehicleNames } from '../lib/vehicleNames';

interface VehicleTitleProps {
  names: VehicleNames;
  subtitle: string;
}

export function VehicleTitle({ names, subtitle }: VehicleTitleProps) {
  return (
    <div className="flex items-start gap-2">
      {names.line && <LineBadge line={names.line} />}
      <div className="min-w-0">
        <h2 className="text-sm font-medium wrap-anywhere">{names.title}</h2>
        <p className="text-xs text-muted wrap-anywhere">{subtitle}</p>
      </div>
    </div>
  );
}

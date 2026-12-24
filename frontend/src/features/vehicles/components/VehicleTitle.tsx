import { LineBadge } from '@/shared/transit';
import type { VehicleNames } from '../hooks/useVehicleNames';

/** Only inline elements, so that it can be used in buttons and headings. */
export function VehicleTitle({ names }: { names: VehicleNames }) {
  return (
    <span className="flex items-start gap-2">
      {names.line && <LineBadge line={names.line} />}
      <span className="min-w-0">
        <span className="block text-sm font-medium wrap-anywhere">{names.title}</span>
        <span className="block text-xs font-normal text-muted wrap-anywhere">{names.subtitle}</span>
      </span>
    </span>
  );
}

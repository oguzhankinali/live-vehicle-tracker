import { X } from 'lucide-react';
import { useTranslations } from 'next-intl';
import { Button } from '@/shared/ui/Button';
import { LineBadge, useLines } from '@/shared/transit';

interface RouteFilterChipProps {
  /** A line identifier or a line number, see VehicleFilter. */
  route: string;
  onRemove: () => void;
}

export function RouteFilterChip({ route, onRemove }: RouteFilterChipProps) {
  const t = useTranslations('vehicles');
  const line = useLines().get(route);

  return (
    <div className="flex items-center gap-2 rounded-md border border-border pl-2.5 text-sm">
      {line && <LineBadge line={line} />}
      <span className="min-w-0 flex-1 truncate">{line?.name ?? t('lineNumber', { code: line?.publicCode ?? route })}</span>
      <Button variant="ghost" size="icon" aria-label={t('removeRoute')} onClick={onRemove}>
        <X aria-hidden className="size-4" />
      </Button>
    </div>
  );
}

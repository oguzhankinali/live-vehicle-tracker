import { Bus, CableCar, CarTaxiFront, Plane, Ship, TrainFront, TramFront, type LucideIcon } from 'lucide-react';
import { useTranslations } from 'next-intl';
import type { Line } from '@/shared/api/types';
import { toTransportMode, type TransportMode } from './transportMode';

const MODE_ICONS: Record<TransportMode, LucideIcon> = {
  bus: Bus,
  coach: Bus,
  rail: TrainFront,
  metro: TrainFront,
  tram: TramFront,
  water: Ship,
  air: Plane,
  taxi: CarTaxiFront,
  cableway: CableCar,
};

/** The kind of transport and the line number, the way they appear on a timetable. */
export function LineBadge({ line }: { line: Line }) {
  const mode = toTransportMode(line.transportMode);

  return (
    <span className="inline-flex shrink-0 items-center gap-1 rounded-md border border-border bg-subtle px-1.5 py-0.5 text-xs font-semibold text-foreground tabular-nums">
      {mode && <ModeIcon mode={mode} />}
      {line.publicCode}
    </span>
  );
}

function ModeIcon({ mode }: { mode: TransportMode }) {
  const t = useTranslations('transport');
  const Icon = MODE_ICONS[mode];

  return <Icon role="img" aria-label={t(`mode.${mode}`)} className="size-3.5 text-muted" />;
}

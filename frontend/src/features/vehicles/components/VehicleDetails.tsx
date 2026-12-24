import { useQuery } from '@tanstack/react-query';
import { useFormatter, useTranslations } from 'next-intl';
import type { Vehicle, VehicleReference } from '@/shared/api/types';
import { useNow } from '@/shared/lib/useNow';
import { DetailItem, DetailList } from '@/shared/ui/DetailList';
import { vehicleReferenceQuery } from '../api/vehicleQueries';
import { toKilometersPerHour } from '../lib/units';

const STALE_AFTER_MS = 10 * 60_000;
const MINUTE_MS = 60_000;

const joinTexts = (separator: string, ...texts: (string | null | undefined)[]) =>
  texts.filter(Boolean).join(separator);

/** Names replace the raw identifiers as soon as they are loaded. */
function getDisplayNames(vehicle: Vehicle, reference: VehicleReference | undefined) {
  const { line, stop, trip } = reference ?? {};

  return {
    line: joinTexts(' - ', line?.publicCode, line?.name) || vehicle.routeId,
    trip: joinTexts(' → ', trip?.origin, trip?.destination) || trip?.publicCode || vehicle.tripId,
    stop: stop?.name ?? vehicle.stopId,
  };
}

export function VehicleDetails({ vehicle }: { vehicle: Vehicle }) {
  const t = useTranslations('vehicle');
  const format = useFormatter();
  const now = useNow();
  const { routeId, stopId, tripId } = vehicle;
  const { data: reference } = useQuery(vehicleReferenceQuery({ routeId, stopId, tripId }));

  const names = getDisplayNames(vehicle, reference);
  const observedAt = Math.min(Date.parse(vehicle.timestamp), now);
  const ageMs = now - observedAt;

  return (
    <div className="space-y-2">
      {ageMs >= STALE_AFTER_MS && (
        <p className="rounded-md border border-border bg-subtle px-3 py-2 text-sm text-warning">
          {t('stale', { minutes: Math.floor(ageMs / MINUTE_MS) })}
        </p>
      )}
      <DetailList>
        <DetailItem label={t('line')} title={routeId ?? undefined}>
          {names.line ?? t('unknown')}
        </DetailItem>
        {reference?.line?.operatorName && (
          <DetailItem label={t('operator')}>{reference.line.operatorName}</DetailItem>
        )}
        <DetailItem label={t('trip')} title={tripId ?? undefined}>
          {names.trip ?? t('unknown')}
        </DetailItem>
        <DetailItem label={t('stop')} title={stopId ?? undefined}>
          {names.stop ?? t('unknown')}
        </DetailItem>
        <DetailItem label={t('status')}>
          {vehicle.currentStatus ? t(`statusValue.${vehicle.currentStatus}`) : t('unknown')}
        </DetailItem>
        <DetailItem label={t('occupancy')}>
          {t(`occupancyValue.${vehicle.occupancyStatus ?? 'NoDataAvailable'}`)}
        </DetailItem>
        <DetailItem label={t('speed')}>
          {vehicle.speed === null
            ? t('unknown')
            : t('speedValue', { value: toKilometersPerHour(vehicle.speed) })}
        </DetailItem>
        <DetailItem label={t('bearing')}>
          {vehicle.bearing === null ? t('unknown') : t('bearingValue', { value: Math.round(vehicle.bearing) })}
        </DetailItem>
        <DetailItem label={t('lastUpdate')}>{format.relativeTime(observedAt, now)}</DetailItem>
      </DetailList>
    </div>
  );
}

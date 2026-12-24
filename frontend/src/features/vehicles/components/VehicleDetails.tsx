import { useQuery } from '@tanstack/react-query';
import { useFormatter, useTranslations } from 'next-intl';
import type { Line, Vehicle } from '@/shared/api/types';
import { useNow } from '@/shared/lib/useNow';
import { toTransportMode } from '@/shared/transit';
import { DetailItem, DetailList } from '@/shared/ui/DetailList';
import { vehicleReferenceQuery } from '../api/vehicleQueries';
import { toCompassPoint, toKilometersPerHour } from '../lib/units';
import { isOutOfService } from '../lib/vehicleNumber';

/** The age up to which the GTFS-Realtime best practices call a position current. */
const STALE_AFTER_MS = 90_000;
const MINUTE_MS = 60_000;

/** Many operators publish no speed or occupancy. Rows without a value are left out. */
export function VehicleDetails({ vehicle, line }: { vehicle: Vehicle; line: Line | undefined }) {
  const t = useTranslations('vehicle');
  const tTransport = useTranslations('transport');
  const format = useFormatter();
  const now = useNow();
  const { stopId, currentStatus, occupancyStatus, speed, bearing } = vehicle;
  // Runs without passengers are not in the timetable, and their free seats mean nothing.
  const isInService = !isOutOfService(vehicle);
  const { data: reference } = useQuery(
    vehicleReferenceQuery({ stopId, tripId: isInService ? vehicle.tripId : null }),
  );

  const mode = toTransportMode(line?.transportMode);
  const trip = [reference?.trip?.origin, reference?.trip?.destination].filter(Boolean).join(' → ');
  const observedAt = Math.min(Date.parse(vehicle.timestamp), now);
  const ageMs = now - observedAt;

  return (
    <section className="space-y-2">
      <h3 className="text-sm font-semibold">{t('about')}</h3>
      {ageMs >= STALE_AFTER_MS && (
        <p className="rounded-md border border-border bg-subtle px-3 py-2 text-sm text-warning">
          {t('stale', { minutes: Math.floor(ageMs / MINUTE_MS) })}
        </p>
      )}
      <DetailList>
        <DetailItem label={t('trip')}>{trip || null}</DetailItem>
        <DetailItem label={t('stop')}>{reference?.stopName}</DetailItem>
        <DetailItem label={t('status')}>{currentStatus && t(`statusValue.${currentStatus}`)}</DetailItem>
        <DetailItem label={t('occupancy')}>
          {isInService && occupancyStatus && occupancyStatus !== 'NoDataAvailable' ? t(`occupancyValue.${occupancyStatus}`) : null}
        </DetailItem>
        <DetailItem label={t('speed')}>
          {speed === null ? null : t('speedValue', { value: toKilometersPerHour(speed) })}
        </DetailItem>
        <DetailItem label={t('bearing')}>
          {bearing === null ? null : t(`bearingValue.${toCompassPoint(bearing)}`)}
        </DetailItem>
        <DetailItem label={t('mode')}>{mode && tTransport(`mode.${mode}`)}</DetailItem>
        <DetailItem label={t('operator')}>{line?.operator}</DetailItem>
        <DetailItem label={t('lastUpdate')}>{format.relativeTime(observedAt, now)}</DetailItem>
      </DetailList>
    </section>
  );
}

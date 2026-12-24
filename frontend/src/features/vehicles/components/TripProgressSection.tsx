import { useQuery } from '@tanstack/react-query';
import { useFormatter, useTranslations } from 'next-intl';
import type { TripProgress, UpcomingStop } from '@/shared/api/types';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { tripProgressQuery } from '../api/vehicleQueries';
import { describeDelay, toShownArrival } from '../lib/units';
import { DelayText } from './DelayText';

interface TripProgressSectionProps {
  tripId: string;
  serviceDate: string | null;
}

export function TripProgressSection({ tripId, serviceDate }: TripProgressSectionProps) {
  const t = useTranslations('trip');
  const tApp = useTranslations('app');
  const { data: progress, isPending, isError, refetch } = useQuery(tripProgressQuery(tripId, serviceDate));

  return (
    <section className="space-y-2">
      <div className="flex items-baseline justify-between gap-3">
        <h3 className="text-sm font-semibold">{t('title')}</h3>
        {progress && progress.delaySeconds !== null && <DelayText delaySeconds={progress.delaySeconds} />}
      </div>
      {isPending && <StatusMessage>{t('loading')}</StatusMessage>}
      {isError && (
        <StatusMessage tone="danger" action={{ label: tApp('retry'), onClick: () => void refetch() }}>
          {t('error')}
        </StatusMessage>
      )}
      {progress === null && <p className="text-sm text-muted">{t('empty')}</p>}
      {progress && <TripStops progress={progress} />}
    </section>
  );
}

function TripStops({ progress }: { progress: TripProgress }) {
  const t = useTranslations('trip');

  if (progress.isCancelled) {
    return <p className="text-sm font-medium text-danger">{t('cancelled')}</p>;
  }

  if (progress.upcomingStops.length === 0) {
    return <p className="text-sm text-muted">{t('finished')}</p>;
  }

  return (
    <>
      <ol className="divide-y divide-border text-sm">
        {progress.upcomingStops.map((stop) => (
          <StopRow key={`${stop.stopId}:${stop.plannedArrivalUtc}`} stop={stop} />
        ))}
      </ol>
      <p className="text-xs text-muted">{t('timeZone')}</p>
    </>
  );
}

function StopRow({ stop }: { stop: UpcomingStop }) {
  const t = useTranslations('trip');
  const format = useFormatter();
  const formatTime = (value: Date) =>
    format.dateTime(value, { hour: '2-digit', minute: '2-digit', hourCycle: 'h23' });

  const delaySeconds = (Date.parse(stop.estimatedArrivalUtc) - Date.parse(stop.plannedArrivalUtc)) / 1000;
  const isOnTime = describeDelay(delaySeconds).kind === 'onTime';

  return (
    <li className="flex justify-between gap-4 py-2">
      <span className="min-w-0 wrap-anywhere">{stop.stopName ?? t('unknownStop')}</span>
      <span className="shrink-0 tabular-nums">
        {stop.isSkipped ? (
          <span className="text-danger">{t('skipped')}</span>
        ) : (
          <>
            {!isOnTime && <s className="mr-2 text-muted">{formatTime(new Date(stop.plannedArrivalUtc))}</s>}
            <time dateTime={stop.estimatedArrivalUtc}>{formatTime(toShownArrival(stop.plannedArrivalUtc, delaySeconds))}</time>
          </>
        )}
      </span>
    </li>
  );
}

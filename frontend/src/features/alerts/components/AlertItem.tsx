import { useFormatter, useLocale, useTranslations } from 'next-intl';
import type { ServiceAlert } from '@/shared/api/types';
import { pickTranslation } from '../lib/pickTranslation';
import { AffectedIds } from './AffectedIds';

const getUniqueIds = (ids: (string | null)[]) => [...new Set(ids.filter((id) => id !== null))];

const isWebLink = (url: string | null): url is string => url !== null && /^https?:\/\//.test(url);

export function AlertItem({ alert }: { alert: ServiceAlert }) {
  const t = useTranslations('alerts');
  const locale = useLocale();
  const header = pickTranslation(alert.header, locale);
  const description = pickTranslation(alert.description, locale);

  return (
    <details className="text-sm">
      <summary className="cursor-pointer font-medium wrap-anywhere" lang={header?.language ?? undefined}>
        {header?.text ?? t('untitled')}
      </summary>
      <div className="mt-2 space-y-2">
        {description && description.text !== header?.text && (
          <p className="whitespace-pre-line wrap-anywhere" lang={description.language ?? undefined}>
            {description.text}
          </p>
        )}
        <AlertPeriod start={alert.startsAtUtc} end={alert.endsAtUtc} />
        <AffectedIds label={t('lines')} ids={getUniqueIds(alert.informedEntities.map(({ routeId }) => routeId))} />
        <AffectedIds label={t('stops')} ids={getUniqueIds(alert.informedEntities.map(({ stopId }) => stopId))} />
        {isWebLink(alert.url) && (
          <a href={alert.url} target="_blank" rel="noreferrer" className="text-primary underline">
            {t('link')}
          </a>
        )}
      </div>
    </details>
  );
}

function AlertPeriod({ start, end }: { start: string | null; end: string | null }) {
  const t = useTranslations('alerts');
  const format = useFormatter();
  const formatDate = (value: string) => format.dateTime(new Date(value), { dateStyle: 'medium', timeStyle: 'short' });

  if (!start && !end) {
    return null;
  }

  return (
    <p className="text-xs text-muted">
      {start && end && t('period', { start: formatDate(start), end: formatDate(end) })}
      {start && !end && t('since', { start: formatDate(start) })}
      {!start && end && t('until', { end: formatDate(end) })}
    </p>
  );
}

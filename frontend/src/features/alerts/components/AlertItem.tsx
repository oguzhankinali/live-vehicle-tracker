import { useFormatter, useLocale, useTranslations } from 'next-intl';
import type { AlertText, ServiceAlert } from '@/shared/api/types';
import { useLines } from '@/shared/transit';
import { describeAffected } from '../lib/describeAffected';
import { pickTranslation } from '../lib/pickTranslation';
import { AffectedLines } from './AffectedLines';
import { AffectedStops } from './AffectedStops';

/** Some operators fill an empty header with this placeholder. */
const isMeaningful = ({ text }: AlertText) => text.trim().toUpperCase() !== 'N/A';

const isWebLink = (url: string | null): url is string => url !== null && /^https?:\/\//.test(url);

export function AlertItem({ alert }: { alert: ServiceAlert }) {
  const t = useTranslations('alerts');
  const locale = useLocale();
  const lines = useLines();
  const description = pickTranslation(alert.description, locale);
  const header = pickTranslation(alert.header.filter(isMeaningful), locale) ?? description;
  const affected = describeAffected(alert, lines);

  return (
    <details className="group text-sm">
      <summary className="cursor-pointer">
        <span className="font-medium wrap-anywhere" lang={header?.language ?? undefined}>
          {header?.text ?? t('untitled')}
        </span>
        {affected && <span className="block truncate text-xs text-muted group-open:hidden">{affected}</span>}
      </summary>
      <div className="mt-2 space-y-2">
        {description && description.text !== header?.text && (
          <p className="whitespace-pre-line wrap-anywhere" lang={description.language ?? undefined}>
            {description.text}
          </p>
        )}
        <AlertPeriod start={alert.startsAtUtc} end={alert.endsAtUtc} />
        <AffectedLines routeIds={alert.informedEntities.map(({ routeId }) => routeId)} />
        <AffectedStops stopNames={alert.informedEntities.map(({ stopName }) => stopName)} />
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

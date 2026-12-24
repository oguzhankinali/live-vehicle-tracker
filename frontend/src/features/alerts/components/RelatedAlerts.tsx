'use client';

import { useTranslations } from 'next-intl';
import { useActiveAlerts } from '../hooks/useActiveAlerts';
import { findAlertsFor, type TripReference } from '../lib/filterAlerts';
import { AlertItem } from './AlertItem';

/** Shows nothing while there is no matching alert, since that is the normal case. */
export function RelatedAlerts({ routeId, stopId, tripId }: TripReference) {
  const t = useTranslations('alerts');
  const { data: alerts = [] } = useActiveAlerts();
  const related = findAlertsFor(alerts, { routeId, stopId, tripId });

  if (related.length === 0) {
    return null;
  }

  return (
    <section className="space-y-2">
      <h3 className="text-sm font-semibold text-warning">{t('related')}</h3>
      <ul className="divide-y divide-border rounded-md border border-border">
        {related.map((alert) => (
          <li key={alert.id} className="px-3 py-2">
            <AlertItem alert={alert} />
          </li>
        ))}
      </ul>
    </section>
  );
}

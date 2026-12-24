import type { ServiceAlert } from '@/shared/api/types';
import { joinParts } from '@/shared/lib/joinParts';
import type { LinesById } from '@/shared/transit';

/** One line of text such as "AtB 13 · Moa", because many alerts share a title like "Traffic message". */
export function describeAffected(alert: ServiceAlert, lines: LinesById): string {
  const lineNames = alert.informedEntities.map(({ routeId }) => {
    const line = routeId ? lines.get(routeId) : undefined;

    return line && [line.authority, line.publicCode ?? line.name].filter(Boolean).join(' ');
  });
  const stopNames = alert.informedEntities.map(({ stopName }) => stopName);

  return joinParts([lineNames, stopNames].map((names) => [...new Set(names.filter(Boolean))].join(', ')));
}

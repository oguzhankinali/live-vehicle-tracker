import { useFormatter, useTranslations } from 'next-intl';
import type { Vehicle } from '@/shared/api/types';
import { toKilometersPerHour } from '../lib/units';

const COORDINATE_DIGITS = 4;

export function HistoryTable({ positions }: { positions: readonly Vehicle[] }) {
  const t = useTranslations('history');
  const format = useFormatter();
  // Many operators publish no speed at all.
  const hasSpeed = positions.some(({ speed }) => speed !== null);

  const formatCoordinate = (value: number) =>
    format.number(value, {
      minimumFractionDigits: COORDINATE_DIGITS,
      maximumFractionDigits: COORDINATE_DIGITS,
    });

  return (
    <table className="w-full text-left text-sm tabular-nums">
      <thead className="text-xs text-muted">
        <tr className="border-b border-border">
          <th scope="col" className="py-1.5 pr-2 font-medium">{t('time')}</th>
          {hasSpeed && <th scope="col" className="py-1.5 pr-2 font-medium">{t('speed')}</th>}
          <th scope="col" className="py-1.5 font-medium">{t('position')}</th>
        </tr>
      </thead>
      <tbody className="divide-y divide-border">
        {positions.map((position) => (
          <tr key={`${position.feedEntityId}:${position.timestamp}`}>
            <td className="py-1.5 pr-2">
              {format.dateTime(new Date(position.timestamp), {
                hour: '2-digit',
                minute: '2-digit',
                second: '2-digit',
                hourCycle: 'h23',
              })}
            </td>
            {hasSpeed && (
              <td className="py-1.5 pr-2">
                {position.speed === null ? '-' : format.number(toKilometersPerHour(position.speed))}
              </td>
            )}
            <td className="py-1.5 whitespace-nowrap">
              {formatCoordinate(position.latitude)} / {formatCoordinate(position.longitude)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

import { useTranslations } from 'next-intl';
import { LineBadge, useLines } from '@/shared/transit';

const MAX_VISIBLE_LINES = 12;

export function AffectedLines({ routeIds }: { routeIds: readonly (string | null)[] }) {
  const t = useTranslations('alerts');
  const lines = useLines();
  const affected = [...new Set(routeIds)].flatMap((id) => (id && lines.get(id)) || []);

  if (affected.length === 0) {
    return null;
  }

  const hiddenCount = affected.length - MAX_VISIBLE_LINES;

  return (
    <div className="flex flex-wrap items-center gap-1 text-xs text-muted">
      <span className="mr-1">{t('lines')}:</span>
      {affected.slice(0, MAX_VISIBLE_LINES).map((line) => (
        <span key={line.id} title={[line.name, line.authority].filter(Boolean).join(' · ')}>
          <LineBadge line={line} />
        </span>
      ))}
      {hiddenCount > 0 && <span>{t('more', { count: hiddenCount })}</span>}
    </div>
  );
}

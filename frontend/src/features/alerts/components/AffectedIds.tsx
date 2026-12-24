import { useTranslations } from 'next-intl';

const MAX_VISIBLE_IDS = 8;

export function AffectedIds({ label, ids }: { label: string; ids: readonly string[] }) {
  const t = useTranslations('alerts');

  if (ids.length === 0) {
    return null;
  }

  const hiddenCount = ids.length - MAX_VISIBLE_IDS;

  return (
    <p className="text-xs text-muted wrap-anywhere">
      {label}: {ids.slice(0, MAX_VISIBLE_IDS).join(', ')} {hiddenCount > 0 && t('more', { count: hiddenCount })}
    </p>
  );
}

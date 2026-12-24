import { useTranslations } from 'next-intl';

const MAX_VISIBLE_STOPS = 8;

/** Quays on both sides of a road share one name, which is listed once. */
export function AffectedStops({ stopNames }: { stopNames: readonly (string | null)[] }) {
  const t = useTranslations('alerts');
  const names = [...new Set(stopNames.filter((name) => name !== null))];

  if (names.length === 0) {
    return null;
  }

  const hiddenCount = names.length - MAX_VISIBLE_STOPS;

  return (
    <p className="text-xs text-muted wrap-anywhere">
      {t('stops')}: {names.slice(0, MAX_VISIBLE_STOPS).join(', ')}{' '}
      {hiddenCount > 0 && t('more', { count: hiddenCount })}
    </p>
  );
}

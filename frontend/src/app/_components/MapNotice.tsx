import { useTranslations } from 'next-intl';
import { cn } from '@/shared/lib/cn';

interface MapNoticeProps {
  isPending: boolean;
  isError: boolean;
  vehicleCount: number;
  matchCount: number;
  isFiltered: boolean;
}

function getNotice({ isPending, isError, vehicleCount, matchCount, isFiltered }: MapNoticeProps) {
  if (vehicleCount > 0 && matchCount === 0) {
    return 'noMatch';
  }

  if (vehicleCount > 0) {
    return isFiltered ? 'filtered' : null;
  }

  if (isPending) {
    return 'loading';
  }

  return isError ? 'error' : 'empty';
}

/** Explains why the map shows no vehicles, or only some of them. */
export function MapNotice(props: MapNoticeProps) {
  const t = useTranslations('map');
  const notice = getNotice(props);

  if (!notice) {
    return null;
  }

  return (
    <p
      role={notice === 'error' ? 'alert' : 'status'}
      className={cn(
        'absolute top-3 left-1/2 z-10 w-max max-w-[calc(100%-6rem)] -translate-x-1/2 rounded-md border border-border bg-surface px-3 py-2 text-center text-sm',
        // On large screens the sidebar is always open and shows the filter itself.
        notice === 'filtered' && 'lg:hidden',
      )}
    >
      {t(notice, { total: props.vehicleCount, matches: props.matchCount })}
    </p>
  );
}

import { useTranslations } from 'next-intl';

interface MapNoticeProps {
  isPending: boolean;
  isError: boolean;
  vehicleCount: number;
  matchCount: number;
}

function getNotice({ isPending, isError, vehicleCount, matchCount }: MapNoticeProps) {
  if (vehicleCount > 0) {
    return matchCount === 0 ? 'noMatch' : null;
  }

  if (isPending) {
    return 'loading';
  }

  return isError ? 'error' : 'empty';
}

/** Explains why there is nothing to see on the map. */
export function MapNotice(props: MapNoticeProps) {
  const t = useTranslations('map');
  const notice = getNotice(props);

  if (!notice) {
    return null;
  }

  return (
    <p
      role={notice === 'error' ? 'alert' : 'status'}
      className="absolute top-3 left-1/2 z-10 w-max max-w-[calc(100%-6rem)] -translate-x-1/2 rounded-md border border-border bg-surface px-3 py-2 text-center text-sm"
    >
      {t(notice)}
    </p>
  );
}

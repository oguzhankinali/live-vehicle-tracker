import { useTranslations } from 'next-intl';
import { cn } from '@/shared/lib/cn';
import { useConnectionStore, type ConnectionStatus as Status } from '@/shared/realtime';

const DOT_COLORS: Record<Status, string> = {
  connected: 'bg-success',
  connecting: 'bg-warning',
  reconnecting: 'bg-warning',
  disconnected: 'bg-danger',
};

export function ConnectionStatus() {
  const t = useTranslations('connection');
  const status = useConnectionStore((state) => state.status);

  return (
    <p role="status" className="flex items-center gap-1.5 text-sm text-muted">
      <span aria-hidden className={cn('size-2 rounded-full', DOT_COLORS[status])} />
      {t(status)}
    </p>
  );
}

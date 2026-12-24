import { cn } from '@/shared/lib/cn';
import { Button } from './Button';

interface StatusMessageProps {
  children: string;
  tone?: 'neutral' | 'danger';
  action?: { label: string; onClick: () => void };
}

/** Loading, empty and error texts look the same everywhere. */
export function StatusMessage({ children, tone = 'neutral', action }: StatusMessageProps) {
  return (
    <div
      role={tone === 'danger' ? 'alert' : 'status'}
      className={cn(
        'flex flex-col items-center gap-3 px-4 py-6 text-center text-sm text-muted',
        tone === 'danger' && 'text-danger',
      )}
    >
      <p>{children}</p>
      {action && <Button onClick={action.onClick}>{action.label}</Button>}
    </div>
  );
}

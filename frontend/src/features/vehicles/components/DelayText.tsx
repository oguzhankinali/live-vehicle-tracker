import { useTranslations } from 'next-intl';
import { cn } from '@/shared/lib/cn';
import { describeDelay } from '../lib/units';

export function DelayText({ delaySeconds }: { delaySeconds: number }) {
  const t = useTranslations('trip');
  const delay = describeDelay(delaySeconds);

  return (
    <span className={cn('shrink-0 text-sm font-medium', delay.kind === 'onTime' ? 'text-success' : 'text-warning')}>
      {delay.kind === 'onTime' ? t('onTime') : t(delay.kind, { minutes: delay.minutes })}
    </span>
  );
}

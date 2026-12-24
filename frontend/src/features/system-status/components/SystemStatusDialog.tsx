'use client';

import { Activity } from 'lucide-react';
import { useTranslations } from 'next-intl';
import { Button } from '@/shared/ui/Button';
import { Dialog } from '@/shared/ui/Dialog';
import { SystemStatusDetails } from './SystemStatusDetails';

export function SystemStatusDialog() {
  const t = useTranslations('system');
  const tApp = useTranslations('app');

  return (
    <Dialog
      title={t('title')}
      description={t('description')}
      closeLabel={tApp('close')}
      trigger={
        <Button aria-label={t('title')}>
          <Activity aria-hidden className="size-4" />
          <span className="hidden md:inline">{t('title')}</span>
        </Button>
      }
    >
      <SystemStatusDetails />
    </Dialog>
  );
}

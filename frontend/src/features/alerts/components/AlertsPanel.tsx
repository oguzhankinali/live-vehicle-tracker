'use client';

import { useTranslations } from 'next-intl';
import { useState } from 'react';
import { useLines } from '@/shared/transit';
import { SearchField } from '@/shared/ui/SearchField';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { useActiveAlerts } from '../hooks/useActiveAlerts';
import { filterAlerts } from '../lib/filterAlerts';
import { AlertItem } from './AlertItem';

export function AlertsPanel() {
  const t = useTranslations('alerts');
  const tApp = useTranslations('app');
  const [term, setTerm] = useState('');
  const lines = useLines();
  const { data: alerts, isPending, isError, refetch } = useActiveAlerts();

  if (isPending) {
    return <StatusMessage>{t('loading')}</StatusMessage>;
  }

  if (isError) {
    return (
      <StatusMessage tone="danger" action={{ label: tApp('retry'), onClick: () => void refetch() }}>
        {t('error')}
      </StatusMessage>
    );
  }

  if (alerts.length === 0) {
    return <StatusMessage>{t('empty')}</StatusMessage>;
  }

  const matches = filterAlerts(alerts, term, lines);

  return (
    <div className="flex min-h-0 flex-1 flex-col">
      <div className="space-y-3 border-b border-border p-3">
        <SearchField
          label={t('search')}
          placeholder={t('searchPlaceholder')}
          value={term}
          onValueChange={setTerm}
        />
        <p className="text-sm text-muted">{t('count', { count: matches.length })}</p>
      </div>
      {matches.length === 0 ? (
        <StatusMessage>{t('noMatch')}</StatusMessage>
      ) : (
        <ul className="min-h-0 flex-1 divide-y divide-border overflow-y-auto">
          {matches.map((alert) => (
            <li key={alert.id} className="px-3 py-2">
              <AlertItem alert={alert} />
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

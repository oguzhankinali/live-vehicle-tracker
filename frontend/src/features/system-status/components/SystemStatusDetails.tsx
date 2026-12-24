'use client';

import { useQuery } from '@tanstack/react-query';
import { useFormatter, useTranslations } from 'next-intl';
import { cn } from '@/shared/lib/cn';
import { useNow } from '@/shared/lib/useNow';
import { DetailItem, DetailList } from '@/shared/ui/DetailList';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { systemStatusQuery } from '../api/systemStatusQuery';
import { splitDuration } from '../lib/splitDuration';

const DELAYED_AFTER_MS = 15_000;

export function SystemStatusDetails() {
  const t = useTranslations('system');
  const tApp = useTranslations('app');
  const format = useFormatter();
  const now = useNow();
  const { data: status, dataUpdatedAt, isPending, isError, refetch } = useQuery(systemStatusQuery());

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

  if (!status.lastSuccessfulPollUtc) {
    return <StatusMessage>{t('empty')}</StatusMessage>;
  }

  const lastPoll = Math.min(Date.parse(status.lastSuccessfulPollUtc), now);
  const isDelayed = now - lastPoll > DELAYED_AFTER_MS;
  const secondsSinceResponse = Math.max(0, now - dataUpdatedAt) / 1000;

  return (
    <DetailList>
      <DetailItem label={t('health')}>
        <span className={cn('font-medium', isDelayed ? 'text-warning' : 'text-success')}>
          {isDelayed ? t('delayed') : t('healthy')}
        </span>
      </DetailItem>
      <DetailItem label={t('lastPoll')}>{format.relativeTime(lastPoll, now)}</DetailItem>
      <DetailItem label={t('recordsLastHour')}>{format.number(status.recordsWrittenLastHour)}</DetailItem>
      <DetailItem label={t('totalRecords')}>{format.number(status.totalRecordsWritten)}</DetailItem>
      <DetailItem label={t('failedPolls')}>{format.number(status.failedPollAttempts)}</DetailItem>
      <DetailItem label={t('connectedClients')}>{format.number(status.connectedClientCount)}</DetailItem>
      <DetailItem label={t('uptime')}>
        {t('uptimeValue', splitDuration(status.uptimeSeconds + secondsSinceResponse))}
      </DetailItem>
    </DetailList>
  );
}

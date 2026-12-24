import { useQuery } from '@tanstack/react-query';
import { useTranslations } from 'next-intl';
import { useState } from 'react';
import { Button } from '@/shared/ui/Button';
import { SegmentedControl } from '@/shared/ui/SegmentedControl';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { vehicleHistoryQuery } from '../api/vehicleQueries';
import { HISTORY_RANGES, type HistoryRange, type HistoryWindow } from '../lib/historyWindow';
import { HistoryTable } from './HistoryTable';

interface VehicleHistoryProps {
  vehicleId: string;
  window: HistoryWindow;
  onRangeChange: (range: HistoryRange) => void;
}

export function VehicleHistory({ vehicleId, window, onRangeChange }: VehicleHistoryProps) {
  const t = useTranslations('history');
  const tApp = useTranslations('app');
  const [page, setPage] = useState(1);
  const { data: history, isPending, isError, refetch } = useQuery(vehicleHistoryQuery(vehicleId, window, page));

  return (
    <div className="space-y-3">
      <SegmentedControl
        label={t('range')}
        options={HISTORY_RANGES.map((range) => ({ value: range, label: t(range) }))}
        value={window.range}
        onChange={onRangeChange}
      />
      {isPending && <StatusMessage>{t('loading')}</StatusMessage>}
      {isError && (
        <StatusMessage tone="danger" action={{ label: tApp('retry'), onClick: () => void refetch() }}>
          {t('error')}
        </StatusMessage>
      )}
      {history?.totalCount === 0 && <StatusMessage>{t('empty')}</StatusMessage>}
      {history && history.totalCount > 0 && (
        <>
          <div className="flex justify-between gap-3 text-xs text-muted">
            <span>{t('count', { count: history.totalCount })}</span>
            <TrailLegend />
          </div>
          <HistoryTable positions={history.items} />
          <div className="flex items-center justify-between gap-2 text-sm">
            <Button disabled={!history.hasPreviousPage} onClick={() => setPage(history.page - 1)}>
              {t('previous')}
            </Button>
            <span className="text-muted">
              {t('page', { page: history.page, totalPages: history.totalPages })}
            </span>
            <Button disabled={!history.hasNextPage} onClick={() => setPage(history.page + 1)}>
              {t('next')}
            </Button>
          </div>
        </>
      )}
    </div>
  );
}

function TrailLegend() {
  const t = useTranslations('history');

  return (
    <span className="flex gap-3">
      <span className="flex items-center gap-1.5">
        <span aria-hidden className="size-2 rounded-full bg-trail-start" />
        {t('trailStart')}
      </span>
      <span className="flex items-center gap-1.5">
        <span aria-hidden className="size-2 rounded-full bg-trail-end" />
        {t('trailEnd')}
      </span>
    </span>
  );
}

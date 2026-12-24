'use client';

import { useTranslations } from 'next-intl';
import { useState } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { Button } from '@/shared/ui/Button';
import { SearchField } from '@/shared/ui/SearchField';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { hasActiveFilter, type VehicleFilter } from '../lib/matchesFilter';
import { VehicleList } from './VehicleList';

interface VehicleSearchPanelProps {
  filter: VehicleFilter;
  onFilterChange: (changes: Partial<VehicleFilter>) => void;
  matches: readonly Vehicle[];
  totalCount: number;
  onSelect: (vehicle: Vehicle) => void;
}

export function VehicleSearchPanel({
  filter,
  onFilterChange,
  matches,
  totalCount,
  onSelect,
}: VehicleSearchPanelProps) {
  const t = useTranslations('vehicles');
  // The URL holds the trimmed filter and follows with a short delay, so the inputs keep their own text.
  const [inputs, setInputs] = useState(filter);
  const isFiltered = hasActiveFilter(filter);

  const changeInputs = (changes: Partial<VehicleFilter>) => {
    setInputs((current) => ({ ...current, ...changes }));
    onFilterChange(changes);
  };

  return (
    <div className="flex min-h-0 flex-1 flex-col">
      <div className="space-y-3 border-b border-border p-3">
        <SearchField
          label={t('search')}
          placeholder={t('searchPlaceholder')}
          value={inputs.search}
          onValueChange={(search) => changeInputs({ search })}
        />
        <SearchField
          label={t('route')}
          placeholder={t('routePlaceholder')}
          value={inputs.route}
          onValueChange={(route) => changeInputs({ route })}
        />
        <div className="flex min-h-9 items-center justify-between gap-2 text-sm text-muted">
          <span>
            {isFiltered
              ? t('filteredCount', { matches: matches.length, total: totalCount })
              : t('count', { total: totalCount })}
          </span>
          {isFiltered && <Button onClick={() => changeInputs({ search: '', route: '' })}>{t('clear')}</Button>}
        </div>
      </div>
      {isFiltered && matches.length === 0 ? (
        <NoMatch />
      ) : (
        <VehicleList vehicles={matches} onSelect={onSelect} />
      )}
    </div>
  );
}

function NoMatch() {
  const t = useTranslations('map');

  return <StatusMessage>{t('noMatch')}</StatusMessage>;
}

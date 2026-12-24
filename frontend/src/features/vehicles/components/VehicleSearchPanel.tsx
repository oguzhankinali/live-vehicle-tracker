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
  // The inputs keep their own text because the URL follows with a short delay. A new key resets them.
  const [resetCount, setResetCount] = useState(0);
  const isFiltered = hasActiveFilter(filter);

  const clearFilter = () => {
    onFilterChange({ search: '', route: '' });
    setResetCount((count) => count + 1);
  };

  return (
    <div className="flex min-h-0 flex-1 flex-col">
      <div key={resetCount} className="space-y-3 border-b border-border p-3">
        <SearchField
          label={t('search')}
          placeholder={t('searchPlaceholder')}
          defaultValue={filter.search}
          onValueChange={(search) => onFilterChange({ search })}
        />
        <SearchField
          label={t('route')}
          placeholder={t('routePlaceholder')}
          defaultValue={filter.route}
          onValueChange={(route) => onFilterChange({ route })}
        />
        <div className="flex min-h-9 items-center justify-between gap-2 text-sm text-muted">
          <span>
            {isFiltered
              ? t('filteredCount', { matches: matches.length, total: totalCount })
              : t('count', { total: totalCount })}
          </span>
          {isFiltered && <Button onClick={clearFilter}>{t('clear')}</Button>}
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

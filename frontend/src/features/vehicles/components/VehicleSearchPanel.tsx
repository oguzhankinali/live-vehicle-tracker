'use client';

import { useTranslations } from 'next-intl';
import { useMemo } from 'react';
import type { Vehicle } from '@/shared/api/types';
import { TRANSPORT_MODES, useLines } from '@/shared/transit';
import { Button } from '@/shared/ui/Button';
import { SearchField } from '@/shared/ui/SearchField';
import { SelectField } from '@/shared/ui/SelectField';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { EMPTY_FILTER, hasActiveFilter, type VehicleFilter } from '../lib/matchesFilter';
import { sortVehicles } from '../lib/sortVehicles';
import { RouteFilterChip } from './RouteFilterChip';
import { VehicleList } from './VehicleList';

const ANY_MODE = 'any';

interface VehicleSearchPanelProps {
  filter: VehicleFilter;
  onFilterChange: (changes: Partial<VehicleFilter>) => void;
  vehicles: readonly Vehicle[];
  matches: readonly Vehicle[];
  onSelect: (vehicle: Vehicle) => void;
}

export function VehicleSearchPanel({ filter, onFilterChange, vehicles, matches, onSelect }: VehicleSearchPanelProps) {
  const t = useTranslations('vehicles');
  const lines = useLines();
  const isFiltered = hasActiveFilter(filter);
  const sortedMatches = useMemo(() => sortVehicles(matches, lines, filter.search), [matches, lines, filter.search]);

  return (
    <div className="flex min-h-0 flex-1 flex-col">
      <div className="space-y-3 border-b border-border p-3">
        <SearchField
          label={t('search')}
          placeholder={t('searchPlaceholder')}
          value={filter.search}
          onValueChange={(search) => onFilterChange({ search })}
        />
        <ModeSelect vehicles={vehicles} mode={filter.mode} onChange={(mode) => onFilterChange({ mode })} />
        {filter.route && <RouteFilterChip route={filter.route} onRemove={() => onFilterChange({ route: '' })} />}
        <div className="flex min-h-9 items-center justify-between gap-2 text-sm text-muted">
          <span>
            {isFiltered
              ? t('filteredCount', { matches: matches.length, total: vehicles.length })
              : t('count', { total: vehicles.length })}
          </span>
          {isFiltered && <Button onClick={() => onFilterChange(EMPTY_FILTER)}>{t('clear')}</Button>}
        </div>
      </div>
      {isFiltered && matches.length === 0 ? (
        <StatusMessage>{t('noMatch')}</StatusMessage>
      ) : (
        <VehicleList vehicles={sortedMatches} onSelect={onSelect} />
      )}
    </div>
  );
}

interface ModeSelectProps {
  vehicles: readonly Vehicle[];
  mode: VehicleFilter['mode'];
  onChange: (mode: VehicleFilter['mode']) => void;
}

/** Offers only what is on the road right now. */
function ModeSelect({ vehicles, mode, onChange }: ModeSelectProps) {
  const t = useTranslations('vehicles');
  const tTransport = useTranslations('transport');
  const lines = useLines();

  const activeModes = new Set(vehicles.map(({ routeId }) => routeId && lines.get(routeId)?.transportMode));
  const modes = TRANSPORT_MODES.filter((candidate) => candidate === mode || activeModes.has(candidate));

  return (
    <SelectField
      label={t('mode')}
      options={[
        { value: ANY_MODE, label: t('anyMode') },
        ...modes.map((value) => ({ value, label: tTransport(`mode.${value}`) })),
      ]}
      value={mode ?? ANY_MODE}
      onValueChange={(value) => onChange(value === ANY_MODE ? null : value)}
    />
  );
}

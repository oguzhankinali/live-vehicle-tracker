import { useSearchParams } from 'next/navigation';
import { useState } from 'react';
import { toTransportMode } from '@/shared/transit';
import { type VehicleFilter } from '../lib/matchesFilter';

/** Starts from the URL and writes every change back, so a filtered view can be shared or reloaded. */
export function useVehicleFilter() {
  const params = useSearchParams();
  const [filter, setFilter] = useState<VehicleFilter>(() => ({
    search: params.get('search') ?? '',
    route: params.get('route') ?? '',
    mode: toTransportMode(params.get('mode')),
  }));

  const changeFilter = (changes: Partial<VehicleFilter>) => {
    const next = { ...filter, ...changes };
    setFilter(next);

    const url = new URL(window.location.href);

    for (const [name, value] of Object.entries(next)) {
      if (value?.trim()) {
        url.searchParams.set(name, value.trim());
      } else {
        url.searchParams.delete(name);
      }
    }

    window.history.replaceState(null, '', url);
  };

  return { filter, changeFilter };
}

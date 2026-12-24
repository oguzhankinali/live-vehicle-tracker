import { useSearchParams } from 'next/navigation';
import { useMemo } from 'react';
import type { VehicleFilter } from '../lib/matchesFilter';

const SEARCH_PARAM = 'search';
const ROUTE_PARAM = 'route';

/** The filter lives only in the URL, so a filtered view can be shared or reloaded. */
export function useVehicleFilter() {
  const params = useSearchParams();
  const search = params.get(SEARCH_PARAM) ?? '';
  const route = params.get(ROUTE_PARAM) ?? '';
  const filter = useMemo<VehicleFilter>(() => ({ search, route }), [search, route]);

  const updateFilter = (changes: Partial<VehicleFilter>) => {
    // Read from the address bar: the hook value lags behind while the user types quickly.
    const url = new URL(window.location.href);

    for (const [name, value] of Object.entries(changes)) {
      if (value.trim()) {
        url.searchParams.set(name, value.trim());
      } else {
        url.searchParams.delete(name);
      }
    }

    window.history.replaceState(null, '', url);
  };

  return { filter, updateFilter };
}

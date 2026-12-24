'use client';

import { useMemo, useState } from 'react';
import { AlertsPanel, RelatedAlerts } from '@/features/alerts';
import { LiveMap } from '@/features/live-map';
import {
  hasActiveFilter,
  matchesFilter,
  useSelectedTrail,
  useVehicleFeed,
  useVehicleFilter,
  useVehicleNames,
  useVehicleSelection,
  VehiclePanel,
  VehicleSearchPanel,
} from '@/features/vehicles';
import type { Vehicle } from '@/shared/api/types';
import { joinParts } from '@/shared/lib/joinParts';
import { useLines } from '@/shared/transit';
import { AppHeader } from './AppHeader';
import { MapNotice } from './MapNotice';
import { Sidebar } from './Sidebar';

const NO_FOCUS: readonly Vehicle[] = [];

/** Combines the features: they know nothing about each other and only meet here. */
export function TrackingScreen() {
  const feed = useVehicleFeed();
  const lines = useLines();
  const getNames = useVehicleNames();
  const { filter, changeFilter } = useVehicleFilter();
  const trail = useSelectedTrail();
  const selectedVehicleId = useVehicleSelection((state) => state.selectedVehicleId);
  const selectVehicle = useVehicleSelection((state) => state.selectVehicle);
  const [mapFocus, setMapFocus] = useState(NO_FOCUS);
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  const vehicles = useMemo(() => Object.values(feed.data ?? {}), [feed.data]);
  const matches = useMemo(
    () =>
      vehicles.filter((vehicle) =>
        matchesFilter(vehicle, vehicle.routeId ? lines.get(vehicle.routeId) : undefined, filter),
      ),
    [vehicles, lines, filter],
  );
  const mapVehicles = useMemo(
    () =>
      matches.map((vehicle) => {
        const { title, lineLabel, vehicleLabel } = getNames(vehicle);
        const { vehicleId, longitude, latitude } = vehicle;

        return { vehicleId, longitude, latitude, title: joinParts([title, lineLabel, vehicleLabel]) };
      }),
    [matches, getNames],
  );
  const selectedVehicle = (selectedVehicleId && feed.data?.[selectedVehicleId]) || null;

  const selectFromList = (vehicle: Vehicle) => {
    selectVehicle(vehicle.vehicleId);
    setMapFocus([vehicle]);
    setIsSidebarOpen(false);
  };

  const showLine = (routeId: string) => {
    changeFilter({ search: '', route: routeId, mode: null });
    setMapFocus(vehicles.filter((vehicle) => vehicle.routeId === routeId));
  };

  return (
    <div className="flex h-dvh flex-col">
      <AppHeader isSidebarOpen={isSidebarOpen} onToggleSidebar={() => setIsSidebarOpen((isOpen) => !isOpen)} />
      <div className="relative flex min-h-0 flex-1">
        <Sidebar
          isOpen={isSidebarOpen}
          vehicles={
            <VehicleSearchPanel
              filter={filter}
              onFilterChange={changeFilter}
              vehicles={vehicles}
              matches={matches}
              onSelect={selectFromList}
            />
          }
          alerts={<AlertsPanel />}
        />
        <main className="relative min-w-0 flex-1">
          <LiveMap
            vehicles={mapVehicles}
            selectedPosition={selectedVehicle}
            trail={trail}
            focus={mapFocus}
            onSelect={selectVehicle}
          />
          <MapNotice
            isPending={feed.isPending}
            isError={feed.isError}
            vehicleCount={vehicles.length}
            matchCount={matches.length}
            isFiltered={hasActiveFilter(filter)}
          />
          {selectedVehicle && (
            // The map keeps this area free when it moves the camera, see visibleArea.ts.
            <aside className="absolute inset-x-0 bottom-0 z-10 h-[55%] border-t border-border bg-surface sm:inset-y-0 sm:left-auto sm:h-auto sm:w-96 sm:border-t-0 sm:border-l">
              <VehiclePanel
                key={selectedVehicle.vehicleId}
                vehicle={selectedVehicle}
                onShowLine={filter.route === selectedVehicle.routeId ? undefined : showLine}
              >
                <RelatedAlerts
                  routeId={selectedVehicle.routeId}
                  stopId={selectedVehicle.stopId}
                  tripId={selectedVehicle.tripId}
                />
              </VehiclePanel>
            </aside>
          )}
        </main>
      </div>
    </div>
  );
}

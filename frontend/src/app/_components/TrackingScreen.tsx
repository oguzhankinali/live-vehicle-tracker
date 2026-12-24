'use client';

import { useState } from 'react';
import { AlertsPanel, RelatedAlerts } from '@/features/alerts';
import { LiveMap } from '@/features/live-map';
import {
  matchesFilter,
  useSelectedTrail,
  useVehicleFeed,
  useVehicleFilter,
  useVehicleSelection,
  VehiclePanel,
  VehicleSearchPanel,
} from '@/features/vehicles';
import type { Vehicle } from '@/shared/api/types';
import { AppHeader } from './AppHeader';
import { MapNotice } from './MapNotice';
import { Sidebar } from './Sidebar';

/** Combines the features: they know nothing about each other and only meet here. */
export function TrackingScreen() {
  const feed = useVehicleFeed();
  const { filter, updateFilter } = useVehicleFilter();
  const trail = useSelectedTrail();
  const selectedVehicleId = useVehicleSelection((state) => state.selectedVehicleId);
  const selectVehicle = useVehicleSelection((state) => state.selectVehicle);
  const [mapFocus, setMapFocus] = useState<Vehicle | null>(null);
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  const vehicles = Object.values(feed.data ?? {});
  const matches = vehicles.filter((vehicle) => matchesFilter(vehicle, filter));
  const selectedVehicle = (selectedVehicleId && feed.data?.[selectedVehicleId]) || null;

  const selectFromList = (vehicle: Vehicle) => {
    selectVehicle(vehicle.vehicleId);
    setMapFocus(vehicle);
    setIsSidebarOpen(false);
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
              onFilterChange={updateFilter}
              matches={matches}
              totalCount={vehicles.length}
              onSelect={selectFromList}
            />
          }
          alerts={<AlertsPanel />}
        />
        <main className="relative min-w-0 flex-1">
          <LiveMap
            vehicles={matches}
            selectedVehicle={selectedVehicle}
            trail={trail}
            focus={mapFocus}
            onSelect={selectVehicle}
          />
          <MapNotice
            isPending={feed.isPending}
            isError={feed.isError}
            vehicleCount={vehicles.length}
            matchCount={matches.length}
          />
          {selectedVehicle && (
            // The map keeps this area free when it moves the camera, see visibleArea.ts.
            <aside className="absolute inset-x-0 bottom-0 z-10 h-[55%] border-t border-border bg-surface sm:inset-y-0 sm:left-auto sm:h-auto sm:w-96 sm:border-t-0 sm:border-l">
              <VehiclePanel key={selectedVehicle.vehicleId} vehicle={selectedVehicle}>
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

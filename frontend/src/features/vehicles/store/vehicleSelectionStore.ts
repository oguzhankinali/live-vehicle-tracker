import { create } from 'zustand';
import { createHistoryWindow, type HistoryRange, type HistoryWindow } from '../lib/historyWindow';

interface VehicleSelectionState {
  selectedVehicleId: string | null;
  /** Set while the history view is open. The map draws the trail of the same window. */
  historyWindow: HistoryWindow | null;
  selectVehicle: (vehicleId: string) => void;
  clearSelection: () => void;
  openHistory: (range: HistoryRange) => void;
  closeHistory: () => void;
}

/** Only what the user picked in the UI. Everything the server knows lives in the query cache. */
export const useVehicleSelection = create<VehicleSelectionState>()((set) => ({
  selectedVehicleId: null,
  historyWindow: null,
  selectVehicle: (vehicleId) =>
    set((state) =>
      state.selectedVehicleId === vehicleId ? state : { selectedVehicleId: vehicleId, historyWindow: null },
    ),
  clearSelection: () => set({ selectedVehicleId: null, historyWindow: null }),
  openHistory: (range) => set({ historyWindow: createHistoryWindow(range, Date.now()) }),
  closeHistory: () => set({ historyWindow: null }),
}));

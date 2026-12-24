import { useQuery } from '@tanstack/react-query';
import { vehicleTrailQuery } from '../api/vehicleQueries';
import { useVehicleSelection } from '../store/vehicleSelectionStore';

/** The trail of the open history view, or null when no trail should be drawn. */
export function useSelectedTrail() {
  const vehicleId = useVehicleSelection((state) => state.selectedVehicleId);
  const historyWindow = useVehicleSelection((state) => state.historyWindow);

  const { data: points } = useQuery(vehicleTrailQuery(vehicleId, historyWindow));

  return historyWindow && points ? { id: `${vehicleId}:${historyWindow.from}`, points } : null;
}

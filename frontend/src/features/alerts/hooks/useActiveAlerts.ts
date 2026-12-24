import { useQuery, useQueryClient } from '@tanstack/react-query';
import { HUB_EVENTS, useHubEvent } from '@/shared/realtime';
import { activeAlertsQuery, alertKeys } from '../api/alertsQuery';

export function useActiveAlerts() {
  const queryClient = useQueryClient();

  useHubEvent(HUB_EVENTS.alertsChanged, () => {
    void queryClient.invalidateQueries({ queryKey: alertKeys.all });
  });

  return useQuery(activeAlertsQuery());
}

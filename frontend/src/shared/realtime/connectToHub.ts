import { HttpTransportType, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { env } from '@/shared/config/env';
import type { ConnectionStatus } from './connectionStore';
import { HUB_EVENTS, type HubEvent } from './hubEvents';

const RECONNECT_DELAYS_MS = [0, 2_000, 5_000, 10_000];
const MAX_RECONNECT_DELAY_MS = 15_000;
const START_RETRY_DELAY_MS = 5_000;

interface HubHandlers {
  onEvent: (event: HubEvent, payload: unknown) => void;
  onStatusChange: (status: ConnectionStatus) => void;
}

/** Keeps one connection to the hub open until the returned function is called. */
export function connectToHub({ onEvent, onStatusChange }: HubHandlers): () => void {
  let isStopped = false;
  let retryTimer: ReturnType<typeof setTimeout> | undefined;

  const connection = new HubConnectionBuilder()
    .withUrl(env.hubUrl, { skipNegotiation: true, transport: HttpTransportType.WebSockets })
    .withAutomaticReconnect({
      nextRetryDelayInMilliseconds: ({ previousRetryCount }) =>
        RECONNECT_DELAYS_MS[previousRetryCount] ?? MAX_RECONNECT_DELAY_MS,
    })
    .configureLogging(LogLevel.None)
    .build();

  const report = (status: ConnectionStatus) => {
    if (!isStopped) {
      onStatusChange(status);
    }
  };

  // Automatic reconnect only covers connections that were open once.
  const start = async () => {
    report('connecting');

    try {
      await connection.start();
      report('connected');
    } catch {
      retryLater();
    }
  };

  const retryLater = () => {
    report('disconnected');

    if (!isStopped) {
      retryTimer = setTimeout(start, START_RETRY_DELAY_MS);
    }
  };

  for (const event of Object.values(HUB_EVENTS)) {
    connection.on(event, (payload: unknown) => onEvent(event, payload));
  }

  connection.onreconnecting(() => report('reconnecting'));
  connection.onreconnected(() => report('connected'));
  connection.onclose(retryLater);

  void start();

  return () => {
    isStopped = true;
    clearTimeout(retryTimer);
    void connection.stop();
  };
}

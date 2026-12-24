import { act } from '@testing-library/react';
import type { connectToHub } from '@/shared/realtime/connectToHub';
import type { HubEvent } from '@/shared/realtime/hubEvents';

type Handlers = Parameters<typeof connectToHub>[0];

let handlers: Handlers | undefined;

/** Replaces connectToHub: vi.mock('@/shared/realtime/connectToHub', () => import('@/test/hubMock')). */
export function connectToHubMock(nextHandlers: Handlers): () => void {
  handlers = nextHandlers;
  nextHandlers.onStatusChange('connected');

  return () => {
    handlers = undefined;
  };
}

export { connectToHubMock as connectToHub };

export function emitHubEvent(event: HubEvent, payload?: unknown): void {
  act(() => handlers?.onEvent(event, payload));
}

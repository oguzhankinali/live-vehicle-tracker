'use client';

import { createContext, useContext, useEffect, useEffectEvent, useState, type ReactNode } from 'react';
import { useConnectionStore } from './connectionStore';
import { connectToHub } from './connectToHub';
import type { HubEvent } from './hubEvents';

type Listener = (payload: unknown) => void;
type Subscribe = (event: HubEvent, listener: Listener) => () => void;

const SubscribeContext = createContext<Subscribe | null>(null);

function createListenerRegistry() {
  const listeners = new Map<HubEvent, Set<Listener>>();

  const subscribe: Subscribe = (event, listener) => {
    const registered = listeners.get(event) ?? new Set();
    listeners.set(event, registered.add(listener));

    return () => {
      registered.delete(listener);
    };
  };

  const emit = (event: HubEvent, payload: unknown) =>
    listeners.get(event)?.forEach((listener) => listener(payload));

  return { subscribe, emit };
}

/** Owns the single hub connection. Features listen to it with useHubEvent. */
export function RealtimeProvider({ children }: { children: ReactNode }) {
  const [{ subscribe, emit }] = useState(createListenerRegistry);
  const setStatus = useConnectionStore((state) => state.setStatus);

  useEffect(() => connectToHub({ onEvent: emit, onStatusChange: setStatus }), [emit, setStatus]);

  return <SubscribeContext value={subscribe}>{children}</SubscribeContext>;
}

export function useHubEvent(event: HubEvent, listener: Listener): void {
  const subscribe = useContext(SubscribeContext);
  const onEvent = useEffectEvent(listener);

  if (!subscribe) {
    throw new Error('useHubEvent must be used inside RealtimeProvider.');
  }

  useEffect(() => subscribe(event, (payload) => onEvent(payload)), [event, subscribe]);
}

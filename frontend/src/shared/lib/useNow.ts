import { useEffect, useState } from 'react';

const ONE_SECOND_MS = 1000;

/** The current time, refreshed on an interval. For texts such as "5 seconds ago". */
export function useNow(intervalMs = ONE_SECOND_MS): number {
  const [now, setNow] = useState(() => Date.now());

  useEffect(() => {
    const timer = setInterval(() => setNow(Date.now()), intervalMs);

    return () => clearInterval(timer);
  }, [intervalMs]);

  return now;
}

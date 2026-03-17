import { useState, useEffect, useRef } from 'react';

/**
 * Tracks elapsed seconds since the timer was activated.
 * Resets whenever `active` becomes false or `resetKey` changes.
 */
export function useCycleTimer(active: boolean, resetKey?: unknown): number {
  const [elapsed, setElapsed] = useState(0);
  const startRef = useRef<number | null>(null);

  useEffect(() => {
    if (!active) {
      setElapsed(0);
      startRef.current = null;
      return;
    }

    setElapsed(0);
    startRef.current = Date.now();

    const interval = setInterval(() => {
      if (startRef.current !== null) {
        setElapsed(Math.floor((Date.now() - startRef.current) / 1000));
      }
    }, 500);

    return () => clearInterval(interval);
  }, [active, resetKey]);

  return elapsed;
}

import { useState, useEffect, useRef } from 'react';

export function useCycleTimer(active: boolean, resetKey?: unknown): number {
  const [elapsed, setElapsed] = useState(0);
  const startRef = useRef<number | null>(null);

  useEffect(() => {
    if (!active) {
      // eslint-disable-next-line react-hooks/set-state-in-effect
      setElapsed(0);
      startRef.current = null;
      return;
    }

    setElapsed(0);
    startRef.current = Date.now();

    const interval = setInterval(() => {
      if (startRef.current !== null) {
        setElapsed(Math.round((Date.now() - startRef.current) / 100) / 10);
      }
    }, 100);

    return () => clearInterval(interval);
  }, [active, resetKey]);

  return elapsed;
}

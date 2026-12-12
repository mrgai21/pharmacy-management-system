import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { api } from '../api/client';
import type { Shift, ShiftSummary } from '../api/types';
import { useAuth } from '../auth/AuthContext';

type ShiftState = {
  shift: Shift | null;
  ready: boolean;
  refresh: () => Promise<void>;
  openShift: (openingCash: number) => Promise<Shift>;
  closeShift: (countedCash: number) => Promise<ShiftSummary>;
};

const ShiftContext = createContext<ShiftState | null>(null);

/**
 * The open shift is shared state: the top bar shows it and the till acts on it, so opening or
 * closing a shift in one place must update the other immediately.
 */
export function ShiftProvider({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  const [shift, setShift] = useState<Shift | null>(null);
  const [ready, setReady] = useState(false);

  const refresh = useCallback(async () => {
    try {
      setShift(await api.currentShift());
    } catch {
      setShift(null);
    } finally {
      setReady(true);
    }
  }, []);

  useEffect(() => {
    if (!user) {
      setShift(null);
      setReady(true);
      return;
    }

    void refresh();
  }, [user, refresh]);

  const openShift = useCallback(async (openingCash: number) => {
    const opened = await api.openShift(openingCash);
    setShift(opened);
    return opened;
  }, []);

  const closeShift = useCallback(async (countedCash: number) => {
    const current = await api.currentShift();

    if (!current) {
      throw new Error('لا توجد وردية مفتوحة.');
    }

    const summary = await api.closeShift(current.id, countedCash);
    setShift(null);
    return summary;
  }, []);

  const value = useMemo(
    () => ({ shift, ready, refresh, openShift, closeShift }),
    [shift, ready, refresh, openShift, closeShift]
  );

  return <ShiftContext.Provider value={value}>{children}</ShiftContext.Provider>;
}

export function useShift() {
  const context = useContext(ShiftContext);

  if (!context) {
    throw new Error('useShift must be used inside ShiftProvider');
  }

  return context;
}

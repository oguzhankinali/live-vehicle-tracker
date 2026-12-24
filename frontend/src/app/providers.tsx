'use client';

import { QueryClientProvider } from '@tanstack/react-query';
import { useLayoutEffect, useState, type ReactNode } from 'react';
import { createQueryClient } from '@/shared/api/createQueryClient';
import { RealtimeProvider } from '@/shared/realtime';
import { applySavedTheme } from '@/shared/theme/applySavedTheme';

export function Providers({ children }: { children: ReactNode }) {
  const [queryClient] = useState(createQueryClient);

  // Another language renders <html> again without running the inline script of the layout.
  useLayoutEffect(applySavedTheme, []);

  return (
    <QueryClientProvider client={queryClient}>
      <RealtimeProvider>{children}</RealtimeProvider>
    </QueryClientProvider>
  );
}

import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { NextIntlClientProvider } from 'next-intl';
import type { ReactNode } from 'react';
import messages from '@/i18n/messages/en.json';
import { TIME_ZONE } from '@/i18n/timeZone';
import { RealtimeProvider } from '@/shared/realtime';

/** Renders with the English texts. Tests that need hub events mock connectToHub. */
export function renderWithProviders(ui: ReactNode) {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  return {
    queryClient,
    user: userEvent.setup(),
    ...render(
      <NextIntlClientProvider locale="en" timeZone={TIME_ZONE} messages={messages}>
        <QueryClientProvider client={queryClient}>
          <RealtimeProvider>{ui}</RealtimeProvider>
        </QueryClientProvider>
      </NextIntlClientProvider>,
    ),
  };
}

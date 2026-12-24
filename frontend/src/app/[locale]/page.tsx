import { hasLocale } from 'next-intl';
import { getTranslations, setRequestLocale } from 'next-intl/server';
import { notFound } from 'next/navigation';
import { Suspense } from 'react';
import { routing } from '@/i18n/routing';
import { StatusMessage } from '@/shared/ui/StatusMessage';
import { TrackingScreen } from '../_components/TrackingScreen';

export default async function HomePage({ params }: PageProps<'/[locale]'>) {
  const { locale } = await params;

  if (!hasLocale(routing.locales, locale)) {
    notFound();
  }

  setRequestLocale(locale);
  const t = await getTranslations('app');

  // The screen reads the filter from the URL, which is only known in the browser.
  return (
    <Suspense fallback={<StatusMessage>{t('loading')}</StatusMessage>}>
      <TrackingScreen />
    </Suspense>
  );
}

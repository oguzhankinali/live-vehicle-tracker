import { useLocale } from 'next-intl';
import { useSearchParams } from 'next/navigation';
import { Link, usePathname } from '@/i18n/navigation';

const OTHER_LANGUAGE = {
  tr: { locale: 'en', name: 'English' },
  en: { locale: 'tr', name: 'Türkçe' },
} as const;

export function LanguageLink() {
  const { locale, name } = OTHER_LANGUAGE[useLocale()];
  const pathname = usePathname();
  const query = Object.fromEntries(useSearchParams());

  return (
    <Link
      href={{ pathname, query }}
      locale={locale}
      lang={locale}
      className="inline-flex h-9 items-center rounded-md px-2 text-sm text-primary underline"
    >
      {name}
    </Link>
  );
}

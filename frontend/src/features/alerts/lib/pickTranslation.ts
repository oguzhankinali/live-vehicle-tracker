import type { AlertText } from '@/shared/api/types';

const FALLBACK_LANGUAGE = 'en';

/**
 * The best available text: the reader's language, then English, then a text without a stated
 * language (the operator's own language), then whatever is there.
 */
export function pickTranslation(texts: readonly AlertText[], locale: string): AlertText | undefined {
  const findLanguage = (language: string | null) => texts.find((text) => text.language === language);

  return findLanguage(locale) ?? findLanguage(FALLBACK_LANGUAGE) ?? findLanguage(null) ?? texts[0];
}

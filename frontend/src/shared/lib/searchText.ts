/**
 * Lower case without diacritics, so that "bodo" finds "Bodø" on a keyboard without Norwegian
 * letters. The same rule as SearchTextExtensions.cs in the backend.
 */
export const toSearchText = (value: string) =>
  value
    .normalize('NFD')
    .replace(/\p{Mn}/gu, '')
    .toLowerCase()
    // These two are letters of their own and have no decomposed form.
    .replaceAll('ø', 'o')
    .replaceAll('æ', 'ae');

export const toSearchWords = (term: string) => toSearchText(term).split(/\s+/).filter(Boolean);

/** Expects a word from toSearchWords. */
export const containsWord = (value: string | null | undefined, word: string) =>
  value ? toSearchText(value).includes(word) : false;

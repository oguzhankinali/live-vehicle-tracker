import { expect, test } from 'vitest';
import { pickTranslation } from './pickTranslation';

const norwegian = { text: 'Stengt', language: 'no' };
const english = { text: 'Closed', language: 'en' };
const unstated = { text: 'Ukjent', language: null };

test.each([
  ['the own language', [norwegian, english], 'no', norwegian],
  ['English when the own language is missing', [norwegian, unstated, english], 'tr', english],
  ['a text without a stated language before a foreign one', [norwegian, unstated], 'tr', unstated],
  ['whatever is left', [norwegian], 'tr', norwegian],
  ['nothing without texts', [], 'tr', undefined],
])('picks %s', (_, texts, locale, expected) => {
  expect(pickTranslation(texts, locale)).toBe(expected);
});

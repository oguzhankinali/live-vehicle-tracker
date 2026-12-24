import { expect, test } from 'vitest';
import { containsWord, toSearchText, toSearchWords } from './searchText';

test.each([
  ['Bodø', 'bodo'],
  ['ÅLESUND', 'alesund'],
  ['Sæbø', 'saebo'],
])('%s can be typed as %s', (value, expected) => {
  expect(toSearchText(value)).toBe(expected);
});

test('a term is split into words', () => {
  expect(toSearchWords('  AtB  13 ')).toEqual(['atb', '13']);
  expect(toSearchWords('   ')).toEqual([]);
});

test('missing values contain nothing', () => {
  expect(containsWord(null, 'a')).toBe(false);
});

import { expect, test } from 'vitest';
import en from './messages/en.json';
import tr from './messages/tr.json';

function listKeys(value: object, prefix = ''): string[] {
  return Object.entries(value).flatMap(([key, child]) =>
    typeof child === 'object' && child !== null
      ? listKeys(child, `${prefix}${key}.`)
      : [`${prefix}${key}`],
  );
}

test('both languages define the same messages', () => {
  expect(listKeys(en).sort()).toEqual(listKeys(tr).sort());
});

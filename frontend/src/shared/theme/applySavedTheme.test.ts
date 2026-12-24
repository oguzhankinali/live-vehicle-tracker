import { afterEach, describe, expect, it, vi } from 'vitest';
import { applySavedTheme } from './applySavedTheme';

const setSystemTheme = (theme: 'light' | 'dark') =>
  vi.stubGlobal('matchMedia', () => ({ matches: theme === 'dark' }));

afterEach(() => {
  localStorage.clear();
  vi.unstubAllGlobals();
});

describe('applySavedTheme', () => {
  it.each(['light', 'dark'] as const)('follows a %s system without a saved choice', (theme) => {
    setSystemTheme(theme);

    applySavedTheme();

    expect(document.documentElement.dataset.theme).toBe(theme);
  });

  it('prefers the saved choice', () => {
    setSystemTheme('dark');
    localStorage.setItem('theme', 'light');

    applySavedTheme();

    expect(document.documentElement.dataset.theme).toBe('light');
  });

  it('works as the text of an inline script', () => {
    setSystemTheme('dark');

    new Function(`(${applySavedTheme.toString()})()`)();

    expect(document.documentElement.dataset.theme).toBe('dark');
  });
});

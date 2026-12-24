import { useSyncExternalStore } from 'react';

export type Theme = 'light' | 'dark';

const readTheme = (): Theme => (document.documentElement.dataset.theme === 'dark' ? 'dark' : 'light');

function subscribe(onChange: () => void) {
  const observer = new MutationObserver(onChange);
  observer.observe(document.documentElement, { attributeFilter: ['data-theme'] });

  return () => observer.disconnect();
}

/** The data-theme attribute of <html> is the only place that holds the theme, because the CSS needs it there. */
export const useTheme = (): Theme => useSyncExternalStore(subscribe, readTheme, () => 'light');

export function saveTheme(theme: Theme): void {
  document.documentElement.dataset.theme = theme;

  try {
    localStorage.setItem('theme', theme);
  } catch {
    // The browser blocks storage: the choice lasts until the page is closed.
  }
}

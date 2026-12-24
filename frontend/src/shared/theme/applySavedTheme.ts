/**
 * Sets the theme on <html>: the saved choice, otherwise the setting of the operating system.
 * The layout also sends this function as an inline script, so that a dark page never starts white.
 * For that reason it must not use anything from outside its own body.
 */
export function applySavedTheme(): void {
  let saved: string | null = null;

  try {
    saved = localStorage.getItem('theme');
  } catch {
    // The browser blocks storage: the system setting is used.
  }

  const isDark = saved ? saved === 'dark' : matchMedia('(prefers-color-scheme: dark)').matches;
  document.documentElement.dataset.theme = isDark ? 'dark' : 'light';
}

type ColorToken = 'primary' | 'selected' | 'surface' | 'trail' | 'trail-start' | 'trail-end';

/** MapLibre cannot read CSS variables, so the design tokens of globals.css are resolved here. */
export const readColorToken = (token: ColorToken) =>
  getComputedStyle(document.documentElement).getPropertyValue(`--color-${token}`).trim();

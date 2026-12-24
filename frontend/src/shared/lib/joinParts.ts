/** "Line 13 · AtB". Missing parts are left out. */
export const joinParts = (parts: readonly (string | null | undefined)[]) => parts.filter(Boolean).join(' · ');

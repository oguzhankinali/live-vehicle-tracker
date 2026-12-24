/** Case-insensitive partial match. An empty term matches nothing here; callers treat it as "no filter". */
export function includesText(value: string | null | undefined, term: string): boolean {
  return value?.toLowerCase().includes(term.trim().toLowerCase()) ?? false;
}

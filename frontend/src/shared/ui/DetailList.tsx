import type { ReactNode } from 'react';

export function DetailList({ children }: { children: ReactNode }) {
  return <dl className="divide-y divide-border text-sm">{children}</dl>;
}

interface DetailItemProps {
  label: string;
  /** Null when the value is not known: the row is left out. */
  children: ReactNode;
}

export function DetailItem({ label, children }: DetailItemProps) {
  if (children === null || children === undefined) {
    return null;
  }

  return (
    <div className="flex justify-between gap-4 py-2">
      <dt className="shrink-0 text-muted">{label}</dt>
      <dd className="min-w-0 text-right wrap-anywhere">{children}</dd>
    </div>
  );
}

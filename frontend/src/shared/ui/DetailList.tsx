import type { ReactNode } from 'react';

export function DetailList({ children }: { children: ReactNode }) {
  return <dl className="divide-y divide-border text-sm">{children}</dl>;
}

interface DetailItemProps {
  label: string;
  title?: string;
  children: ReactNode;
}

export function DetailItem({ label, title, children }: DetailItemProps) {
  return (
    <div className="flex justify-between gap-4 py-2">
      <dt className="shrink-0 text-muted">{label}</dt>
      <dd className="min-w-0 text-right wrap-anywhere" title={title}>
        {children}
      </dd>
    </div>
  );
}

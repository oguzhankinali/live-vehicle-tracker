import type { ComponentProps } from 'react';

type SearchFieldProps = Omit<ComponentProps<'input'>, 'type' | 'onChange'> & {
  label: string;
  onValueChange: (value: string) => void;
};

export function SearchField({ label, onValueChange, ...props }: SearchFieldProps) {
  return (
    <label className="block">
      <span className="mb-1 block text-xs font-medium text-muted">{label}</span>
      <input
        type="search"
        // 16px on phones: iOS zooms into smaller inputs.
        className="h-9 w-full rounded-md border border-border bg-surface px-2.5 text-base placeholder:text-muted sm:text-sm"
        onChange={(event) => onValueChange(event.target.value)}
        {...props}
      />
    </label>
  );
}

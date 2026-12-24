import { cn } from '@/shared/lib/cn';

interface SegmentedControlProps<T extends string> {
  label: string;
  options: readonly { value: T; label: string }[];
  /** Undefined when nothing is selected. */
  value: T | undefined;
  onChange: (value: T) => void;
}

export function SegmentedControl<T extends string>({
  label,
  options,
  value,
  onChange,
}: SegmentedControlProps<T>) {
  return (
    <div role="group" aria-label={label} className="flex rounded-md border border-border bg-subtle p-0.5">
      {options.map((option) => (
        <button
          key={option.value}
          type="button"
          aria-pressed={option.value === value}
          onClick={() => onChange(option.value)}
          className={cn(
            'min-h-8 flex-1 rounded-md px-2 text-sm text-muted',
            option.value === value && 'bg-surface font-medium text-foreground ring-1 ring-border',
          )}
        >
          {option.label}
        </button>
      ))}
    </div>
  );
}

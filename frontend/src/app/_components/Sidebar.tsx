import { useTranslations } from 'next-intl';
import { useState, type ReactNode } from 'react';
import { cn } from '@/shared/lib/cn';
import { SegmentedControl } from '@/shared/ui/SegmentedControl';

type Tab = 'vehicles' | 'alerts';

interface SidebarProps {
  /** Only matters on small screens. On large ones the sidebar is always visible. */
  isOpen: boolean;
  vehicles: ReactNode;
  alerts: ReactNode;
}

export function Sidebar({ isOpen, vehicles, alerts }: SidebarProps) {
  const t = useTranslations();
  const [tab, setTab] = useState<Tab>('vehicles');

  return (
    <aside
      className={cn(
        'absolute inset-y-0 left-0 z-20 w-full flex-col border-r border-border bg-surface sm:w-80 lg:static lg:flex',
        isOpen ? 'flex' : 'hidden',
      )}
    >
      <div className="border-b border-border p-3">
        <SegmentedControl
          label={t('app.panels')}
          options={[
            { value: 'vehicles', label: t('vehicles.tab') },
            { value: 'alerts', label: t('alerts.tab') },
          ]}
          value={tab}
          onChange={setTab}
        />
      </div>
      {tab === 'vehicles' ? vehicles : alerts}
    </aside>
  );
}

import { PanelLeft } from 'lucide-react';
import { useTranslations } from 'next-intl';
import { SystemStatusDialog } from '@/features/system-status';
import { Button } from '@/shared/ui/Button';
import { ConnectionStatus } from './ConnectionStatus';
import { LanguageLink } from './LanguageLink';
import { ThemeToggle } from './ThemeToggle';

interface AppHeaderProps {
  isSidebarOpen: boolean;
  onToggleSidebar: () => void;
}

export function AppHeader({ isSidebarOpen, onToggleSidebar }: AppHeaderProps) {
  const t = useTranslations('app');

  return (
    <header className="flex items-center justify-between gap-2 border-b border-border px-3 py-2">
      <div className="flex min-w-0 items-center gap-2 sm:gap-3">
        <Button
          size="icon"
          className="lg:hidden"
          aria-label={t('panels')}
          aria-expanded={isSidebarOpen}
          onClick={onToggleSidebar}
        >
          <PanelLeft aria-hidden className="size-4" />
        </Button>
        <h1 className="hidden truncate font-semibold sm:block">{t('title')}</h1>
        <ConnectionStatus />
      </div>
      <div className="flex shrink-0 items-center gap-2">
        <SystemStatusDialog />
        <ThemeToggle />
        <LanguageLink />
      </div>
    </header>
  );
}

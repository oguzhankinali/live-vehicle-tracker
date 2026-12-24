import { Moon, Sun } from 'lucide-react';
import { useTranslations } from 'next-intl';
import { saveTheme, useTheme } from '@/shared/theme/useTheme';
import { Button } from '@/shared/ui/Button';

export function ThemeToggle() {
  const t = useTranslations('theme');
  const nextTheme = useTheme() === 'dark' ? 'light' : 'dark';
  const Icon = nextTheme === 'dark' ? Moon : Sun;

  return (
    <Button size="icon" aria-label={t(nextTheme)} title={t(nextTheme)} onClick={() => saveTheme(nextTheme)}>
      <Icon aria-hidden className="size-4" />
    </Button>
  );
}

import { useTranslation } from 'react-i18next';
import { getStoredTheme, setTheme, type ThemePreference } from './theme';
import { useState } from 'react';

const ORDER: ThemePreference[] = ['light', 'dark', 'system'];
const ICONS: Record<ThemePreference, string> = { light: '☀️', dark: '🌙', system: '🖥️' };

export default function ThemeToggle() {
  const { t } = useTranslation();
  const [pref, setPref] = useState<ThemePreference>(getStoredTheme());

  const cycle = () => {
    const next = ORDER[(ORDER.indexOf(pref) + 1) % ORDER.length];
    setPref(next);
    setTheme(next);
  };

  return (
    <button
      type="button"
      onClick={cycle}
      aria-label={t('profile.theme') + ': ' + t(`profile.theme${pref[0].toUpperCase()}${pref.slice(1)}`)}
      title={t(`profile.theme${pref[0].toUpperCase()}${pref.slice(1)}`)}
      className="flex h-9 w-9 items-center justify-center rounded-full border border-[var(--color-border)] bg-[var(--color-surface)] text-base"
    >
      <span aria-hidden="true">{ICONS[pref]}</span>
    </button>
  );
}

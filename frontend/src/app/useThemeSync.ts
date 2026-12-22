import { useEffect } from 'react';
import { applyTheme, getStoredTheme, watchSystemTheme } from './theme';

// Re-applies the theme on mount (covers cases where the inline FOUC script in index.html
// raced a stale value) and keeps it in sync with OS-level scheme changes when set to "system".
export function useThemeSync() {
  useEffect(() => {
    applyTheme(getStoredTheme());
    return watchSystemTheme(() => applyTheme(getStoredTheme()));
  }, []);
}

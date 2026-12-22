import { useEffect, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { useTranslation } from 'react-i18next';

interface BeforeInstallPromptEvent extends Event {
  prompt: () => Promise<void>;
  userChoice: Promise<{ outcome: 'accepted' | 'dismissed' }>;
}

const DISMISSED_KEY = 'maza-install-dismissed';

export default function InstallPrompt() {
  const { t } = useTranslation();
  const [deferredEvent, setDeferredEvent] = useState<BeforeInstallPromptEvent | null>(null);
  const [visible, setVisible] = useState(false);

  useEffect(() => {
    const handler = (e: Event) => {
      e.preventDefault();
      if (localStorage.getItem(DISMISSED_KEY)) return;
      setDeferredEvent(e as BeforeInstallPromptEvent);
      setVisible(true);
    };
    window.addEventListener('beforeinstallprompt', handler);
    return () => window.removeEventListener('beforeinstallprompt', handler);
  }, []);

  const dismiss = () => {
    setVisible(false);
    localStorage.setItem(DISMISSED_KEY, '1');
  };

  const install = async () => {
    if (!deferredEvent) return;
    setVisible(false);
    await deferredEvent.prompt();
    const choice = await deferredEvent.userChoice;
    if (choice.outcome !== 'accepted') {
      localStorage.setItem(DISMISSED_KEY, '1');
    }
    setDeferredEvent(null);
  };

  return (
    <AnimatePresence>
      {visible && (
        <motion.div
          initial={{ y: 80, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          exit={{ y: 80, opacity: 0 }}
          transition={{ type: 'spring', damping: 22, stiffness: 260 }}
          className="fixed inset-x-3 bottom-[calc(env(safe-area-inset-bottom)+64px)] z-40 flex items-center gap-3 rounded-2xl border border-lapis-100 bg-[var(--color-surface)] p-3 shadow-warm-lg dark:border-lapis-900/50 md:bottom-4 md:left-auto md:right-4 md:w-80"
        >
          <span className="flex h-11 w-11 flex-shrink-0 items-center justify-center rounded-xl bg-gradient-to-br from-lapis-700 to-saffron-500 text-xl">
            🍽️
          </span>
          <div className="flex-1 min-w-0">
            <p className="text-sm font-bold text-lapis-900 dark:text-cream-100">
              {t('pwa.installTitle', 'Установите Maza')}
            </p>
            <p className="text-xs text-[var(--color-text-muted)]">
              {t('pwa.installText', 'Быстрый доступ с главного экрана, работает офлайн')}
            </p>
          </div>
          <div className="flex flex-shrink-0 flex-col gap-1">
            <button
              onClick={install}
              className="rounded-full bg-lapis-700 px-3 py-1.5 text-xs font-bold text-white hover:bg-lapis-900 dark:bg-saffron-500 dark:text-lapis-900 cursor-pointer"
            >
              {t('pwa.install', 'Установить')}
            </button>
            <button
              onClick={dismiss}
              className="text-[11px] text-[var(--color-text-muted)] hover:text-[var(--color-text)] cursor-pointer"
            >
              {t('pwa.notNow', 'Не сейчас')}
            </button>
          </div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}

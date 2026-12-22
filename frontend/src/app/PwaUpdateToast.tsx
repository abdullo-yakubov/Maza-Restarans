import { AnimatePresence, motion } from 'framer-motion';
import { useTranslation } from 'react-i18next';

interface PwaUpdateToastProps {
  needRefresh: boolean;
  offlineReady: boolean;
  onUpdate: () => void;
  onDismiss: () => void;
}

export default function PwaUpdateToast({ needRefresh, offlineReady, onUpdate, onDismiss }: PwaUpdateToastProps) {
  const { t } = useTranslation();
  const visible = needRefresh || offlineReady;

  return (
    <AnimatePresence>
      {visible && (
        <motion.div
          role="status"
          aria-live="polite"
          initial={{ y: 80, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          exit={{ y: 80, opacity: 0 }}
          transition={{ type: 'spring', damping: 22, stiffness: 260 }}
          className="fixed inset-x-3 bottom-[calc(env(safe-area-inset-bottom)+64px)] z-40 flex items-center gap-3 rounded-2xl border border-lapis-100 bg-[var(--color-surface)] p-3 shadow-warm-lg dark:border-lapis-900/50 md:bottom-4 md:left-auto md:right-4 md:w-80"
        >
          <span className="flex h-9 w-9 flex-shrink-0 items-center justify-center rounded-xl bg-gradient-to-br from-lapis-700 to-saffron-500 text-lg">
            {needRefresh ? '⬆️' : '✅'}
          </span>
          <p className="flex-1 text-sm font-medium text-[var(--color-text)]">
            {needRefresh ? t('pwa.updateAvailable') : t('pwa.offlineReady')}
          </p>
          <div className="flex flex-shrink-0 flex-col gap-1">
            {needRefresh && (
              <button
                onClick={onUpdate}
                className="rounded-full bg-lapis-700 px-3 py-1.5 text-xs font-bold text-white hover:bg-lapis-900 dark:bg-saffron-500 dark:text-lapis-900 cursor-pointer"
              >
                {t('pwa.updateAction')}
              </button>
            )}
            <button
              onClick={onDismiss}
              className="text-[11px] text-[var(--color-text-muted)] hover:text-[var(--color-text)] cursor-pointer"
            >
              {t('pwa.dismiss')}
            </button>
          </div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}

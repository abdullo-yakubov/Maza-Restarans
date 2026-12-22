import { motion, AnimatePresence } from 'framer-motion';

const ROULETTE_EMOJIS = ['🍛', '🫖', '🍢', '☕', '🥙', '🍲', '🎊', '🌳', '🍽'];

/** Full-screen roulette spin shown while the "Surprise me" request is in flight. */
export default function SurpriseRoulette({ active }: { active: boolean }) {
  return (
    <AnimatePresence>
      {active && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          className="fixed inset-0 z-50 flex items-center justify-center bg-lapis-900/60 backdrop-blur-sm"
        >
          <motion.div
            initial={{ scale: 0.7, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            exit={{ scale: 0.7, opacity: 0 }}
            transition={{ type: 'spring', damping: 18, stiffness: 260 }}
            className="flex flex-col items-center gap-4"
          >
            <div className="relative flex h-28 w-28 items-center justify-center rounded-full bg-[var(--color-surface)] shadow-warm-lg">
              <motion.div
                className="absolute inset-0 rounded-full border-4 border-dashed border-saffron-500"
                animate={{ rotate: 360 }}
                transition={{ duration: 1.2, repeat: Infinity, ease: 'linear' }}
              />
              <motion.span
                key="roulette-emoji"
                className="text-5xl"
                animate={{ rotate: [0, 15, -15, 0] }}
                transition={{ duration: 0.5, repeat: Infinity }}
              >
                🎲
              </motion.span>
            </div>

            <div className="flex gap-2">
              {ROULETTE_EMOJIS.map((emoji, i) => (
                <motion.span
                  key={emoji}
                  className="text-2xl"
                  animate={{ y: [0, -10, 0], opacity: [0.4, 1, 0.4] }}
                  transition={{ duration: 0.8, repeat: Infinity, delay: i * 0.08 }}
                >
                  {emoji}
                </motion.span>
              ))}
            </div>

            <p className="font-display text-base font-bold text-cream-50">Подбираем место...</p>
          </motion.div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}

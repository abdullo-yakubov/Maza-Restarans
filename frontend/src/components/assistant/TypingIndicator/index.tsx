/* eslint-disable @typescript-eslint/no-explicit-any */
import { motion, useReducedMotion } from 'framer-motion';
import { Avatar } from '../../../shared/ui/avatar';

export default function TypingIndicator() {
  const shouldReduceMotion = useReducedMotion();

  const dotVariants: any = {
    animate: (i: number) => ({
      scale: shouldReduceMotion ? 1 : [1, 1.4, 1],
      transition: {
        duration: 0.4,
        repeat: Infinity,
        repeatType: 'reverse' as const,
        delay: i * 0.15,
        ease: 'easeInOut',
      },
    }),
  };

  return (
    <motion.div
      initial={{ opacity: 0, y: 8 }}
      animate={{ opacity: 1, y: 0 }}
      exit={{ opacity: 0 }}
      className="flex items-end gap-2"
    >
      <Avatar className="bg-lapis-700 text-cream-100 font-bold">M</Avatar>
      <div className="flex items-center gap-1.5 rounded-2xl rounded-bl-sm border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-3 shadow-sm">
        {[0, 1, 2].map((i) => (
          <motion.span
            key={i}
            custom={i}
            variants={dotVariants}
            animate="animate"
            className="h-2 w-2 rounded-full bg-saffron-500"
          />
        ))}
      </div>
    </motion.div>
  );
}

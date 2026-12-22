import { motion } from 'framer-motion';

interface QuickAction {
  emoji: string;
  label: string;
  query: string;
}

const QUICK_ACTIONS: QuickAction[] = [
  { emoji: '🍛', label: 'Плов', query: 'Где вкусный плов недорого?' },
  { emoji: '☕', label: 'Кофе', query: 'Хочу хорошую кофейню рядом' },
  { emoji: '💑', label: 'Свидание', query: 'Уютное место для свидания вечером' },
  { emoji: '👨‍👩‍👧', label: 'Семья', query: 'Куда сходить с семьёй и детьми?' },
];

export default function QuickActions({ onSelect }: { onSelect: (query: string) => void }) {
  return (
    <div className="flex flex-wrap justify-center gap-2">
      {QUICK_ACTIONS.map((action, i) => (
        <motion.button
          key={action.label}
          initial={{ opacity: 0, y: 8 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: i * 0.05, duration: 0.25 }}
          whileHover={{ scale: 1.04 }}
          whileTap={{ scale: 0.97 }}
          onClick={() => onSelect(action.query)}
          className="flex items-center gap-1.5 rounded-full border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-2 text-sm font-medium shadow-sm hover:border-purple-400 hover:text-purple-600 transition-colors cursor-pointer"
        >
          <span>{action.emoji}</span>
          <span>{action.label}</span>
        </motion.button>
      ))}
    </div>
  );
}

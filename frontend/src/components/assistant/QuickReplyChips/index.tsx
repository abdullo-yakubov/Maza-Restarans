import { motion, AnimatePresence } from 'framer-motion';

interface QuickReplyChipsProps {
  chips: string[];
  onSelect: (chipText: string) => void;
}

export default function QuickReplyChips({ chips, onSelect }: QuickReplyChipsProps) {
  if (!chips || chips.length === 0) return null;

  return (
    <div className="flex w-full overflow-x-auto pb-2 scrollbar-none">
      <div className="flex gap-2 px-1">
        <AnimatePresence>
          {chips.map((chip, index) => (
            <motion.button
              key={chip}
              initial={{ opacity: 0, scale: 0.9, y: 5 }}
              animate={{ opacity: 1, scale: 1, y: 0 }}
              exit={{ opacity: 0, scale: 0.9, y: -5 }}
              transition={{ duration: 0.2, delay: index * 0.04 }}
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={() => onSelect(chip)}
              className="flex-shrink-0 rounded-full border border-saffron-500 bg-transparent px-4 py-1.5 text-sm font-medium text-saffron-700 dark:text-saffron-300 transition-colors hover:bg-saffron-500 hover:text-white dark:hover:bg-saffron-500 cursor-pointer"
            >
              {chip}
            </motion.button>
          ))}
        </AnimatePresence>
      </div>
    </div>
  );
}

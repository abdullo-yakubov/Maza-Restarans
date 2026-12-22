import { motion } from 'framer-motion';
import type { VenueListItem } from '../../catalog/venuesApi';
import VenueCard from '../../catalog/components/VenueCard';
import VenueCardSkeleton from '../../catalog/components/VenueCardSkeleton';
import { Avatar } from '../../../shared/ui/avatar';

export interface ChatMessage {
  id: string;
  sender: 'user' | 'assistant';
  text: string;
  venues?: VenueListItem[];
  isError?: boolean;
}

export default function MessageBubble({ message }: { message: ChatMessage }) {
  const isUser = message.sender === 'user';

  return (
    <motion.div
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.25, ease: 'easeOut' }}
      className={`flex items-end gap-2 ${isUser ? 'justify-end' : 'justify-start'}`}
    >
      {!isUser && <Avatar className="bg-purple-600 text-white">✨</Avatar>}

      <div className={`flex max-w-[85%] flex-col gap-3 ${isUser ? 'items-end' : 'items-start'}`}>
        <div
          className={`rounded-2xl px-4 py-3 text-sm shadow-sm ${
            isUser
              ? 'rounded-br-sm bg-purple-600 text-white'
              : message.isError
                ? 'rounded-bl-sm border border-red-300 bg-red-50 text-red-700 dark:border-red-900 dark:bg-red-950/40 dark:text-red-300'
                : 'rounded-bl-sm border border-[var(--color-border)] bg-[var(--color-surface)]'
          }`}
        >
          <p className="whitespace-pre-wrap">{message.text}</p>
        </div>

        {message.venues && message.venues.length > 0 && (
          <div className="grid w-full gap-3 sm:grid-cols-2">
            {message.venues.map((v) => (
              <VenueCard key={v.id} venue={v} />
            ))}
          </div>
        )}
      </div>
    </motion.div>
  );
}

export function MessageVenuesSkeleton() {
  return (
    <div className="grid w-full gap-3 pl-10 sm:grid-cols-2 sm:pl-10">
      <VenueCardSkeleton />
      <VenueCardSkeleton />
    </div>
  );
}

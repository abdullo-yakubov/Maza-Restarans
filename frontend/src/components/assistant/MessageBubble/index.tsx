import { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import type { VenueListItem } from '../../../features/catalog/venuesApi';
import VenueCardInline from '../VenueCardInline';
import { Avatar } from '../../../shared/ui/avatar';

export interface ChatMessage {
  id: string;
  role: 'user' | 'assistant';
  text: string;
  suggestions?: VenueListItem[];
  timestamp: Date;
  isError?: boolean;
}

function parseMarkdownLite(text: string) {
  return text.split('\n').map((line, lineIdx) => {
    const parts = line.split(/(\*\*.*?\*\*)/g);
    const content = parts.map((part, partIdx) => {
      if (part.startsWith('**') && part.endsWith('**')) {
        return <strong key={partIdx} className="font-bold">{part.slice(2, -2)}</strong>;
      }
      return part;
    });
    return (
      <span key={lineIdx} className="block min-h-[1em]">
        {content}
      </span>
    );
  });
}

/** Reveals `text` a few characters at a time to fake an LLM streaming response. */
function useStreamedText(text: string, enabled: boolean) {
  const [revealCount, setRevealCount] = useState(enabled ? 0 : text.length);

  useEffect(() => {
    if (!enabled) return;
    let i = 0;
    const CHARS_PER_TICK = 3;
    const interval = setInterval(() => {
      i += CHARS_PER_TICK;
      setRevealCount(i);
      if (i >= text.length) clearInterval(interval);
    }, 18);
    return () => clearInterval(interval);
  }, [text, enabled]);

  return enabled ? text.slice(0, revealCount) : text;
}

export default function MessageBubble({ message, streaming = false }: { message: ChatMessage; streaming?: boolean }) {
  const isUser = message.role === 'user';
  const displayedText = useStreamedText(message.text, streaming && !isUser);
  const timeString = message.timestamp.toLocaleTimeString(undefined, {
    hour: '2-digit',
    minute: '2-digit',
  });

  return (
    <motion.div
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.25, ease: 'easeOut' }}
      className={`flex items-end gap-2 w-full ${isUser ? 'justify-end' : 'justify-start'}`}
    >
      {!isUser && <Avatar className="bg-lapis-700 text-cream-100 font-bold">M</Avatar>}

      <div className={`flex max-w-[85%] flex-col gap-1 ${isUser ? 'items-end' : 'items-start'}`}>
        <div
          className={`rounded-2xl px-4 py-3 text-sm shadow-sm ${
            isUser
              ? 'rounded-br-sm bg-lapis-700 text-white dark:bg-lapis-500'
              : message.isError
                ? 'rounded-bl-sm border border-pomegranate-500/20 bg-pomegranate-500/10 text-pomegranate-700 dark:text-pomegranate-500'
                : 'rounded-bl-sm border border-lapis-100 bg-cream-50 text-lapis-900 dark:border-lapis-900/50 dark:bg-lapis-900/90 dark:text-cream-100'
          }`}
        >
          <div className="space-y-0.5">
            {parseMarkdownLite(displayedText)}
            {streaming && !isUser && displayedText.length < message.text.length && (
              <span className="ml-0.5 inline-block h-3.5 w-[2px] animate-pulse bg-saffron-500 align-middle" />
            )}
          </div>
        </div>

        <span className="text-[10px] text-[var(--color-text-muted)] px-1">{timeString}</span>

        {message.suggestions && message.suggestions.length > 0 && displayedText.length >= message.text.length && (
          <motion.div
            initial={{ opacity: 0, y: 6 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.3 }}
            className="mt-2 flex flex-col gap-2 w-full"
          >
            {message.suggestions.map((venue) => (
              <VenueCardInline key={venue.id} venue={venue} />
            ))}
          </motion.div>
        )}
      </div>
    </motion.div>
  );
}

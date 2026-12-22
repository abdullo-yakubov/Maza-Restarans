import { useState, useRef, useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { AnimatePresence, motion } from 'framer-motion';
import { useAiChatMutation, useAiSurpriseMutation } from '../aiChatApi';
import MessageBubble, { type ChatMessage } from '../../../components/assistant/MessageBubble';
import TypingIndicator from '../../../components/assistant/TypingIndicator';
import QuickReplyChips from '../../../components/assistant/QuickReplyChips';
import AssistantInput from '../../../components/assistant/AssistantInput';
import SurpriseRoulette from '../../../components/assistant/SurpriseRoulette';
import type { VenueListItem } from '../../catalog/venuesApi';

export default function ChatContainer() {
  const { t } = useTranslation();
  const [messages, setMessages] = useState<ChatMessage[]>(() => [
    {
      id: 'welcome',
      role: 'assistant',
      text: t('assistant.welcome', 'Привет! Я помогу найти идеальное место. Расскажите — для кого, какой повод, бюджет?'),
      timestamp: new Date(),
    },
  ]);
  const [chat, { isLoading }] = useAiChatMutation();
  const [surprise, { isLoading: isSurpriseLoading }] = useAiSurpriseMutation();

  const scrollRef = useRef<HTMLDivElement>(null);

  // Scroll to bottom logic: only if near bottom or it's user's message
  const scrollToBottom = (force = false) => {
    const el = scrollRef.current;
    if (!el) return;
    const threshold = 100;
    const isNearBottom = el.scrollHeight - el.scrollTop - el.clientHeight <= threshold;

    if (force || isNearBottom) {
      el.scrollTo({ top: el.scrollHeight, behavior: 'smooth' });
    }
  };

  useEffect(() => {
    scrollToBottom();
  }, [messages, isLoading]);

  const handleSend = async (text: string) => {
    // Add user message
    const userMsg: ChatMessage = {
      id: `user_${Date.now()}`,
      role: 'user',
      text,
      timestamp: new Date(),
    };
    setMessages((prev) => [...prev, userMsg]);

    const history = messages.map((m) => ({
      role: m.role,
      content: m.text,
    }));

    const geo = await new Promise<{ lat?: number; lng?: number }>((resolve) => {
      if (!navigator.geolocation) return resolve({});
      navigator.geolocation.getCurrentPosition(
        (pos) => resolve({ lat: pos.coords.latitude, lng: pos.coords.longitude }),
        () => resolve({}),
        { timeout: 2000 },
      );
    });

    try {
      const res = await chat({
        message: text,
        history,
        lat: geo.lat,
        lng: geo.lng,
        locale: localStorage.getItem('maza-locale') ?? 'ru',
      }).unwrap();

      setMessages((prev) => [
        ...prev,
        {
          id: `assistant_${Date.now()}`,
          role: 'assistant',
          text: res.reply,
          suggestions: res.venues,
          timestamp: new Date(),
        },
      ]);
    } catch {
      setMessages((prev) => [
        ...prev,
        {
          id: `error_${Date.now()}`,
          role: 'assistant',
          text: t('assistant.errorRetry', 'Не удалось получить ответ. Попробовать снова?'),
          timestamp: new Date(),
          isError: true,
        },
      ]);
    }
  };

  const handleSurprise = async () => {
    // Add dummy request bubble
    const userMsg: ChatMessage = {
      id: `user_surprise_${Date.now()}`,
      role: 'user',
      text: t('assistant.surprise', 'Удиви меня! 🎲'),
      timestamp: new Date(),
    };
    setMessages((prev) => [...prev, userMsg]);

    const geo = await new Promise<{ lat?: number; lng?: number }>((resolve) => {
      if (!navigator.geolocation) return resolve({});
      navigator.geolocation.getCurrentPosition(
        (pos) => resolve({ lat: pos.coords.latitude, lng: pos.coords.longitude }),
        () => resolve({}),
        { timeout: 2000 },
      );
    });

    try {
      const res = (await surprise({ lat: geo.lat, lng: geo.lng }).unwrap()) as VenueListItem | null;
      if (res) {
        setMessages((prev) => [
          ...prev,
          {
            id: `assistant_surprise_${Date.now()}`,
            role: 'assistant',
            text: t('assistant.surpriseReply', 'Вот случайное заведение для вас:'),
            suggestions: [res],
            timestamp: new Date(),
          },
        ]);
      } else {
        setMessages((prev) => [
          ...prev,
          {
            id: `assistant_surprise_empty_${Date.now()}`,
            role: 'assistant',
            text: t('assistant.noResults', 'Ничего не нашлось. Попробуйте изменить запрос.'),
            timestamp: new Date(),
          },
        ]);
      }
    } catch {
      setMessages((prev) => [
        ...prev,
        {
          id: `error_${Date.now()}`,
          role: 'assistant',
          text: t('assistant.errorRetry', 'Не удалось получить ответ. Попробовать снова?'),
          timestamp: new Date(),
          isError: true,
        },
      ]);
    }
  };

  const clearChat = () => {
    setMessages([
      {
        id: 'welcome',
        role: 'assistant',
        text: t('assistant.welcome', 'Привет! Я помогу найти идеальное место. Расскажите — для кого, какой повод, бюджет?'),
        timestamp: new Date(),
      },
    ]);
  };

  const currentQuickReplies = [
    t('assistant.quickReplies.pilaf'),
    t('assistant.quickReplies.romantic'),
    t('assistant.quickReplies.banquetLarge'),
    t('assistant.quickReplies.surprise'),
    t('assistant.quickReplies.date'),
    t('assistant.quickReplies.kids'),
    t('assistant.quickReplies.nearby'),
    t('assistant.quickReplies.openNow'),
  ];

  const surpriseLabel = t('assistant.quickReplies.surprise');

  const handleQuickReply = (chipText: string) => {
    if (chipText === surpriseLabel) {
      handleSurprise();
    } else {
      handleSend(chipText);
    }
  };

  const isBusy = isLoading || isSurpriseLoading;

  return (
    <div className="flex h-[calc(100vh-60px)] w-full flex-col bg-[var(--color-bg)]">
      <SurpriseRoulette active={isSurpriseLoading} />

      {/* Header */}
      <header className="flex h-14 items-center justify-between border-b border-lapis-100 bg-[var(--color-surface)] px-4 dark:border-lapis-900/50">
        <div className="flex items-center gap-2">
          <span className="text-xl">✨</span>
          <h1 className="font-display text-lg font-bold text-lapis-900 dark:text-cream-100">
            {t('assistant.title', 'Куда пойти?')}
          </h1>
        </div>
        <button
          onClick={clearChat}
          className="text-xs font-semibold text-lapis-500 hover:text-lapis-700 dark:text-saffron-300 dark:hover:text-saffron-500 cursor-pointer"
        >
          {t('assistant.clearChat', 'Очистить')}
        </button>
      </header>

      {/* Messages Thread */}
      <div
        ref={scrollRef}
        className="flex-1 overflow-y-auto px-4 py-4 space-y-4 scrollbar-thin scroll-smooth"
      >
        <AnimatePresence initial={false}>
          {messages.map((msg, idx) => (
            <MessageBubble key={msg.id} message={msg} streaming={idx === messages.length - 1 && msg.role === 'assistant'} />
          ))}
          {isBusy && (
            <motion.div
              key="loading-indicator"
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
            >
              <TypingIndicator />
            </motion.div>
          )}
        </AnimatePresence>
      </div>

      {/* Footer input area */}
      <div className="border-t border-lapis-100 bg-[var(--color-surface)] px-4 py-3 dark:border-lapis-900/50 space-y-2">
        <QuickReplyChips chips={currentQuickReplies} onSelect={handleQuickReply} />
        <AssistantInput onSend={handleSend} disabled={isBusy} />
      </div>
    </div>
  );
}

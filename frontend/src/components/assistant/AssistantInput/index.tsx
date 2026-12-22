import { useState, useRef, useEffect, type KeyboardEvent, type ChangeEvent } from 'react';
import { useTranslation } from 'react-i18next';
import { Button } from '../../../shared/ui/button';

export interface SpeechRecognitionResultEvent {
  results: { [index: number]: { [index: number]: { transcript: string } } };
}

interface SpeechRecognitionInstance {
  continuous: boolean;
  interimResults: boolean;
  lang: string;
  start: () => void;
  stop: () => void;
  onstart: (() => void) | null;
  onresult: ((event: SpeechRecognitionResultEvent) => void) | null;
  onerror: (() => void) | null;
  onend: (() => void) | null;
}

interface SpeechRecognitionConstructor {
  new (): SpeechRecognitionInstance;
}

declare global {
  interface Window {
    SpeechRecognition?: SpeechRecognitionConstructor;
    webkitSpeechRecognition?: SpeechRecognitionConstructor;
  }
}

interface AssistantInputProps {
  onSend: (text: string) => void;
  disabled?: boolean;
}

const SPEECH_LANG_BY_LOCALE: Record<string, string> = {
  ru: 'ru-RU',
  // Tajik isn't recognized by most browser speech engines yet; ru-RU is the closest usable fallback.
  tj: 'tg-TJ',
  en: 'en-US',
};

export default function AssistantInput({ onSend, disabled }: AssistantInputProps) {
  const { t, i18n } = useTranslation();
  const [value, setValue] = useState('');
  const [isRecording, setIsRecording] = useState(false);
  const textareaRef = useRef<HTMLTextAreaElement>(null);
  const recognitionRef = useRef<SpeechRecognitionInstance | null>(null);

  useEffect(() => {
    const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
    if (!SpeechRecognition) return;

    const rec = new SpeechRecognition();
    rec.continuous = false;
    rec.interimResults = false;
    rec.lang = SPEECH_LANG_BY_LOCALE[i18n.language] ?? 'ru-RU';
    rec.onstart = () => setIsRecording(true);
    rec.onresult = (event) => {
      const transcript = event.results[0][0].transcript;
      setValue(transcript);
      if (transcript.trim()) {
        onSend(transcript.trim());
        setValue('');
      }
    };
    rec.onerror = () => setIsRecording(false);
    rec.onend = () => setIsRecording(false);
    recognitionRef.current = rec;
  }, [onSend, i18n.language]);

  const adjustHeight = () => {
    const tx = textareaRef.current;
    if (tx) {
      tx.style.height = 'auto';
      tx.style.height = `${Math.min(tx.scrollHeight, 120)}px`;
    }
  };

  const handleTextChange = (e: ChangeEvent<HTMLTextAreaElement>) => {
    setValue(e.target.value);
    adjustHeight();
  };

  const submit = () => {
    const v = value.trim();
    if (!v || disabled) return;
    onSend(v);
    setValue('');
    if (textareaRef.current) {
      textareaRef.current.style.height = 'auto';
    }
  };

  const handleKeyDown = (e: KeyboardEvent<HTMLTextAreaElement>) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      submit();
    }
  };

  const toggleRecording = () => {
    if (!recognitionRef.current) {
      alert(t('assistant.speechNotSupported', 'Голосовой ввод не поддерживается вашим браузером.'));
      return;
    }
    if (isRecording) {
      recognitionRef.current.stop();
    } else {
      recognitionRef.current.start();
    }
  };

  return (
    <div className="flex items-end gap-2 bg-[var(--color-surface)] border border-lapis-100 dark:border-lapis-900/50 rounded-2xl p-2 shadow-warm-sm">
      <button
        type="button"
        onClick={toggleRecording}
        disabled={disabled}
        className={`relative flex h-10 w-10 flex-shrink-0 items-center justify-center rounded-xl text-lg transition-colors cursor-pointer ${
          isRecording
            ? 'bg-pomegranate-500 text-white animate-pulse'
            : 'bg-lapis-50 text-lapis-500 hover:bg-lapis-100 dark:bg-lapis-900/40 dark:text-cream-100 dark:hover:bg-lapis-900/80'
        }`}
        title={t('assistant.voiceInput', 'Голосовой ввод')}
      >
        {isRecording && (
          <span className="absolute inset-0 rounded-xl border-2 border-pomegranate-500 animate-ping opacity-75" />
        )}
        🎙️
      </button>

      <textarea
        ref={textareaRef}
        rows={1}
        value={value}
        onChange={handleTextChange}
        onKeyDown={handleKeyDown}
        placeholder={t('assistant.placeholder', 'Напишите запрос...')}
        disabled={disabled || isRecording}
        className="flex-1 max-h-[120px] min-h-[40px] resize-none border-0 bg-transparent py-2.5 px-3 text-sm focus:outline-none focus:ring-0 text-lapis-900 dark:text-cream-100"
      />

      <Button
        onClick={submit}
        disabled={disabled || !value.trim() || isRecording}
        className="h-10 px-4 bg-lapis-700 hover:bg-lapis-900 text-white dark:bg-lapis-500 dark:hover:bg-lapis-700 cursor-pointer"
      >
        {disabled ? (
          <span className="inline-block h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent" />
        ) : (
          t('assistant.send', 'Отправить')
        )}
      </Button>
    </div>
  );
}

import { useRef, useState } from 'react';
import { useTranslation } from 'react-i18next';
import { useDispatch, useSelector } from 'react-redux';
import type { RootState } from '../../../app/store';
import { filterChanged } from '../filtersSlice';

const RECENT_KEY = 'maza-recent-searches';
const MAX_RECENT = 5;

interface SpeechRecognitionLike extends EventTarget {
  lang: string;
  continuous: boolean;
  interimResults: boolean;
  start: () => void;
  stop: () => void;
  onresult: ((event: { results: { transcript: string }[][] } & SpeechRecognitionEventLike) => void) | null;
  onerror: (() => void) | null;
  onend: (() => void) | null;
}
interface SpeechRecognitionEventLike {
  results: ArrayLike<ArrayLike<{ transcript: string }>>;
}

function getSpeechRecognition(): (new () => SpeechRecognitionLike) | null {
  const w = window as unknown as {
    SpeechRecognition?: new () => SpeechRecognitionLike;
    webkitSpeechRecognition?: new () => SpeechRecognitionLike;
  };
  return w.SpeechRecognition ?? w.webkitSpeechRecognition ?? null;
}

function readRecent(): string[] {
  try {
    const raw = localStorage.getItem(RECENT_KEY);
    return raw ? (JSON.parse(raw) as string[]) : [];
  } catch {
    return [];
  }
}

function pushRecent(term: string) {
  if (!term.trim()) return;
  const next = [term, ...readRecent().filter((t) => t !== term)].slice(0, MAX_RECENT);
  localStorage.setItem(RECENT_KEY, JSON.stringify(next));
}

export default function SearchBar() {
  const { t, i18n } = useTranslation();
  const dispatch = useDispatch();
  const filters = useSelector((s: RootState) => s.filters);

  const [local, setLocal] = useState(filters.q);
  const [recording, setRecording] = useState(false);
  const [showSuggestions, setShowSuggestions] = useState(false);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const recognitionRef = useRef<SpeechRecognitionLike | null>(null);
  // Detected once on mount; useState's lazy initializer keeps it stable between renders
  // without reading a ref during render.
  const [SpeechRecognitionCtor] = useState(getSpeechRecognition);

  // Keep the input in sync when the query changes from outside (e.g. chips, URL), using
  // React's "adjust state while rendering" pattern instead of setState inside an effect.
  const [syncedQ, setSyncedQ] = useState(filters.q);
  if (filters.q !== syncedQ) {
    setSyncedQ(filters.q);
    setLocal(filters.q);
  }

  const commit = (value: string) => {
    dispatch(filterChanged({ q: value }));
    if (value.trim()) pushRecent(value.trim());
  };

  const handleChange = (value: string) => {
    setLocal(value);
    setShowSuggestions(true);
    if (debounceRef.current) clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => commit(value), 300);
  };

  const handleClear = () => {
    setLocal('');
    commit('');
  };

  const handleVoice = () => {
    if (!SpeechRecognitionCtor) return;
    if (recording) {
      recognitionRef.current?.stop();
      return;
    }
    const recognition = new SpeechRecognitionCtor();
    recognition.lang = i18n.language === 'tj' ? 'tg-TJ' : i18n.language === 'en' ? 'en-US' : 'ru-RU';
    recognition.continuous = false;
    recognition.interimResults = false;
    recognition.onresult = (event) => {
      const transcript = event.results[0]?.[0]?.transcript;
      if (transcript) {
        setLocal(transcript);
        commit(transcript);
      }
    };
    recognition.onerror = () => setRecording(false);
    recognition.onend = () => setRecording(false);
    recognitionRef.current = recognition;
    recognition.start();
    setRecording(true);
  };

  const recent = readRecent().filter((r) => r !== local);

  return (
    <div className="relative">
      <div className="flex items-center gap-2 rounded-pill border border-[var(--color-border)] bg-[var(--color-surface)] px-4 py-2.5 transition-colors focus-within:border-lapis-700">
        <span aria-hidden="true" className="text-[var(--color-text-muted)]">🔍</span>
        <input
          value={local}
          onChange={(e) => handleChange(e.target.value)}
          onFocus={() => setShowSuggestions(true)}
          onBlur={() => setTimeout(() => setShowSuggestions(false), 150)}
          placeholder={t('search.searchPlaceholder')}
          className="flex-1 bg-transparent text-sm outline-none placeholder:text-[var(--color-text-muted)]"
        />
        {local && (
          <button type="button" onClick={handleClear} aria-label={t('search.reset')} className="text-[var(--color-text-muted)]">
            ✕
          </button>
        )}
        {SpeechRecognitionCtor && (
          <button
            type="button"
            onClick={handleVoice}
            aria-label={t('search.voiceSearch')}
            className={`relative flex h-7 w-7 flex-shrink-0 items-center justify-center rounded-full ${
              recording ? 'bg-pomegranate-500 text-cream-50' : 'text-[var(--color-text-muted)]'
            }`}
          >
            {recording && <span className="absolute inset-0 animate-ping rounded-full bg-pomegranate-500/60" />}
            <span className="relative">🎤</span>
          </button>
        )}
      </div>

      {showSuggestions && recent.length > 0 && (
        <div className="absolute inset-x-0 top-full z-20 mt-1.5 rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] p-1.5 shadow-warm-md">
          <p className="px-2.5 py-1 text-xs font-medium text-[var(--color-text-muted)]">{t('search.recentSearches')}</p>
          {recent.map((term) => (
            <button
              key={term}
              type="button"
              onMouseDown={() => {
                setLocal(term);
                commit(term);
                setShowSuggestions(false);
              }}
              className="block w-full rounded-card px-2.5 py-2 text-left text-sm hover:bg-[var(--color-border)]/40"
            >
              🕐 {term}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}

import { useMemo, useState, useRef, forwardRef, useImperativeHandle } from 'react';
import { useTranslation } from 'react-i18next';
import { useParams, Link } from 'react-router-dom';
import { motion, useMotionValue, useTransform, animate, type PanInfo } from 'framer-motion';
import { useCastVoteMutation, useGetVotingResultQuery, type VotingCandidateResult } from '../features/voting/votingApi';
import { Button } from '../shared/ui/button';

const SWIPE_THRESHOLD = 120;

const CATEGORY_ICONS: Record<string, string> = {
  restaurant: '🍽',
  teahouse: '🫖',
  banquet_hall: '🎊',
  recreation: '🌳',
  cafe: '☕',
  fastfood: '🥙',
};

export interface SwipeCardHandle {
  /** Flies the card off-screen in the given direction, then resolves once the animation settles. */
  flyOff: (dir: 1 | -1) => Promise<void>;
}

const SwipeCard = forwardRef<SwipeCardHandle, {
  candidate: VotingCandidateResult;
  onVote: (vote: boolean) => void;
  isTop: boolean;
  stackIndex: number;
}>(function SwipeCard({ candidate, onVote, isTop, stackIndex }, ref) {
  const { t } = useTranslation();
  const x = useMotionValue(0);
  const rotate = useTransform(x, [-200, 200], [-18, 18]);
  const likeOpacity = useTransform(x, [20, 120], [0, 1]);
  const nopeOpacity = useTransform(x, [-120, -20], [1, 0]);
  const priceLabel = candidate.priceLevel ? '$'.repeat(candidate.priceLevel) : '';

  useImperativeHandle(ref, () => ({
    flyOff: (dir) =>
      new Promise((resolve) => {
        animate(x, dir * 600, { duration: 0.3, ease: 'easeIn', onComplete: () => resolve() });
      }),
  }));

  const handleDragEnd = (_: unknown, info: PanInfo) => {
    if (info.offset.x > SWIPE_THRESHOLD) onVote(true);
    else if (info.offset.x < -SWIPE_THRESHOLD) onVote(false);
  };

  return (
    <motion.div
      style={{ x, rotate, zIndex: isTop ? 10 : 10 - stackIndex }}
      drag={isTop ? 'x' : false}
      dragConstraints={{ left: 0, right: 0 }}
      dragElastic={0.7}
      onDragEnd={handleDragEnd}
      initial={{ scale: 0.94, y: stackIndex * 8, opacity: 0 }}
      animate={{ scale: 1 - stackIndex * 0.03, y: stackIndex * 8, opacity: 1 }}
      transition={{ type: 'spring', damping: 22, stiffness: 240 }}
      className="absolute inset-0 flex flex-col overflow-hidden rounded-3xl border border-lapis-100 bg-[var(--color-surface)] shadow-warm-lg dark:border-lapis-900/50"
    >
      <div className="relative flex h-2/3 items-center justify-center overflow-hidden bg-gradient-to-br from-lapis-100 to-saffron-100 text-6xl dark:from-lapis-900/40 dark:to-saffron-500/10">
        {candidate.coverUrl ? (
          <img src={candidate.coverUrl} alt={candidate.venueName} className="h-full w-full object-cover" draggable={false} />
        ) : (
          <span>{CATEGORY_ICONS[candidate.categoryCode ?? ''] ?? '🍽️'}</span>
        )}
        {candidate.isHalal && (
          <span className="absolute left-3 top-3 rounded-full bg-green-50/95 px-2 py-0.5 text-xs font-bold text-green-700 shadow-warm-sm dark:bg-green-950/80 dark:text-green-400">
            🅗 {t('search.halal')}
          </span>
        )}
      </div>
      <div className="flex-1 p-4">
        <h3 className="font-display text-xl font-bold text-lapis-900 dark:text-cream-100">{candidate.venueName}</h3>
        <div className="mt-1 flex items-center gap-2 text-sm text-[var(--color-text-muted)]">
          <span className="font-semibold text-saffron-500">⭐ {candidate.ratingOverall.toFixed(1)}</span>
          {priceLabel && <span>• {priceLabel}</span>}
        </div>
        <div className="mt-2 flex gap-3 text-sm text-[var(--color-text-muted)]">
          <span>👍 {candidate.votesFor}</span>
          <span>👎 {candidate.votesAgainst}</span>
        </div>
      </div>

      {isTop && (
        <>
          <motion.div
            style={{ opacity: likeOpacity }}
            className="absolute right-5 top-5 rotate-[-12deg] rounded-lg border-4 border-halal px-3 py-1 text-xl font-black text-halal"
          >
            {t('voting.voteFor')}
          </motion.div>
          <motion.div
            style={{ opacity: nopeOpacity }}
            className="absolute left-5 top-5 rotate-[12deg] rounded-lg border-4 border-pomegranate-500 px-3 py-1 text-xl font-black text-pomegranate-500"
          >
            {t('voting.voteAgainst')}
          </motion.div>
        </>
      )}
    </motion.div>
  );
});

function ShareLinkButton({ code }: { code: string }) {
  const { t } = useTranslation();
  const [copied, setCopied] = useState(false);

  const handleCopy = async () => {
    const url = `${window.location.origin}/voting/${code}`;
    try {
      await navigator.clipboard.writeText(url);
    } catch {
      // Clipboard API unavailable (older browsers/insecure context) — the code is still visible to copy manually.
    }
    setCopied(true);
    setTimeout(() => setCopied(false), 1800);
  };

  return (
    <button
      onClick={handleCopy}
      className="flex items-center gap-1.5 rounded-full border border-lapis-100 bg-[var(--color-surface)] px-3 py-1.5 text-xs font-semibold text-lapis-700 shadow-warm-sm transition-colors hover:bg-lapis-50 dark:border-lapis-900/50 dark:text-saffron-300 dark:hover:bg-lapis-900/60 cursor-pointer"
    >
      {copied ? `✓ ${t('voting.linkCopied')}` : `🔗 ${t('voting.shareLink')}`}
    </button>
  );
}

const CONFETTI = ['🎉', '🎊', '✨', '🥳', '🍽️', '⭐'];

// Deterministic (non-random) spread so the burst stays a pure render — varied enough to look organic.
const CONFETTI_PIECES = Array.from({ length: 18 }, (_, i) => ({
  id: i,
  emoji: CONFETTI[i % CONFETTI.length],
  left: (i * 53 + 7) % 100,
  delay: (i % 6) * 0.07,
  duration: 1.6 + (i % 4) * 0.2,
}));

function Confetti() {
  const pieces = CONFETTI_PIECES;

  return (
    <div className="pointer-events-none absolute inset-0 overflow-hidden">
      {pieces.map((p) => (
        <motion.span
          key={p.id}
          className="absolute top-0 text-2xl"
          style={{ left: `${p.left}%` }}
          initial={{ y: -40, opacity: 0, rotate: 0 }}
          animate={{ y: 480, opacity: [0, 1, 1, 0], rotate: 360 }}
          transition={{ duration: p.duration, delay: p.delay, ease: 'easeIn' }}
        >
          {p.emoji}
        </motion.span>
      ))}
    </div>
  );
}

export default function VotingRoomPage() {
  const { code = '' } = useParams<{ code: string }>();
  const { t } = useTranslation();
  const { data: result, isLoading } = useGetVotingResultQuery(code, { pollingInterval: 4000 });
  const [castVote] = useCastVoteMutation();
  const [deckIndex, setDeckIndex] = useState(0);
  const [isAnimatingOut, setIsAnimatingOut] = useState(false);
  const [showTally, setShowTally] = useState(false);
  const topCardRef = useRef<SwipeCardHandle>(null);

  const remaining = useMemo(() => result?.candidates.slice(deckIndex) ?? [], [result, deckIndex]);
  const finished = !!result && deckIndex >= result.candidates.length;

  const handleVote = async (venueId: string, vote: boolean) => {
    if (isAnimatingOut) return;
    setIsAnimatingOut(true);
    castVote({ code, venueId, vote });
    await topCardRef.current?.flyOff(vote ? 1 : -1);
    setDeckIndex((i) => i + 1);
    setIsAnimatingOut(false);
  };

  if (isLoading || !result) {
    return <div className="p-6">{t('common.loading')}</div>;
  }

  const ranked = [...result.candidates].sort(
    (a, b) => b.votesFor - b.votesAgainst - (a.votesFor - a.votesAgainst),
  );
  const winner = ranked[0];

  return (
    <div className="relative mx-auto flex min-h-screen max-w-md flex-col bg-[var(--color-bg)] p-6 text-[var(--color-text)]">
      <div className="mb-4 flex items-center justify-between gap-2">
        <div>
          <h1 className="text-xl font-semibold">{t('voting.roomTitle')}</h1>
          <p className="text-sm text-[var(--color-text-muted)]">
            {t('voting.shareHint')}: <span className="font-mono font-bold">{result.shareCode}</span>
          </p>
        </div>
        <ShareLinkButton code={result.shareCode} />
      </div>

      {!finished ? (
        <>
          <button
            onClick={() => setShowTally((v) => !v)}
            className="mb-2 self-center text-xs font-semibold text-lapis-500 hover:text-lapis-700 dark:text-saffron-300 cursor-pointer"
          >
            {showTally ? `▲ ${t('voting.hideTally')}` : `▼ ${t('voting.liveTally')}`}
          </button>

          {showTally && (
            <motion.div
              initial={{ opacity: 0, height: 0 }}
              animate={{ opacity: 1, height: 'auto' }}
              exit={{ opacity: 0, height: 0 }}
              className="mb-3 space-y-1.5 overflow-hidden rounded-xl border border-lapis-100 bg-[var(--color-surface)] p-2 text-xs dark:border-lapis-900/50"
            >
              {result.candidates.map((c) => (
                <div key={c.venueId} className="flex items-center justify-between px-1">
                  <span className="truncate font-medium">{c.venueName}</span>
                  <span className="text-[var(--color-text-muted)]">👍{c.votesFor} 👎{c.votesAgainst}</span>
                </div>
              ))}
            </motion.div>
          )}

          <div className="relative mx-auto h-[420px] w-full max-w-xs flex-1">
            {remaining.slice(0, 3).reverse().map((c, revIdx) => {
              const stackIndex = Math.min(remaining.length, 3) - 1 - revIdx;
              const isTop = stackIndex === 0;
              return (
                <SwipeCard
                  key={c.venueId}
                  ref={isTop ? topCardRef : undefined}
                  candidate={c}
                  isTop={isTop}
                  stackIndex={stackIndex}
                  onVote={(vote) => handleVote(c.venueId, vote)}
                />
              );
            })}
          </div>

          <div className="mt-6 flex items-center justify-center gap-6">
            <button
              onClick={() => remaining[0] && handleVote(remaining[0].venueId, false)}
              className="flex h-14 w-14 items-center justify-center rounded-full border-2 border-pomegranate-500 bg-[var(--color-surface)] text-2xl text-pomegranate-500 shadow-warm-md cursor-pointer hover:scale-105 transition-transform"
            >
              ✕
            </button>
            <button
              onClick={() => remaining[0] && handleVote(remaining[0].venueId, true)}
              className="flex h-14 w-14 items-center justify-center rounded-full border-2 border-halal bg-[var(--color-surface)] text-2xl text-halal shadow-warm-md cursor-pointer hover:scale-105 transition-transform"
            >
              ♥
            </button>
          </div>
          <p className="mt-3 text-center text-xs text-[var(--color-text-muted)]">
            {deckIndex + 1} / {result.candidates.length}
          </p>
        </>
      ) : (
        <motion.div
          initial={{ opacity: 0, scale: 0.9 }}
          animate={{ opacity: 1, scale: 1 }}
          transition={{ type: 'spring', damping: 18 }}
          className="relative flex flex-1 flex-col items-center justify-center gap-4 text-center"
        >
          <Confetti />
          <span className="text-5xl">🏆</span>
          <h2 className="font-display text-2xl font-bold">{winner?.venueName}</h2>
          <p className="text-sm text-[var(--color-text-muted)]">{t('voting.winnerSubtitle')}</p>

          <div className="mt-4 w-full space-y-2">
            {ranked.map((c, idx) => (
              <div
                key={c.venueId}
                className={`flex items-center justify-between rounded-xl border p-3 text-sm ${
                  idx === 0
                    ? 'border-saffron-500 bg-saffron-100/60 dark:bg-saffron-500/10'
                    : 'border-[var(--color-border)] bg-[var(--color-surface)]'
                }`}
              >
                <span className="font-medium">{idx === 0 ? '🥇' : idx === 1 ? '🥈' : idx === 2 ? '🥉' : `${idx + 1}.`} {c.venueName}</span>
                <span className="text-[var(--color-text-muted)]">👍{c.votesFor} 👎{c.votesAgainst}</span>
              </div>
            ))}
          </div>

          {winner && (
            <Link
              to={`/venue/${winner.venueId}`}
              className="mt-2 flex w-full items-center justify-center rounded-full bg-lapis-700 px-4 py-2.5 text-sm font-semibold text-white shadow-warm-sm transition-colors hover:bg-lapis-900 dark:bg-saffron-500 dark:text-lapis-900 dark:hover:bg-saffron-700 cursor-pointer"
            >
              {t('voting.openWinner')} →
            </Link>
          )}

          <Button variant="secondary" className="w-full" onClick={() => setDeckIndex(0)}>
            {t('voting.replay')}
          </Button>
        </motion.div>
      )}
    </div>
  );
}

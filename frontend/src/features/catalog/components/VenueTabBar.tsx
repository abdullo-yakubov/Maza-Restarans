import { useEffect, useRef, useState } from 'react';

export interface VenueTab {
  id: string;
  label: string;
}

export default function VenueTabBar({ tabs }: { tabs: VenueTab[] }) {
  const [active, setActive] = useState(tabs[0]?.id);
  const barRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    const sections = tabs
      .map((tab) => document.getElementById(tab.id))
      .filter((el): el is HTMLElement => el != null);
    if (sections.length === 0) return;

    const observer = new IntersectionObserver(
      (entries) => {
        const visible = entries.filter((e) => e.isIntersecting);
        if (visible.length === 0) return;
        const top = visible.reduce((a, b) => (a.boundingClientRect.top < b.boundingClientRect.top ? a : b));
        setActive(top.target.id);
      },
      { rootMargin: '-45% 0px -45% 0px', threshold: 0 },
    );
    sections.forEach((el) => observer.observe(el));
    return () => observer.disconnect();
  }, [tabs]);

  const handleClick = (id: string) => {
    const el = document.getElementById(id);
    if (!el) return;
    const offset = (barRef.current?.offsetHeight ?? 0) + 8;
    const top = el.getBoundingClientRect().top + window.scrollY - offset;
    window.scrollTo({ top, behavior: 'smooth' });
    setActive(id);
  };

  return (
    <div
      ref={barRef}
      className="sticky top-0 z-30 flex border-b border-[var(--color-border)] bg-[var(--color-surface)]/95 backdrop-blur-sm"
    >
      {tabs.map((tab) => (
        <button
          key={tab.id}
          type="button"
          onClick={() => handleClick(tab.id)}
          className={`flex-1 px-3 py-3 text-sm font-semibold transition-colors ${
            active === tab.id ? 'text-saffron-700 dark:text-saffron-300' : 'text-[var(--color-text-muted)]'
          }`}
        >
          {tab.label}
          <span
            className={`mx-auto mt-1.5 block h-0.5 w-8 rounded-full transition-colors ${
              active === tab.id ? 'bg-saffron-500' : 'bg-transparent'
            }`}
          />
        </button>
      ))}
    </div>
  );
}

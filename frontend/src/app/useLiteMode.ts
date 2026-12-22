import { useEffect, useState } from 'react';

interface NetworkInformation extends EventTarget {
  saveData?: boolean;
  effectiveType?: '2g' | '3g' | '4g' | 'slow-2g';
}

function readLiteMode(): boolean {
  const connection = (navigator as Navigator & { connection?: NetworkInformation }).connection;
  if (!connection) return false;
  return Boolean(connection.saveData) || connection.effectiveType === '2g' || connection.effectiveType === 'slow-2g';
}

// navigator.connection is unsupported in Safari/Firefox — those browsers just never enter lite mode.
export function useLiteMode(): boolean {
  const [lite, setLite] = useState(readLiteMode);

  useEffect(() => {
    const connection = (navigator as Navigator & { connection?: NetworkInformation }).connection;
    if (!connection) return;
    const update = () => setLite(readLiteMode());
    connection.addEventListener('change', update);
    return () => connection.removeEventListener('change', update);
  }, []);

  return lite;
}

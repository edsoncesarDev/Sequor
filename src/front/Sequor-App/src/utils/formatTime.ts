export function formatSeconds(totalSeconds: number): string {
  const secs = Math.max(0, Math.floor(totalSeconds));
  const mins = Math.floor(secs / 60).toString().padStart(2, '0');
  const remainder = (secs % 60).toString().padStart(2, '0');
  return `${mins}:${remainder}`;
}

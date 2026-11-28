export function tripDuration(
  startDate?: string | null,
  endDate?: string | null
): number {
  if (!startDate || !endDate) {
    return 0;
  }

  const start = Date.parse(startDate.slice(0, 10));
  const end = Date.parse(endDate.slice(0, 10));

  return Math.floor((end - start) / 86400000) + 1;
}
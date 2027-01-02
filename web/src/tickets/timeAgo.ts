export function timeAgo(date: string): string {
  const minutes = Math.floor((Date.now() - new Date(date).getTime()) / 60_000);
  if (minutes < 1) return "now";
  if (minutes < 60) return `${minutes}m`;
  if (minutes < 24 * 60) return `${Math.floor(minutes / 60)}h`;
  return `${Math.floor(minutes / (24 * 60))}d`;
}

const words = new Intl.RelativeTimeFormat("en-US", { numeric: "auto" });

export function timeAgoInWords(date: string): string {
  const minutes = Math.floor((Date.now() - new Date(date).getTime()) / 60_000);

  if (minutes < 1) return "just now";
  if (minutes < 60) return words.format(-minutes, "minute");
  if (minutes < 60 * 24) return words.format(-Math.floor(minutes / 60), "hour");
  return words.format(-Math.floor(minutes / (60 * 24)), "day");
}

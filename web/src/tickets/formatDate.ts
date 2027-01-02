const format = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeStyle: "short",
});

export function formatDate(date: string): string {
  return format.format(new Date(date));
}

const timeFormat = new Intl.DateTimeFormat("en-US", { timeStyle: "short" });

export function formatTime(date: string): string {
  return timeFormat.format(new Date(date)); // for example "6:47 PM"
}

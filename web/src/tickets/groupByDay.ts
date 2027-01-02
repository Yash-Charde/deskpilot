import type { TicketEvent } from "./types";

const dateFormat = new Intl.DateTimeFormat("en-US", { dateStyle: "medium" });

export function dayHeading(date: Date, today: Date): string {
  const yesterday = new Date(today);
  yesterday.setDate(today.getDate() - 1);

  if (date.toDateString() === today.toDateString()) return "Today";
  if (date.toDateString() === yesterday.toDateString()) return "Yesterday";
  return dateFormat.format(date);
}

export interface DayGroup {
  heading: string;
  events: TicketEvent[];
}

export function groupByDay(events: TicketEvent[], today: Date): DayGroup[] {
  const groups: DayGroup[] = [];

  for (const event of events.toReversed()) {
    const heading = dayHeading(new Date(event.createdAt), today);
    const last = groups.at(-1);

    if (last?.heading === heading) last.events.push(event);
    else groups.push({ heading, events: [event] });
  }

  return groups;
}

import { EventIcon } from "./EventIcon";
import { formatTime } from "./formatDate";
import { groupByDay } from "./groupByDay";
import { eventLabels, type TicketEvent } from "./types";
import { useNow } from "./useNow";

export function TicketHistory({ events }: { events: TicketEvent[] }) {
  const now = useNow();

  return (
    <section className="rounded-xl border border-line bg-surface p-5">
      <h2 className="text-lg font-semibold">History</h2>

      {groupByDay(events, new Date(now)).map((group) => (
        <div key={group.heading} className="mt-5">
          <h3 className="text-sm font-semibold">{group.heading}</h3>
          <ul className="mt-3 space-y-4">
            {group.events.map((event) => (
              <HistoryItem key={event.id} event={event} />
            ))}
          </ul>
        </div>
      ))}
    </section>
  );
}

function HistoryItem({ event }: { event: TicketEvent }) {
  return (
    <li className="flex gap-3">
      <EventIcon type={event.type} />
      <div className="min-w-0 flex-1">
        <div className="flex justify-between gap-3">
          <p className="font-medium">
            {eventLabels[event.type]}
            {event.assignedToName && ` to ${event.assignedToName}`}
          </p>
          <time
            dateTime={event.createdAt}
            className="shrink-0 pt-0.5 text-sm text-muted"
          >
            {formatTime(event.createdAt)}
          </time>
        </div>
        <p className="text-sm text-muted">by {event.userName}</p>
        {event.comment && (
          <p className="mt-2 rounded-lg bg-subtle px-3 py-2 text-sm break-words">
            {event.comment}
          </p>
        )}
      </div>
    </li>
  );
}

import { formatDate } from "./formatDate";
import { eventLabels, type TicketEvent } from "./types";

export function TicketHistory({ events }: { events: TicketEvent[] }) {
  return (
    <section className="rounded-xl border border-line bg-surface p-5">
      <h2 className="font-medium">History</h2>

      <ol className="mt-3 space-y-4">
        {events.map((event) => (
          <li key={event.id} className="text-sm">
            <p>
              <span className="font-medium">{event.userName}</span>{" "}
              {eventLabels[event.type]}
              {event.assignedToName && ` to ${event.assignedToName}`}
            </p>

            {event.comment && (
              <p className="mt-1 break-words text-muted">{event.comment}</p>
            )}

            <p className="mt-1 text-xs text-muted">
              {formatDate(event.createdAt)}
            </p>
          </li>
        ))}
      </ol>
    </section>
  );
}

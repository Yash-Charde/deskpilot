import { ReopenBadge } from "./StatusBadge";
import { TicketLink } from "./TicketLink";
import { timeAgo } from "./timeAgo";
import { categoryLabels, type Ticket } from "./types";

export function TicketCard({ ticket }: { ticket: Ticket }) {
  return (
    <li className="rounded-lg border border-line bg-surface p-3">
      <div className="flex justify-between text-xs text-muted">
        <span>DP-{ticket.number}</span>
        <span>{timeAgo(ticket.createdAt)}</span>
      </div>
      <p className="mt-1 break-words">
        <TicketLink ticket={ticket} />
      </p>
      <p className="text-sm text-muted">{categoryLabels[ticket.category]}</p>
      <p className="mt-2 text-sm">{ticket.customerName}</p>
      <p className="mb-2 text-sm text-muted">
        {ticket.claimedByName ?? "Unassigned"}
      </p>
      <ReopenBadge ticket={ticket} />
    </li>
  );
}

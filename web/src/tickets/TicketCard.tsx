import { ReopenBadge } from "./StatusBadge";
import { timeAgo } from "./timeAgo";
import { categoryLabels, type Ticket } from "./types";

export function TicketCard({ ticket }: { ticket: Ticket }) {
  return (
    <li className="rounded-lg border border-slate-200 bg-white p-3">
      <div className="flex justify-between text-xs text-slate-600">
        <span>DP-{ticket.number}</span>
        <span>{timeAgo(ticket.createdAt)}</span>
      </div>
      <p className="mt-1 font-medium break-words">{ticket.title}</p>
      <p className="text-sm text-slate-600">
        {categoryLabels[ticket.category]}
      </p>
      <p className="mt-2 text-sm">{ticket.customerName}</p>
      <p className="mb-2 text-sm text-slate-600">
        {ticket.claimedByName ?? "Unassigned"}
      </p>
      <ReopenBadge ticket={ticket} />
    </li>
  );
}

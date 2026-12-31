import { statusLabels, type Ticket, type TicketStatus } from "./types";

const statusColors: Record<TicketStatus, string> = {
  Open: "bg-amber-soft text-amber-ink",
  InProgress: "bg-accent-soft text-accent-ink",
  Resolved: "bg-green-soft text-green-ink",
  Closed: "bg-strong text-muted",
};

const base = "rounded-full px-2.5 py-1 text-xs font-medium whitespace-nowrap";

export function StatusBadge({ ticket }: { ticket: Ticket }) {
  return (
    <div className="flex flex-wrap gap-1">
      <span className={`${base} ${statusColors[ticket.status]}`}>
        {statusLabels[ticket.status]}
      </span>
      <ReopenBadge ticket={ticket} />
    </div>
  );
}

export function ReopenBadge({ ticket }: { ticket: Ticket }) {
  if (ticket.reopen === "Approved" && ticket.status === "InProgress")
    return (
      <span className={`${base} bg-red-soft text-red-ink`}>Sent Back</span>
    );

  if (ticket.reopen === "Requested")
    return (
      <span className={`${base} bg-orange-soft text-orange-ink`}>
        Reopen Requested
      </span>
    );

  return null;
}

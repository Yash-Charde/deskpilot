import { statusLabels, type Ticket, type TicketStatus } from "./types";

const statusColors: Record<TicketStatus, string> = {
  Open: "bg-amber-100 text-amber-900",
  InProgress: "bg-brand-50 text-brand-900",
  Resolved: "bg-green-100 text-green-900",
  Closed: "bg-slate-200 text-slate-700",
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
    return <span className={`${base} bg-red-100 text-red-900`}>Sent Back</span>;

  if (ticket.reopen === "Requested")
    return (
      <span className={`${base} bg-orange-100 text-orange-900`}>
        Reopen Requested
      </span>
    );

  return null;
}

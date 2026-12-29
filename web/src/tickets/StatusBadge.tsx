import { statusLabels, type Ticket, type TicketStatus } from "./types";

const statusColors: Record<TicketStatus, string> = {
  Open: "bg-amber-100 text-amber-900",
  InProgress: "bg-brand-50 text-brand-900",
  Resolved: "bg-green-100 text-green-900",
  Closed: "bg-slate-200 text-slate-700",
};

export function StatusBadge({ ticket }: { ticket: Ticket }) {
  const base = "rounded-full px-2.5 py-1 text-xs font-medium whitespace-nowrap";

  return (
    <div className="flex flex-wrap gap-1">
      <span className={`${base} ${statusColors[ticket.status]}`}>
        {statusLabels[ticket.status]}
      </span>
      {ticket.reopen === "Approved" && ticket.status === "InProgress" && (
        <span className={`${base} bg-red-100 text-red-900`}>Sent Back</span>
      )}
      {ticket.reopen === "Requested" && (
        <span className={`${base} bg-orange-100 text-orange-900`}>
          Reopen Requested
        </span>
      )}
    </div>
  );
}

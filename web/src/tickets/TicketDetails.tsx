import type { ReactNode } from "react";
import { Link } from "react-router";
import { formatDate } from "./formatDate";
import { categoryLabels, reasonLabels, type Ticket } from "./types";

function Detail({ label, children }: { label: string; children: ReactNode }) {
  return (
    <div>
      <dt className="text-sm text-muted">{label}</dt>
      <dd className="break-words">{children}</dd>
    </div>
  );
}

export function TicketDetails({ ticket }: { ticket: Ticket }) {
  return (
    <section className="space-y-5 rounded-xl border border-line bg-surface p-5">
      <p className="break-words whitespace-pre-wrap">{ticket.description}</p>

      <dl className="grid gap-4 border-t border-line pt-5 sm:grid-cols-2">
        <Detail label="Category">{categoryLabels[ticket.category]}</Detail>
        <Detail label="Created">{formatDate(ticket.createdAt)}</Detail>
        <Detail label="Customer">{ticket.customerName}</Detail>
        <Detail label="Agent">{ticket.claimedByName ?? "Unassigned"}</Detail>

        {ticket.resolvedAt && ticket.resolutionReason && (
          <>
            <Detail label="Resolved">{formatDate(ticket.resolvedAt)}</Detail>
            <Detail label="Resolution">
              {reasonLabels[ticket.resolutionReason]}
              {ticket.resolutionNote && `: ${ticket.resolutionNote}`}
            </Detail>
          </>
        )}
        {ticket.reopenReason && (
          <Detail label="Reason for the reopen request">
            {ticket.reopenReason}
          </Detail>
        )}
        {ticket.reopenAnswer && (
          <Detail label="Why the request was rejected">
            {ticket.reopenAnswer}
          </Detail>
        )}
        {ticket.referenceToId && (
          <Detail label="Refers to">
            <Link
              to={`/tickets/${ticket.referenceToId}`}
              className="text-link hover:underline"
            >
              Earlier ticket
            </Link>
          </Detail>
        )}
      </dl>
    </section>
  );
}

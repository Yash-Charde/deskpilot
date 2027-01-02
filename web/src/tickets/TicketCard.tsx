import { useAuth } from "../auth/authContext";
import { ReopenBadge } from "./StatusBadge";
import { TicketLink } from "./TicketLink";
import { timeAgoInWords } from "./timeAgo";
import { categoryLabels, type Ticket } from "./types";

export function TicketCard({ ticket }: { ticket: Ticket }) {
  const { session } = useAuth();
  const isStaff = session?.user.role !== "Customer";

  return (
    <li className="relative rounded-lg border border-line bg-surface p-4 hover:border-brand-600">
      <div className="flex justify-between text-sm text-muted">
        <span>DP-{ticket.number}</span>
        <span>{timeAgoInWords(ticket.createdAt)}</span>
      </div>

      <p className="mt-1 break-words">
        <TicketLink ticket={ticket} wholeCard />
      </p>

      <div className="mt-2 flex flex-wrap gap-1">
        <span className="rounded-full bg-accent-soft px-2.5 py-1 text-xs font-medium text-accent-ink">
          {categoryLabels[ticket.category]}
        </span>
        <ReopenBadge ticket={ticket} />
      </div>

      {(isStaff || ticket.claimedByName) && (
        <dl className="mt-3 grid grid-cols-[auto_1fr] gap-x-3 gap-y-1 text-sm">
          {isStaff && (
            <>
              <dt className="text-muted">Customer:</dt>
              <dd className="break-words">{ticket.customerName}</dd>
            </>
          )}
          {ticket.claimedByName && (
            <>
              <dt className="text-muted">Agent:</dt>
              <dd className="break-words">{ticket.claimedByName}</dd>
            </>
          )}
        </dl>
      )}
    </li>
  );
}

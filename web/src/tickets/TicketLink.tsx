import { Link, useLocation } from "react-router";
import type { Ticket } from "./types";

interface TicketLinkProps {
  ticket: Ticket;
  wholeCard?: boolean;
}

export function TicketLink({ ticket, wholeCard }: TicketLinkProps) {
  const { search } = useLocation();

  return (
    <Link
      to={`/tickets/${ticket.id}`}
      state={{ search }}
      className={`font-medium hover:text-link hover:underline ${wholeCard ? "after:absolute after:inset-0 after:rounded-lg" : ""}`}
    >
      {ticket.title}
    </Link>
  );
}

import { Link, useLocation } from "react-router";
import type { Ticket } from "./types";

export function TicketLink({ ticket }: { ticket: Ticket }) {
  const { search } = useLocation();

  return (
    <Link
      to={`/tickets/${ticket.id}`}
      state={{ search }}
      className="font-medium hover:text-link hover:underline"
    >
      {ticket.title}
    </Link>
  );
}

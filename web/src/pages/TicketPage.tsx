import { Link, useLocation, useParams } from "react-router";
import { useApi } from "../api/useApi";
import { useAuth } from "../auth/authContext";
import { LoadError } from "../components/LoadError";
import { StatusBadge } from "../tickets/StatusBadge";
import { TicketDetails } from "../tickets/TicketDetails";
import type { Ticket, TicketEvent } from "../tickets/types";
import { TicketHistory } from "../tickets/TicketHistory";
import { TicketActions } from "../tickets/TicketActions";
import { BackIcon } from "../components/icons";

export function TicketPage() {
  const { id } = useParams();
  const { state } = useLocation();

  return (
    <div className="max-w-5xl">
      <Link
        to={`/tickets${state?.search ?? ""}`}
        className="inline-flex items-center gap-2 text-sm text-link hover:underline"
      >
        <BackIcon />
        Back to tickets
      </Link>
      <TicketView key={id} id={id!} />
    </div>
  );
}

function TicketView({ id }: { id: string }) {
  const { session } = useAuth();
  const isStaff = session?.user.role !== "Customer";

  const ticket = useApi<Ticket>(`tickets/${id}`);
  const history = useApi<TicketEvent[]>(
    isStaff ? `tickets/${id}/history` : null,
  );

  if (ticket.error?.status === 404)
    return <p className="mt-6 text-muted">This ticket doesn't exist.</p>;

  const failed = [ticket, history].filter((request) => request.error);
  if (failed.length > 0)
    return (
      <LoadError
        message={failed[0].error!.message}
        retrying={failed.some((request) => request.loading)}
        onRetry={() => failed.forEach((request) => request.reload())}
      />
    );

  if (!ticket.data) return <p className="mt-6 text-muted">Loading ticket...</p>;

  function reloadAll() {
    ticket.reload();
    history.reload();
  }

  return (
    <>
      <header className="mt-3 mb-6">
        <p className="text-sm text-muted">DP-{ticket.data.number}</p>
        <h1 className="mt-1 mb-2 text-2xl font-semibold break-words">
          {ticket.data.title}
        </h1>
        <StatusBadge ticket={ticket.data} />
        <div className="mt-4">
          <TicketActions ticket={ticket.data} onChanged={reloadAll} />
        </div>
      </header>

      <div className="grid items-start gap-6 lg:grid-cols-3">
        <div className="lg:col-span-2">
          <TicketDetails ticket={ticket.data} />
        </div>
        {history.data && <TicketHistory events={history.data} />}
      </div>
    </>
  );
}

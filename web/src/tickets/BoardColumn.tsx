import { TicketCard } from "./TicketCard";
import { statusLabels } from "./types";
import type { ColumnTickets } from "./useColumnTickets";

export function BoardColumn({ column }: { column: ColumnTickets }) {
  const { status, tickets, totalCount, error, loading, hasMore, loadMore } =
    column;
  const label = statusLabels[status];
  const isEmpty = tickets.length === 0;

  return (
    <section
      aria-label={label}
      aria-busy={loading}
      className="w-72 shrink-0 rounded-xl bg-slate-100 p-3 xl:w-auto"
    >
      <h2 className="mb-3 flex justify-between px-1 text-sm font-medium">
        {label}
        <span className="text-slate-600">
          {error && isEmpty ? "-" : totalCount}
        </span>
      </h2>

      <ul className="space-y-2">
        {tickets.map((ticket) => (
          <TicketCard key={ticket.id} ticket={ticket} />
        ))}
      </ul>

      {isEmpty && !loading && (
        <p className="p-4 text-center text-sm text-slate-600">
          {error ? "Not loaded" : "No tickets"}
        </p>
      )}

      {loading && (
        <p className="p-3 text-center text-sm text-slate-600">Loading...</p>
      )}

      {hasMore && !loading && !error && (
        <button
          onClick={loadMore}
          className="mt-2 w-full rounded-lg py-2 text-sm text-brand-700 hover:bg-slate-200"
        >
          Load more
        </button>
      )}
    </section>
  );
}

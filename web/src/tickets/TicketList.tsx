import { LoadError } from "../components/LoadError";
import { Pagination } from "../components/Pagination";
import { TicketTable } from "./TicketTable";
import { useTickets } from "./useTickets";

interface TicketListProps {
  status: string;
  category: string;
  page: number;
  onPageChange: (page: number) => void;
}

export function TicketList({
  status,
  category,
  page,
  onPageChange,
}: TicketListProps) {
  const { result, error, loading, reload } = useTickets({
    status,
    category,
    page,
  });

  return (
    <>
      {error && (
        <LoadError message={error} retrying={loading} onRetry={reload} />
      )}

      {loading && !result && !error && (
        <p className="mt-6 text-slate-600">Loading Tickets...</p>
      )}

      {result && !error && (
        <section
          aria-busy={loading}
          className={`mt-6 ${loading ? "opacity-60" : ""}`}
        >
          <p className="mb-2 text-sm text-slate-600">
            {result.totalCount} {result.totalCount === 1 ? "ticket" : "tickets"}
          </p>
          <div className="rounded-xl border border-slate-200 bg-white">
            {result.items.length === 0 ? (
              <p className="p-8 text-center text-slate-600">
                No tickets here yet.
              </p>
            ) : (
              <TicketTable tickets={result.items} />
            )}
          </div>
          <Pagination
            page={result.page}
            totalPages={result.totalPages}
            onChange={onPageChange}
          />
        </section>
      )}
    </>
  );
}

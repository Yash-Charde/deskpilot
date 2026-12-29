import { useSearchParams } from "react-router";
import { useTickets } from "../tickets/useTickets";
import { categoryLabels, statusLabels } from "../tickets/types";
import { TicketTable } from "../tickets/TicketTable";
import { Pagination } from "../components/Pagination";

export function TicketsPage() {
  const [params, setParams] = useSearchParams();
  const status = params.get("status") ?? "";
  const category = params.get("category") ?? "";
  const page = Number(params.get("page")) || 1;

  const { result, error, loading, reload } = useTickets({
    status,
    category,
    page,
  });

  function changeFilter(name: string, value: string) {
    const next = new URLSearchParams(params);
    if (value) next.set(name, value);
    else next.delete(name);
    next.delete("page");
    setParams(next);
  }

  function changePage(newPage: number) {
    const next = new URLSearchParams(params);
    next.set("page", String(newPage));
    setParams(next);
  }

  return (
    <>
      <h1 className="text-2xl font-semibold">Tickets</h1>

      <div className="mt-4 flex flex-wrap items-center gap-3">
        <div className="flex flex-wrap gap-2">
          {[["", "All"], ...Object.entries(statusLabels)].map(
            ([value, label]) => (
              <button
                key={value}
                aria-pressed={status === value}
                onClick={() => changeFilter("status", value)}
                className={`rounded-full px-3 py-1.5 text-sm ${status === value ? "bg-brand-600 text-white" : "bg-slate-200 text-slate-700 hover:bg-slate-300"}`}
              >
                {label}
              </button>
            ),
          )}
        </div>
        <select
          aria-label="Category"
          value={category}
          onChange={(e) => changeFilter("category", e.target.value)}
          className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm"
        >
          <option value="">All categories</option>
          {Object.entries(categoryLabels).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </select>
      </div>

      {error && (
        <div
          role="alert"
          className="mt-6 rounded-lg bg-red-50 p-4 text-red-800"
        >
          {error}{" "}
          <button
            onClick={reload}
            disabled={loading}
            className="font-medium underline disabled:opacity-60"
          >
            {loading ? "Trying..." : "Try again"}
          </button>
        </div>
      )}

      {loading && !result && (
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
            onChange={changePage}
          />
        </section>
      )}
    </>
  );
}

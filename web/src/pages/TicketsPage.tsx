import { useSearchParams } from "react-router";
import { useAuth } from "../auth/authContext";
import { TicketBoard } from "../tickets/TicketBoard";
import { TicketList } from "../tickets/TicketList";
import { categoryLabels, statusLabels } from "../tickets/types";
import { useTicketView } from "../tickets/useTicketView";

export function TicketsPage() {
  const [params, setParams] = useSearchParams();
  const status = params.get("status") ?? "";
  const category = params.get("category") ?? "";
  const page = Number(params.get("page")) || 1;

  const { session } = useAuth();
  const { view, changeView } = useTicketView();
  const isStaff = session?.user.role !== "Customer";
  const showBoard = isStaff && view === "board";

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
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Tickets</h1>
        {isStaff && (
          <div className="flex gap-1 rounded-lg bg-slate-200 p-1 text-sm">
            {(["list", "board"] as const).map((option) => (
              <button
                key={option}
                aria-pressed={view === option}
                onClick={() => changeView(option)}
                className={`rounded-md px-3 py-1 capitalize ${view === option ? "bg-white font-medium" : "text-slate-600"}`}
              >
                {option}
              </button>
            ))}
          </div>
        )}
      </div>

      <div className="mt-4 flex flex-wrap items-center gap-3">
        {!showBoard && (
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
        )}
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

      {showBoard ? (
        <TicketBoard key={category} category={category} />
      ) : (
        <TicketList
          status={status}
          category={category}
          page={page}
          onPageChange={changePage}
        />
      )}
    </>
  );
}

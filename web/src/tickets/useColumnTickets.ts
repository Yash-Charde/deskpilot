import { useEffect, useState } from "react";
import { api, ApiError } from "../api/client";
import { useAuth } from "../auth/authContext";
import type { PagedResult, Ticket, TicketStatus } from "./types";

export function useColumnTickets(status: TicketStatus, category: string) {
  const { session, logout } = useAuth();
  const token = session?.token;

  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [tryCount, setTryCount] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    async function load() {
      setLoading(true);
      const query = new URLSearchParams({ status, page: String(page) });
      if (category) query.set("category", category);

      try {
        const result = await api<PagedResult<Ticket>>(`tickets?${query}`, {
          token,
          signal: controller.signal,
        });
        if (controller.signal.aborted) return;

        setTickets((current) => {
          const known = new Set(current.map((ticket) => ticket.id));
          return [
            ...current,
            ...result.items.filter((ticket) => !known.has(ticket.id)),
          ];
        });
        setTotalCount(result.totalCount);
        setError("");
      } catch (err) {
        if (controller.signal.aborted) return;
        if (err instanceof ApiError && err.status === 401) return logout();
        setError(
          err instanceof ApiError
            ? err.message
            : "Something went wrong. Try again soon.",
        );
      }
      setLoading(false);
    }

    load();
    return () => controller.abort();
  }, [status, category, page, token, logout, tryCount]);

  return {
    status,
    tickets,
    totalCount,
    error,
    loading,
    hasMore: page * 20 < totalCount,
    loadMore: () => setPage((current) => current + 1),
    reload: () => setTryCount((count) => count + 1),
  };
}

export type ColumnTickets = ReturnType<typeof useColumnTickets>;

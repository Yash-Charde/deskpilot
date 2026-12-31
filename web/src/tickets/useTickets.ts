import { useCallback, useEffect, useState } from "react";
import { useAuth } from "../auth/authContext";
import type { PagedResult, Ticket } from "./types";
import { api, ApiError } from "../api/client";
import { useSettings } from "../settings/settingsContext";

interface TicketFilters {
  status: string;
  category: string;
  page: number;
}

export function useTickets({ status, category, page }: TicketFilters) {
  const { session, logout } = useAuth();
  const token = session?.token;
  const { pageSize } = useSettings();

  const [result, setResult] = useState<PagedResult<Ticket> | null>(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [tryCount, setTryCount] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    async function load() {
      setLoading(true);

      const query = new URLSearchParams({ page: String(page), pageSize });
      if (status) query.set("status", status);
      if (category) query.set("category", category);

      try {
        const tickets = await api<PagedResult<Ticket>>(`tickets?${query}`, {
          token,
          signal: controller.signal,
        });
        if (controller.signal.aborted) return;
        setResult(tickets);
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
  }, [status, category, page, pageSize, token, logout, tryCount]);

  const reload = useCallback(() => setTryCount((count) => count + 1), []);

  return { result, error, loading, reload };
}

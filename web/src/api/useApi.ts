import { useCallback, useEffect, useState } from "react";
import { useAuth } from "../auth/authContext";
import { api, ApiError } from "./client";

export function useApi<T>(path: string | null) {
  const { session, logout } = useAuth();
  const token = session?.token;

  const [data, setData] = useState<T | null>(null);
  const [error, setError] = useState<ApiError | null>(null);
  const [loading, setLoading] = useState(path !== null);
  const [tryCount, setTryCount] = useState(0);

  useEffect(() => {
    if (path === null) return;
    const address = path;
    const controller = new AbortController();

    async function load() {
      setLoading(true);
      try {
        const answer = await api<T>(address, {
          token,
          signal: controller.signal,
        });
        if (controller.signal.aborted) return;
        setData(answer);
        setError(null);
      } catch (err) {
        if (controller.signal.aborted) return;
        if (err instanceof ApiError && err.status === 401) return logout();
        setError(
          err instanceof ApiError
            ? err
            : new ApiError(0, "Something went wrong. Try again soon."),
        );
      }
      setLoading(false);
    }

    load();
    return () => controller.abort();
  }, [path, token, logout, tryCount]);

  const reload = useCallback(() => setTryCount((count) => count + 1), []);

  return { data, error, loading, reload };
}

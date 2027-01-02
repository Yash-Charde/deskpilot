import { useState } from "react";
import { api, ApiError } from "../api/client";
import { useAuth } from "../auth/authContext";
import type { Ticket } from "./types";

export function useTicketAction(ticketId: string, onChanged: () => void) {
  const { session, logout } = useAuth();
  const [sending, setSending] = useState(false);
  const [error, setError] = useState("");

  async function send(action: string, body?: object): Promise<boolean> {
    setSending(true);
    setError("");
    try {
      await api<Ticket>(`tickets/${ticketId}/${action}`, {
        method: "POST",
        body,
        token: session?.token,
      });
      onChanged();
      return true;
    } catch (err) {
      if (err instanceof ApiError && err.status === 401) {
        logout();
        return false;
      }
      if (err instanceof ApiError && err.status === 409) onChanged();
      setError(
        err instanceof ApiError
          ? err.message
          : "Something went wrong. Try again soon.",
      );
      return false;
    } finally {
      setSending(false);
    }
  }

  return { send, sending, error, clearError: () => setError("") };
}

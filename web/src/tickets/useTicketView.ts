import { useState } from "react";

export type TicketView = "list" | "board";
const storageKey = "deskpilot.ticketView";

export function useTicketView() {
  const [view, setView] = useState<TicketView>(() =>
    localStorage.getItem(storageKey) === "board" ? "board" : "list",
  );

  function changeView(next: TicketView) {
    localStorage.setItem(storageKey, next);
    setView(next);
  }

  return { view, changeView };
}

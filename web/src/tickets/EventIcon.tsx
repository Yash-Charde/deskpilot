import type { ReactNode } from "react";
import { Icon } from "../components/icons";
import type { TicketEventType } from "./types";

const green = "bg-green-soft text-green-ink";
const amber = "bg-amber-soft text-amber-ink";
const red = "bg-red-soft text-red-ink";
const purple = "bg-accent-soft text-accent-ink";
const gray = "bg-strong text-muted";

const colors: Record<TicketEventType, string> = {
  Created: gray,
  Claimed: purple,
  Unclaimed: gray,
  Resolved: green,
  ReopenRequested: amber,
  ReopenApproved: amber,
  ReopenRejected: red,
  Closed: gray,
  Reassigned: purple,
};

const shapes: Record<TicketEventType, ReactNode> = {
  Created: <path d="M12 5v14M5 12h14" />,
  Claimed: (
    <>
      <circle cx="12" cy="8" r="3.5" />
      <path d="M5 20c0-4 3-6 7-6s7 2 7 6" />
    </>
  ),
  Unclaimed: <path d="M9 7l-5 5 5 5M4 12h16" />,
  Resolved: <path d="M5 12l5 5 9-10" />,
  ReopenRequested: <path d="M4 5h16v11H10l-4 4v-4H4z" />,
  ReopenApproved: <path d="M5 12a7 7 0 1 0 2-5M5 4v4h4" />,
  ReopenRejected: <path d="M6 6l12 12M18 6L6 18" />,
  Closed: (
    <>
      <rect x="5" y="11" width="14" height="9" rx="2" />
      <path d="M8 11V8a4 4 0 0 1 8 0v3" />
    </>
  ),
  Reassigned: <path d="M4 8h15l-4-4M20 16H5l4 4" />,
};

export function EventIcon({ type }: { type: TicketEventType }) {
  return (
    <span
      className={`flex size-8 shrink-0 items-center justify-center rounded-full ${colors[type]}`}
    >
      <Icon>{shapes[type]}</Icon>
    </span>
  );
}

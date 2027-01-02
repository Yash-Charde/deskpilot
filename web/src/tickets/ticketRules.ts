import type { User } from "../auth/authContext";
import type { Ticket } from "./types";

export type TicketAction =
  | "claim"
  | "unclaim"
  | "resolve"
  | "assign"
  | "requestReopen"
  | "approveReopen"
  | "rejectReopen";

const reopenWindow = 48 * 60 * 60 * 1000;

export function reopenDeadline(ticket: Ticket): number | null {
  if (ticket.status !== "Resolved" || ticket.reopen || !ticket.resolvedAt)
    return null;
  return new Date(ticket.resolvedAt).getTime() + reopenWindow;
}

export function allowedActions(
  ticket: Ticket,
  user: User,
  now: number,
): TicketAction[] {
  const actions: TicketAction[] = [];
  const isAdmin = user.role === "Admin";
  const isManager = isAdmin || user.role === "TeamLead";
  const isMine = ticket.claimedById === user.id;
  const deadline = reopenDeadline(ticket);
  const isWaiting =
    ticket.status === "Resolved" && ticket.reopen === "Requested";

  if (ticket.status === "Open" && (user.role === "Agent" || isAdmin))
    actions.push("claim");

  if (ticket.status === "InProgress" && (isMine || isManager))
    actions.push("resolve");

  if (ticket.status === "InProgress" && isManager) actions.push("assign");

  if (
    ticket.status === "InProgress" &&
    (isMine || isAdmin) &&
    ticket.reopen !== "Approved"
  )
    actions.push("unclaim");

  if (user.role === "Customer" && deadline !== null && now < deadline)
    actions.push("requestReopen");

  if ((isWaiting && isManager) || (ticket.status === "Resolved" && isAdmin))
    actions.push("approveReopen");

  if (isWaiting && isManager) actions.push("rejectReopen");

  return actions;
}

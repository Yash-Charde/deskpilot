export type TicketStatus = "Open" | "InProgress" | "Resolved" | "Closed";
export type TicketCategory = "Billing" | "Technical" | "Account" | "HrPayroll";
export type ReopenState = "Requested" | "Approved" | "Rejected";
export type ResolutionReason =
  | "Solved"
  | "QuestionAnswered"
  | "Duplicate"
  | "NoResponse"
  | "CannotReproduce"
  | "Other";

export type TicketEventType =
  | "Created"
  | "Claimed"
  | "Unclaimed"
  | "Resolved"
  | "ReopenRequested"
  | "ReopenApproved"
  | "ReopenRejected"
  | "Closed"
  | "Reassigned";

export interface Ticket {
  id: string;
  number: number;
  title: string;
  description: string;
  category: TicketCategory;
  status: TicketStatus;
  customerName: string;
  claimedByName: string | null;
  reopen: ReopenState | null;
  createdAt: string;
  claimedById: string | null;
  reopenReason: string | null;
  reopenAnswer: string | null;
  resolvedAt: string | null;
  resolutionReason: ResolutionReason | null;
  resolutionNote: string | null;
  referenceToId: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export const statusLabels: Record<TicketStatus, string> = {
  Open: "Open",
  InProgress: "In Progress",
  Resolved: "Resolved",
  Closed: "Closed",
};

export const categoryLabels: Record<TicketCategory, string> = {
  Billing: "Billing",
  Technical: "Technical",
  Account: "Account",
  HrPayroll: "HR and Payroll",
};

export interface TicketEvent {
  id: string;
  type: TicketEventType;
  userName: string;
  comment: string | null;
  assignedToName: string | null;
  createdAt: string;
}

export const reasonLabels: Record<ResolutionReason, string> = {
  Solved: "Solved",
  QuestionAnswered: "Question answered",
  Duplicate: "Duplicate",
  NoResponse: "No response",
  CannotReproduce: "Can't reproduce",
  Other: "Other",
};

export const eventLabels: Record<TicketEventType, string> = {
  Created: "created the ticket",
  Claimed: "claimed the ticket",
  Unclaimed: "unclaimed the ticket",
  Resolved: "resolved the ticket",
  ReopenRequested: "asked to reopen the ticket",
  ReopenApproved: "approved the reopen request",
  ReopenRejected: "rejected the reopen request",
  Closed: "closed the ticket",
  Reassigned: "moved the ticket",
};

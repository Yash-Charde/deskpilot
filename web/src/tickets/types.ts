export type TicketStatus = "Open" | "InProgress" | "Resolved" | "Closed";
export type TicketCategory = "Billing" | "Technical" | "Account" | "HrPayroll";
export type ReopenState = "Requested" | "Approved" | "Rejected";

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

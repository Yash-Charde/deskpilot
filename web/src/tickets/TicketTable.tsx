import { useAuth } from "../auth/authContext";
import { StatusBadge } from "./StatusBadge";
import { TicketLink } from "./TicketLink";
import { timeAgo } from "./timeAgo";
import { categoryLabels, type Ticket } from "./types";

export function TicketTable({ tickets }: { tickets: Ticket[] }) {
  const { session } = useAuth();
  const isStaff = session?.user.role !== "Customer";

  return (
    <table className="w-full text-left">
      <thead className="border-b border-line text-sm text-muted">
        <tr>
          <th className="px-4 py-3 font-medium">Number</th>
          <th className="px-4 py-3 font-medium">Title</th>
          <th className="px-4 py-3 font-medium">Status</th>
          {isStaff && (
            <th className="hidden px-4 py-3 font-medium md:table-cell">
              Customer
            </th>
          )}
          <th className="hidden px-4 py-3 font-medium md:table-cell">Agent</th>
          <th className="hidden px-4 py-3 font-medium md:table-cell">Age</th>
        </tr>
      </thead>
      <tbody>
        {tickets.map((ticket) => (
          <tr key={ticket.id} className="border-b border-line last:border-0">
            <td className="px-4 py-3 text-sm whitespace-nowrap text-muted">
              DP-{ticket.number}
            </td>
            <td className="px-4 py-3">
              <TicketLink ticket={ticket} />
              <p className="text-sm text-muted">
                {categoryLabels[ticket.category]}
              </p>
            </td>
            <td className="px-4 py-3">
              <StatusBadge ticket={ticket} />
            </td>
            {isStaff && (
              <td className="hidden px-4 py-3 text-sm md:table-cell">
                {ticket.customerName}
              </td>
            )}
            <td className="hidden px-4 py-3 text-sm md:table-cell">
              {ticket.claimedByName ?? "Unassigned"}
            </td>
            <td className="hidden px-4 py-3 text-sm text-muted md:table-cell">
              {timeAgo(ticket.createdAt)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

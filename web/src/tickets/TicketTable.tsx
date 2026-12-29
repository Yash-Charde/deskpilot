import { useAuth } from "../auth/authContext";
import { StatusBadge } from "./StatusBadge";
import { timeAgo } from "./timeAgo";
import { categoryLabels, type Ticket } from "./types";

export function TicketTable({ tickets }: { tickets: Ticket[] }) {
  const { session } = useAuth();
  const isStaff = session?.user.role !== "Customer";

  return (
    <table className="w-full text-left">
      <thead className="border-b border-slate-200 text-sm text-slate-600">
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
          <tr
            key={ticket.id}
            className="border-b border-slate-100 last:border-0"
          >
            <td className="px-4 py-3 text-sm whitespace-nowrap text-slate-600">
              DP-{ticket.number}
            </td>
            <td className="px-4 py-3">
              <p className="font-medium">{ticket.title}</p>
              <p className="text-sm text-slate-600">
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
            <td className="hidden px-4 py-3 text-sm text-slate-600 md:table-cell">
              {timeAgo(ticket.createdAt)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

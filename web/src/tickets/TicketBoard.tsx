import { LoadError } from "../components/LoadError";
import { BoardColumn } from "./BoardColumn";
import { useColumnTickets } from "./useColumnTickets";

export function TicketBoard({ category }: { category: string }) {
  const open = useColumnTickets("Open", category);
  const inProgress = useColumnTickets("InProgress", category);
  const resolved = useColumnTickets("Resolved", category);
  const closed = useColumnTickets("Closed", category);

  const columns = [open, inProgress, resolved, closed];
  const failed = columns.filter((column) => column.error);

  return (
    <>
      {failed.length > 0 && (
        <LoadError
          message={failed[0].error}
          retrying={failed.some((column) => column.loading)}
          onRetry={() => failed.forEach((column) => column.reload())}
        />
      )}

      {failed.length < columns.length && (
        <div className="mt-6 flex items-start gap-4 overflow-x-auto pb-4 xl:grid xl:grid-cols-4">
          {columns.map((column) => (
            <BoardColumn key={column.status} column={column} />
          ))}
        </div>
      )}
    </>
  );
}

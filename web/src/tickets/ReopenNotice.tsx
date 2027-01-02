import { formatDate } from "./formatDate";

interface ReopenNoticeProps {
  deadline: number;
  now: number;
}

export function ReopenNotice({ deadline, now }: ReopenNoticeProps) {
  const minutesLeft = Math.ceil((deadline - now) / 60_000);

  if (minutesLeft <= 0) return null;

  if (minutesLeft <= 15)
    return (
      <p
        role="alert"
        className="mb-3 rounded-lg bg-amber-soft p-3 text-sm text-amber-ink"
      >
        Only {minutesLeft} {minutesLeft === 1 ? "minute" : "minutes"} left to
        ask for this ticket to be reopened.
      </p>
    );

  return (
    <p className="mb-3 text-sm text-muted">
      Not solved? You can ask to reopen this ticket until{" "}
      {formatDate(new Date(deadline).toISOString())}.
    </p>
  );
}

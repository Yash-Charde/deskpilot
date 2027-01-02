import { useApi } from "../api/useApi";
import type { User } from "../auth/authContext";
import { TextArea } from "../components/TextArea";

export function AssignFields({ currentId }: { currentId: string | null }) {
  const agents = useApi<User[]>("agents");

  if (agents.error)
    return (
      <p role="alert" className="text-sm text-danger">
        {agents.error.message}{" "}
        <button
          type="button"
          onClick={agents.reload}
          disabled={agents.loading}
          className="font-medium underline"
        >
          Try again
        </button>
      </p>
    );

  if (!agents.data) return <p className="text-muted">Loading agents...</p>;

  return (
    <>
      <fieldset>
        <legend className="mb-1 text-sm font-medium">New agent</legend>
        <div className="max-h-60 overflow-y-auto rounded-lg border border-line-strong">
          {agents.data.map((agent) => {
            const isCurrent = agent.id === currentId;
            return (
              <label
                key={agent.id}
                className={`flex items-center gap-3 px-3 py-2 ${isCurrent ? "text-muted" : "cursor-pointer hover:bg-subtle"}`}
              >
                <input
                  type="radio"
                  name="agentId"
                  value={agent.id}
                  required
                  disabled={isCurrent}
                />
                {agent.fullName}
                {isCurrent && " (has it now)"}
              </label>
            );
          })}
        </div>
      </fieldset>
      <TextArea label="Comment (optional)" name="comment" />
    </>
  );
}

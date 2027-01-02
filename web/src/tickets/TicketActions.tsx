import { useState } from "react";
import { useAuth } from "../auth/authContext";
import { ActionDialog } from "../components/ActionDialog";
import { Button } from "../components/Button";
import { TextArea } from "../components/TextArea";
import { ResolveFields } from "./ResolveFields";
import { AssignFields } from "./AssignFields";
import { ReopenNotice } from "./ReopenNotice";
import {
  allowedActions,
  reopenDeadline,
  type TicketAction,
} from "./ticketRules";
import { useNow } from "./useNow";
import type { Ticket } from "./types";
import { useTicketAction } from "./useTicketAction";

const actionLabels: Record<TicketAction, string> = {
  claim: "Claim",
  unclaim: "Unclaim",
  resolve: "Resolve",
  assign: "Change agent",
  requestReopen: "Ask to reopen",
  approveReopen: "Reopen",
  rejectReopen: "Reject request",
};

interface TicketActionsProps {
  ticket: Ticket;
  onChanged: () => void;
}

export function TicketActions({ ticket, onChanged }: TicketActionsProps) {
  const { session } = useAuth();
  // Which pop-up is open, or null for none
  const [open, setOpen] = useState<TicketAction | null>(null);
  const { send, sending, error, clearError } = useTicketAction(
    ticket.id,
    onChanged,
  );

  const now = useNow();

  if (!session) return null;

  function start(action: TicketAction) {
    clearError();
    if (action === "claim") send("claim");
    else setOpen(action);
  }

  function close() {
    clearError();
    setOpen(null);
  }

  async function submit(action: string, body?: object) {
    if (await send(action, body)) setOpen(null);
  }

  const deadline = reopenDeadline(ticket);

  return (
    <div>
      {session.user.role === "Customer" && deadline !== null && (
        <ReopenNotice deadline={deadline} now={now} />
      )}
      <div className="flex flex-wrap gap-2">
        {allowedActions(ticket, session.user, now).map((action) => (
          <Button key={action} disabled={sending} onClick={() => start(action)}>
            {actionLabels[action]}
          </Button>
        ))}
      </div>

      {error && !open && (
        <p role="alert" className="mt-2 text-sm text-danger">
          {error}
        </p>
      )}

      {open === "unclaim" && (
        <ActionDialog
          title="Unclaim this ticket?"
          submitLabel="Unclaim"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={(form) =>
            submit("unclaim", { comment: form.get("comment") || null })
          }
        >
          <p className="text-sm text-muted">
            It goes back to Open, so another agent can take it.
          </p>
          <TextArea label="Comment (optional)" name="comment" />
        </ActionDialog>
      )}

      {open === "resolve" && (
        <ActionDialog
          title="Resolve this ticket?"
          submitLabel="Resolve"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={(form) =>
            submit("resolve", {
              reason: form.get("reason"),
              note: form.get("note") || null,
            })
          }
        >
          <ResolveFields wasReopened={ticket.reopen !== null} />
        </ActionDialog>
      )}

      {open === "assign" && (
        <ActionDialog
          title="Move this ticket to another agent?"
          submitLabel="Change agent"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={(form) =>
            submit("assign", {
              agentId: form.get("agentId"),
              comment: form.get("comment") || null,
            })
          }
        >
          <AssignFields currentId={ticket.claimedById} />
        </ActionDialog>
      )}

      {open === "requestReopen" && (
        <ActionDialog
          title="Ask to reopen this ticket?"
          submitLabel="Send request"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={(form) =>
            submit("reopen-request", { reason: form.get("reason") })
          }
        >
          <p className="text-sm text-muted">
            A team lead will look at your request. You can ask only once for
            each ticket.
          </p>
          <TextArea label="What is still wrong?" name="reason" required />
        </ActionDialog>
      )}

      {open === "approveReopen" && (
        <ActionDialog
          title="Reopen this ticket?"
          submitLabel="Reopen"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={() => submit("reopen-request/approve")}
        >
          <p className="text-sm text-muted">
            It goes back to {ticket.claimedByName}, who can't unclaim it.
          </p>
        </ActionDialog>
      )}

      {open === "rejectReopen" && (
        <ActionDialog
          title="Reject this request?"
          submitLabel="Reject request"
          sending={sending}
          error={error}
          onClose={close}
          onSubmit={(form) =>
            submit("reopen-request/reject", { reason: form.get("reason") })
          }
        >
          <TextArea
            label="Reason, shown to the customer"
            name="reason"
            required
          />
        </ActionDialog>
      )}
    </div>
  );
}

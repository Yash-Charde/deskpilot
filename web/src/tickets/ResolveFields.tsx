import { useState } from "react";
import { TextArea } from "../components/TextArea";
import { reasonLabels } from "./types";

export function ResolveFields({ wasReopened }: { wasReopened: boolean }) {
  const [reason, setReason] = useState("");

  return (
    <>
      <p className="text-sm text-muted">
        {wasReopened
          ? "This ticket was already reopened once, so the customer can't ask again. It closes after 48 hours."
          : "The customer can ask to reopen the ticket within 48 hours. After that, it closes."}
      </p>
      <div>
        <label htmlFor="reason" className="mb-1 block text-sm font-medium">
          Reason
        </label>
        <select
          id="reason"
          name="reason"
          required
          value={reason}
          onChange={(e) => setReason(e.target.value)}
          className="w-full rounded-lg border border-line-strong bg-surface px-3 py-2"
        >
          <option value="">Choose a reason</option>
          {Object.entries(reasonLabels).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </select>
      </div>
      <TextArea
        label={reason === "Other" ? "Note" : "Note (optional)"}
        name="note"
        required={reason === "Other"}
      />
    </>
  );
}

import { useEffect, useRef, type ReactNode, type SubmitEvent } from "react";
import { Button } from "./Button";

interface ActionDialogProps {
  title: string;
  submitLabel: string;
  sending: boolean;
  error: string;
  onSubmit: (form: FormData) => void;
  onClose: () => void;
  children?: ReactNode;
}

export function ActionDialog({
  title,
  submitLabel,
  sending,
  error,
  onSubmit,
  onClose,
  children,
}: ActionDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    dialogRef.current?.showModal();
  }, []);

  function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    onSubmit(new FormData(event.currentTarget));
  }

  return (
    <dialog
      ref={dialogRef}
      onClose={onClose}
      aria-labelledby="action-dialog-title"
      className="m-auto w-[calc(100%-2rem)] max-w-md rounded-xl bg-surface p-6 text-ink shadow-lg backdrop:bg-slate-900/50 backdrop:backdrop-blur-sm"
    >
      <h2 id="action-dialog-title" className="text-lg font-semibold">
        {title}
      </h2>
      <form onSubmit={handleSubmit} className="mt-4 space-y-4">
        {children}

        {error && (
          <p role="alert" className="text-sm text-danger">
            {error}
          </p>
        )}

        <div className="flex gap-3 pt-2">
          <Button type="submit" disabled={sending}>
            {sending ? "Sending..." : submitLabel}
          </Button>
          <button
            type="button"
            onClick={() => dialogRef.current?.close()}
            className="rounded-lg border border-line-strong px-4 py-2 hover:bg-subtle"
          >
            Cancel
          </button>
        </div>
      </form>
    </dialog>
  );
}

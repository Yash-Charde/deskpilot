import { useEffect, useRef } from "react";

interface LoadErrorProps {
  message: string;
  retrying: boolean;
  onRetry: () => void;
}

export function LoadError({ message, retrying, onRetry }: LoadErrorProps) {
  const dialogRef = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    if (!retrying) dialogRef.current?.showModal();
  }, [retrying]);

  function close() {
    dialogRef.current?.close();
  }

  return (
    <>
      <div className="py-16 text-center">
        <p className="text-muted">Can't load tickets right now.</p>
        <button
          onClick={onRetry}
          disabled={retrying}
          className="mt-2 font-medium text-link underline disabled:opacity-60"
        >
          {retrying ? "Trying..." : "Try again"}
        </button>
      </div>

      <dialog
        ref={dialogRef}
        aria-labelledby="load-error-title"
        className="m-auto w-[calc(100%-2rem)] max-w-md rounded-xl bg-surface p-6 text-ink shadow-lg backdrop:bg-slate-900/50 backdrop:backdrop-blur-sm"
      >
        <h2 id="load-error-title" className="pr-8 text-lg font-semibold">
          Couldn't load tickets
        </h2>
        <p className="mt-2 text-muted">{message}</p>

        <div className="mt-6 flex gap-3">
          <button
            onClick={onRetry}
            disabled={retrying}
            className="rounded-lg bg-brand-600 px-4 py-2 font-medium text-white hover:bg-brand-700 disabled:opacity-60"
          >
            {retrying ? "Trying..." : "Try again"}
          </button>
          <button
            onClick={close}
            className="rounded-lg border border-line-strong px-4 py-2 hover:bg-subtle"
          >
            Close
          </button>
        </div>

        <button
          onClick={close}
          aria-label="Close"
          className="absolute top-4 right-4 rounded-lg p-2 text-muted hover:bg-subtle"
        >
          <svg
            viewBox="0 0 16 16"
            className="size-4"
            stroke="currentColor"
            strokeWidth="2"
            strokeLinecap="round"
            aria-hidden="true"
          >
            <path d="M3 3l10 10M13 3L3 13" />
          </svg>
        </button>
      </dialog>
    </>
  );
}

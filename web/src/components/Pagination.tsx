interface PaginationProps {
  page: number;
  totalPages: number;
  onChange: (page: number) => void;
}

export function Pagination({ page, totalPages, onChange }: PaginationProps) {
  if (totalPages <= 1) return null;

  const buttonStyle =
    "rounded-lg border border-line-strong bg-surface px-3 py-2 hover:bg-subtle disabled:cursor-not-allowed disabled:opacity-50";

  return (
    <nav
      aria-label="Pages"
      className="mt-4 flex items-center justify-between text-sm"
    >
      <button
        disabled={page <= 1}
        onClick={() => onChange(page - 1)}
        className={buttonStyle}
      >
        Previous
      </button>
      <span>
        Page {page} of {totalPages}
      </span>
      <button
        disabled={page >= totalPages}
        onClick={() => onChange(page + 1)}
        className={buttonStyle}
      >
        Next
      </button>
    </nav>
  );
}

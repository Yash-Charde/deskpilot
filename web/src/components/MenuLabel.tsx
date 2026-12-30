import type { ReactNode } from "react";

interface MenuLabelProps {
  small: boolean;
  children: ReactNode;
}

export function MenuLabel({ small, children }: MenuLabelProps) {
  if (!small) return <span className="min-w-0 text-left">{children}</span>;

  return (
    <span className="text-left md:pointer-events-none md:absolute md:left-full md:ml-3 md:rounded-lg md:bg-ink md:px-3 md:py-2 md:text-sm md:font-normal md:whitespace-nowrap md:text-page md:opacity-0 md:group-hover:opacity-100 md:group-focus-visible:opacity-100">
      {children}
    </span>
  );
}

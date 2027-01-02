import { useId, type ComponentProps } from "react";

interface TextAreaProps extends ComponentProps<"textarea"> {
  label: string;
}

export function TextArea({ label, ...props }: TextAreaProps) {
  const id = useId();

  return (
    <div>
      <label htmlFor={id} className="mb-1 block text-sm font-medium">
        {label}
      </label>
      <textarea
        id={id}
        rows={3}
        maxLength={500}
        className="w-full rounded-lg border border-line-strong bg-surface px-3 py-2 focus:outline-2 focus:outline-brand-600"
        {...props}
      />
    </div>
  );
}

interface ChoiceGroupProps<T extends string> {
  title: string;
  hint: string;
  labels: Record<T, string>;
  value: T;
  onChange: (value: T) => void;
}

export function ChoiceGroup<T extends string>({
  title,
  hint,
  labels,
  value,
  onChange,
}: ChoiceGroupProps<T>) {
  return (
    <fieldset className="rounded-xl border border-line bg-surface p-5">
      <legend className="float-left w-full font-medium">{title}</legend>
      <p className="clear-both text-sm text-muted">{hint}</p>
      <div className="mt-4 flex flex-wrap gap-2">
        {(Object.keys(labels) as T[]).map((option) => (
          <label
            key={option}
            className="cursor-pointer rounded-lg border border-line-strong px-4 py-2 text-sm hover:bg-subtle has-checked:border-brand-600 has-checked:bg-accent-soft has-checked:font-medium has-checked:text-accent-ink has-focus-visible:outline-2 has-focus-visible:outline-brand-600"
          >
            <input
              type="radio"
              name={title}
              checked={value === option}
              onChange={() => onChange(option)}
              className="sr-only"
            />
            {labels[option]}
          </label>
        ))}
      </div>
    </fieldset>
  );
}

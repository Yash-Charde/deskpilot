import { useCallback, useState } from "react";

export function useStoredChoice<T extends string>(
  key: string,
  labels: Record<T, string>,
  fallback: T,
) {
  const [choice, setChoice] = useState<T>(() => {
    const saved = localStorage.getItem(key);

    return saved !== null && Object.hasOwn(labels, saved)
      ? (saved as T)
      : fallback;
  });

  const changeChoice = useCallback(
    (next: T) => {
      localStorage.setItem(key, next);
      setChoice(next);
    },
    [key],
  );

  return [choice, changeChoice] as const;
}

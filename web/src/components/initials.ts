export function initials(fullName: string): string {
  const words = fullName.trim().split(/\s+/);

  const first = words[0][0] ?? "";

  const last = words.length > 1 ? words[words.length - 1][0] : "";

  return (first + last).toUpperCase();
}

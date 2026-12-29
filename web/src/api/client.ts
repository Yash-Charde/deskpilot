export class ApiError extends Error {
  status: number;

  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

export async function api<T>(
  path: string,
  options: {
    method?: string;
    body?: unknown;
    token?: string;
    signal?: AbortSignal;
  } = {},
): Promise<T> {
  const headers: Record<string, string> = {};
  if (options.body !== undefined) headers["Content-Type"] = "application/json";
  if (options.token) headers["Authorization"] = `Bearer ${options.token}`;

  let response: Response;
  try {
    response = await fetch(`/api/${path}`, {
      method: options.method ?? "GET",
      headers,
      body:
        options.body === undefined ? undefined : JSON.stringify(options.body),
      signal: options.signal,
    });
  } catch {
    throw new ApiError(
      0,
      "Could not reach DeskPilot. Check your connection and try again.",
    );
  }

  if (!response.ok)
    throw new ApiError(response.status, await errorMessage(response));

  return (await response.json()) as T;
}

async function errorMessage(response: Response): Promise<string> {
  if (response.status === 429)
    return "Too many tries. Wait a minute and try again.";

  try {
    const problem = await response.json();

    if (problem.errors) return Object.values(problem.errors).flat().join(" ");
    if (problem.title) return problem.title;
  } catch {
    // the answer wasn't JSON, so use the general message below
  }
  return "Something went wrong. Try again soon.";
}

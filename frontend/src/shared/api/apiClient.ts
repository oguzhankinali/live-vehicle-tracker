import type { z } from 'zod';
import { env } from '@/shared/config/env';

export class ApiError extends Error {
  constructor(
    readonly status: number,
    path: string,
  ) {
    super(`GET ${path} failed with status ${status}`);
    this.name = 'ApiError';
  }
}

interface RequestOptions {
  params?: Record<string, string | number | null | undefined>;
  signal?: AbortSignal;
}

/** Loads JSON and checks it against the schema, so wrong data fails here and not in a component. */
export async function apiGet<T>(
  path: string,
  schema: z.ZodType<T>,
  { params = {}, signal }: RequestOptions = {},
): Promise<T> {
  const url = new URL(path, env.apiBaseUrl);

  for (const [name, value] of Object.entries(params)) {
    if (value !== null && value !== undefined) {
      url.searchParams.set(name, String(value));
    }
  }

  const response = await fetch(url, { signal });

  if (!response.ok) {
    throw new ApiError(response.status, path);
  }

  return schema.parse(await response.json());
}

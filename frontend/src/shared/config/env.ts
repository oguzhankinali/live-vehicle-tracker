const apiBaseUrl = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5086';

export const env = {
  apiBaseUrl,
  hubUrl: `${apiBaseUrl}/hubs/vehicles`,
} as const;

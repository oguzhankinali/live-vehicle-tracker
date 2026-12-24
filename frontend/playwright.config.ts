import { defineConfig, devices } from '@playwright/test';

const PORT = 3210;
const isCi = Boolean(process.env.CI);

// Set PLAYWRIGHT_CHANNEL=msedge or chrome to use an installed browser instead of downloading one.
const desktop = { ...devices['Desktop Chrome'], channel: process.env.PLAYWRIGHT_CHANNEL };

export default defineConfig({
  testDir: 'e2e',
  forbidOnly: isCi,
  retries: isCi ? 1 : 0,
  use: {
    baseURL: `http://localhost:${PORT}`,
    trace: 'retain-on-failure',
  },
  projects: [
    { name: 'desktop', use: desktop },
    { name: 'mobile', use: { ...desktop, viewport: { width: 375, height: 667 } } },
  ],
  webServer: {
    command: `npm run dev -- --port ${PORT}`,
    url: `http://localhost:${PORT}/tr`,
    reuseExistingServer: !isCi,
    timeout: 120_000,
    env: { NEXT_PUBLIC_API_URL: 'http://api.test' },
  },
});

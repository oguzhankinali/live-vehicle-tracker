import type { NextConfig } from 'next';
import createNextIntlPlugin from 'next-intl/plugin';

const withNextIntl = createNextIntlPlugin('./src/i18n/request.ts');

const SECURITY_HEADERS = [
  { key: 'X-Content-Type-Options', value: 'nosniff' },
  // No other site may show this one in a frame.
  { key: 'Content-Security-Policy', value: "frame-ancestors 'none'" },
  // OpenStreetMap needs to see which site loads its tiles, but not the full address.
  { key: 'Referrer-Policy', value: 'strict-origin-when-cross-origin' },
];

const nextConfig: NextConfig = {
  reactStrictMode: true,
  poweredByHeader: false,
  headers: async () => [{ source: '/:path*', headers: SECURITY_HEADERS }],
  // The Docker image only copies the standalone server.
  output: 'standalone',
  // Otherwise "next dev" writes an AGENTS.md into the project.
  agentRules: false,
  experimental: { agentUpgrade: false },
};

export default withNextIntl(nextConfig);

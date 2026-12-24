import type { NextConfig } from 'next';
import createNextIntlPlugin from 'next-intl/plugin';

const withNextIntl = createNextIntlPlugin('./src/i18n/request.ts');

const nextConfig: NextConfig = {
  reactStrictMode: true,
  // The Docker image only copies the standalone server.
  output: 'standalone',
  // Otherwise "next dev" writes an AGENTS.md into the project.
  agentRules: false,
  experimental: { agentUpgrade: false },
};

export default withNextIntl(nextConfig);

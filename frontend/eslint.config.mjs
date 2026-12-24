import { defineConfig, globalIgnores } from 'eslint/config';
import nextVitals from 'eslint-config-next/core-web-vitals';
import nextTypeScript from 'eslint-config-next/typescript';

const restrictImports = (...patterns) => ({
  'no-restricted-imports': ['error', { patterns }],
});

/**
 * Dependency direction: app -> features -> shared.
 * Features never import each other; the app layer combines them.
 */
const layerRules = [
  {
    files: ['src/shared/**'],
    rules: restrictImports({
      group: ['@/features/*', '@/app/*'],
      message: 'shared must not depend on features or on the app layer.',
    }),
  },
  {
    files: ['src/features/**'],
    rules: restrictImports(
      {
        group: ['@/features/*', '@/app/*'],
        message: 'Features must not import each other. Combine them in src/app or move the code to src/shared.',
      },
      {
        group: ['../../*'],
        message: 'This path leaves the feature. Use "@/shared/..." instead.',
      },
    ),
  },
  {
    files: ['src/app/**'],
    rules: restrictImports({
      group: ['@/features/*/*'],
      message: 'Import features through their index.ts.',
    }),
  },
];

export default defineConfig([
  ...nextVitals,
  ...nextTypeScript,
  {
    rules: {
      '@typescript-eslint/no-explicit-any': 'error',
    },
  },
  ...layerRules,
  globalIgnores(['.next/**', 'next-env.d.ts', 'src/shared/api/schema.ts', 'playwright-report/**', 'test-results/**']),
]);

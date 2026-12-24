import { fileURLToPath } from 'node:url';
import vue from '@vitejs/plugin-vue';
import { defineConfig } from 'vitest/config';

export default defineConfig({
  plugins: [vue() as unknown as never],
  resolve: {
    alias: [
      { find: '@services', replacement: fileURLToPath(new URL('./src/services', import.meta.url)) },
      {
        find: /^quasar$/,
        replacement: fileURLToPath(
          new URL('./node_modules/quasar/dist/quasar.client.js', import.meta.url),
        ),
      },
    ],
  },
  test: {
    environment: 'jsdom',
    environmentOptions: { jsdom: { url: 'http://localhost/' } },
    globals: true,
    include: ['src/**/*.spec.ts'],
    setupFiles: ['src/test-setup.ts'],
    css: false,
  },
});

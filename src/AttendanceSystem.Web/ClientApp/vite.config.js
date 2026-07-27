import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { resolve } from 'node:path';

const page = (name) => resolve(__dirname, `src/pages/${name}.js`);

export default defineConfig({
  plugins: [vue()],
  build: {
    outDir: resolve(__dirname, '../wwwroot/js/dist'),
    emptyOutDir: true,
    rollupOptions: {
      input: {
        'attendance-clock': page('attendance-clock'),
        'attendance-history': page('attendance-history'),
        'leave-apply': page('leave-apply'),
        'leave-history': page('leave-history'),
        'overtime-apply': page('overtime-apply'),
        'overtime-history': page('overtime-history'),
        approvals: page('approvals'),
        delegates: page('delegates'),
        users: page('users'),
      },
      output: {
        entryFileNames: '[name].js',
        chunkFileNames: 'chunks/[name]-[hash].js',
        assetFileNames: 'assets/[name]-[hash][extname]',
      },
    },
  },
});

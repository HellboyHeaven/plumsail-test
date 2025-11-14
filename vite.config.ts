import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'
import { viteSingleFile } from 'vite-plugin-singlefile'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue(), vueDevTools(), viteSingleFile()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  // build: {
  //   rollupOptions: {
  //     output: {
  //       // Bundle all JS/CSS into a single file
  //       manualChunks: () => 'bundle.js',
  //     },
  //   },
  //   cssCodeSplit: false, // merge all CSS into JS bundle
  // },
})

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

// Les appels /api sont relayés vers l'API .NET lancée sur le port 5080.
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})

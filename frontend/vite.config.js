import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from "@tailwindcss/vite";

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5321,
    strictPort: true,
    proxy: {
      '/api': {
        target: 'https://localhost:7282', // backend-poort
        changeOrigin: true,
        secure: false, // lokaal ontwikkelcertificaat
      },
    },
  },
})
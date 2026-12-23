import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// /api and /uploads go to the Ocelot gateway, which routes them to the right service
const target = process.env.ASPNETCORE_URLS?.split(';')[0] ?? 'http://localhost:5000'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      '^/(api|uploads)': {
        target,
        changeOrigin: true,
      },
    },
  },
})

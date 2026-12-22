import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { VitePWA } from 'vite-plugin-pwa'

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    react(),
    VitePWA({
      registerType: 'autoUpdate',
      injectRegister: false,
      devOptions: { enabled: false },
      includeAssets: ['favicon.svg', 'apple-touch-icon.png'],
      manifest: {
        name: 'Maza — поиск заведений',
        short_name: 'Maza',
        description: 'Поиск, выбор и бронирование заведений общественного питания в Таджикистане',
        theme_color: '#863bff',
        background_color: '#ffffff',
        display: 'standalone',
        start_url: '/',
        lang: 'ru',
        icons: [
          { src: '/favicon.svg', sizes: 'any', type: 'image/svg+xml', purpose: 'any' },
          { src: '/pwa-192x192.png', sizes: '192x192', type: 'image/png', purpose: 'any' },
          { src: '/pwa-512x512.png', sizes: '512x512', type: 'image/png', purpose: 'any' },
          { src: '/maskable-icon-512x512.png', sizes: '512x512', type: 'image/png', purpose: 'maskable' },
        ],
      },
      workbox: {
        navigateFallback: '/index.html',
        runtimeCaching: [
          {
            // Catalog/search/venue reads: serve from cache instantly, refresh in background.
            urlPattern: /\/api\/v1\/venues(\/.*)?$/,
            method: 'GET',
            handler: 'StaleWhileRevalidate',
            options: { cacheName: 'maza-venues', expiration: { maxEntries: 200, maxAgeSeconds: 60 * 60 * 24 } },
          },
          {
            urlPattern: /\/api\/v1\/favorites(\/.*)?$/,
            method: 'GET',
            handler: 'StaleWhileRevalidate',
            options: { cacheName: 'maza-favorites', expiration: { maxEntries: 50, maxAgeSeconds: 60 * 60 * 24 } },
          },
          {
            // Mutations must never be served stale from cache — always hit the network.
            urlPattern: /\/api\/v1\/.*/,
            method: 'GET',
            handler: 'NetworkFirst',
            options: { cacheName: 'maza-api', networkTimeoutSeconds: 5 },
          },
        ],
      },
    }),
  ],
})

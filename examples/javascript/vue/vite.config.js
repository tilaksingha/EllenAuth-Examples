import { defineConfig } from "vite";
import vue from "@vitejs/plugin-vue";

// The Vue app talks only to /api/*; Vite proxies those calls to the
// zero-dependency Node server in server/ (which holds the app secret and
// talks to EllenAuth). Run `npm run server` alongside `npm run dev`.
export default defineConfig({
  plugins: [vue()],
  server: {
    port: 5173,
    proxy: {
      "/api": "http://127.0.0.1:8788",
    },
  },
});

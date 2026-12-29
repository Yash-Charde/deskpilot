import tailwindcss from "@tailwindcss/vite";
import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    proxy: {
      // Requests to /api go to the gateway, so the browswer sees one address (no CORS)
      "/api": "http://localhost:5100",
    },
  },
});

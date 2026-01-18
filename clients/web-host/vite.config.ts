import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Minimal Vite config for the WebGL host shell.
export default defineConfig({
  plugins: [react()],
  build: {
    outDir: "dist",
    sourcemap: true
  },
  server: {
    port: 5173
  }
});


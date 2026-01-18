# Web Host (WebGL wrapper)

Lightweight Vite/React shell that embeds the Unity WebGL build, handles loading UX, and applies environment config/feature flags.

## Usage
1) `npm install`
2) Place Unity WebGL outputs under `public/Build` and `public/StreamingAssets`.
3) Provide `public/config/config.dev.json` (or other env) with endpoints/flags/CDN base.
4) `npm run dev` to preview locally; `npm run build` to emit static assets for CDN/hosting.

## Env config
- `public/config/config.dev.json` is fetched at runtime; adjust paths in `src/config.ts` if needed.
- Keep CDN base/path versioning in config so the loader can resolve asset URLs.

## Deploy
- Upload `dist/` to your CDN/hosting provider.
- Ensure caching rules allow `Build/*.data.gz`/`.wasm.gz` with proper `Content-Type` and `Content-Encoding`.


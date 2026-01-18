# Architecture Overview

## Goals
- Single Unity codebase deployable to WebGL, iOS, and Android.
- Web host wraps WebGL build with loading UX, flags, and CDN config.
- Clear seams for platform services (auth, telemetry, IAP, saves, entitlements).

## High-level structure
- `clients/unity/`: Unity project root, modularized via UPM packages.
- `clients/web-host/`: Web shell to load the WebGL build and manage runtime flags/config.
- `infra/config/`: Environment manifests shared across clients.
- `infra/ci/`: CI workflows for batch builds and delivery.
- `platforms/<platform>/`: Native metadata, signing, post-build steps.
- `tools/`: Automation scripts for builds, uploads, and codegen.

## Unity package boundaries
- `com.game.core`: Gameplay systems, data models, scene flow, bootstrap.
- `com.game.platform`: Platform services (auth, telemetry, IAP wrappers, save sync, entitlements).
- `com.game.ui`: UI kit, theming, localization assets.
- `com.game.net`: Networking abstractions/clients for backend services.

## Build flow (concept)
1) Unity batch build emits WebGL/iOS/Android artifacts under `build/`.
2) Web host packages WebGL build into deployable static site and pushes to CDN.
3) Mobile exports are opened in Xcode/Gradle for signing and store submission.
4) CI orchestrates builds, caching, and uploads.

## Config sharing
- `infra/config/config.<env>.json` consumed by Unity (copy to `StreamingAssets`) and the web host at build time.
- Feature flags and endpoints live alongside CDN paths for the WebGL payload.

## Extensibility notes
- Add new UPM packages for major domains (e.g., matchmaking, inventory).
- Keep platform-specific code behind service interfaces in `com.game.platform`.
- Keep environment-variant data in config files, not code.


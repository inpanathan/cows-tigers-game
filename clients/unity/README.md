# Unity Client

Primary Unity project targeting WebGL, iOS, and Android. Open this folder in your chosen LTS editor; Unity will regenerate `Library` and default project settings if missing (kept out of VCS).

## Modules (UPM)
- `com.game.core` – gameplay bootstrap, systems, data models, scene flow.
- `com.game.platform` – auth, telemetry, IAP wrappers, save sync, entitlement checks.
- `com.game.ui` – shared UI kit, themes, localization assets.
- `com.game.net` – networking abstractions/clients.

Packages live under `Packages/` and are referenced locally via `manifest.json`.

## Build outputs
- WebGL: `build/webgl/`
- iOS export: `build/ios/`
- Android export: `build/android/`

## Notes
- Add Unity modules via `Packages/manifest.json` as features require.
- Keep platform-specific code behind interfaces inside `com.game.platform`.
- Copy environment configs from `infra/config` into `StreamingAssets` during builds.


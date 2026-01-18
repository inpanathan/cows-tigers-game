# Release Checklist (baseline)

- [ ] Bump version across packages and changelog.
- [ ] Verify `infra/config/config.<env>.json` values for target environment.
- [ ] Run Unity batch builds for WebGL/iOS/Android; archive outputs under `build/`.
- [ ] WebGL: validate loader UI, flags, CDN paths; smoke test locally via web host.
- [ ] iOS: open Xcode export, update signing, run on device/TestFlight.
- [ ] Android: update keystore/signing, run on device/internal track.
- [ ] Telemetry endpoints and privacy settings verified for platform policies.
- [ ] Store metadata updated (screenshots, descriptions, age ratings).
- [ ] Tag release and push artifacts to CDN/TestFlight/Play Store tracks.


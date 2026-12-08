# ADR 0002: Automatic Update Mechanism

## Status

Accepted (Phase 0)

## Context

Updates must be automatic where possible, preserve settings and browser sessions, support rollback, never interrupt an active simulator session, and never embed credentials or GitHub tokens in binaries.

## Decision

- Distribute portable zip packages via **GitHub Releases**.
- Publish a companion **`latest.json`** manifest containing version, HTTPS package URL, SHA-256 digest, channel, and minimum app version.
- Run updates through a separate **`SimOverlay.Updater.exe`** so `SimOverlay.exe` can be replaced.
- Flow: download to LocalAppData cache → verify SHA-256 → extract to staging → apply only when simulator processes are not running → keep previous install for rollback.
- Integrity: SHA-256 of the release zip is mandatory. Authenticode signing is optional future work if a certificate becomes available.
- Configuration of the manifest base URL lives in user-writable settings; no secrets in the binary.

## Consequences

- Public release assets are required for unattended download (or the user supplies a reachable HTTPS URL).
- Update apply is deferred while known simulator processes are detected.
- Rollback restores the previous package contents if the post-apply health check fails.
- CI must compute and publish the SHA-256 alongside the zip and manifest.

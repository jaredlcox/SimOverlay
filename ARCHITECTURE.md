# Architecture

## Vision

SimOverlay is a dedicated floating browser for golf simulator environments. It must coexist with simulator software without integrations, elevation, or OS policy changes.

## Design principles

1. Prefer compatibility with Windows 10 1809 over newer APIs.
2. Keep the dependency surface tiny.
3. Separate UI process from updater process.
4. Keep user data outside the install directory so updates are non-destructive.
5. Never interrupt an active simulator session for updates.
6. Document assumptions and unverified claims explicitly.

## Process model

```text
SimOverlay.exe          UI host (WinForms). Orchestrates browser and settings.
SimOverlay.Core.dll     Shared library (paths, manifest, hashing, safety checks).
SimOverlay.Updater.exe  Download, verify, stage, apply, rollback.
msedge.exe / chrome.exe External Chromium in --app mode (Phases 0–4).
```

Browser content is **orchestrated** (not HWND-embedded) in Phase 1: Chromium runs as a separate `--app` process and SimOverlay locates its top-level window by PID, then moves/resizes it to the overlay content area. HWND reparenting/`SetParent` is avoided because modern Edge/Chrome often break under embedding. WebView2 remains intentionally unused for the target PC’s update constraints.

## Logical components

| Component | Responsibility |
|-----------|----------------|
| UI shell | Version display, smoke launch, future overlay chrome / tray / hotkeys |
| AppPaths | Install vs LocalAppData locations |
| BrowserLauncher | Discover Edge/Chrome; launch with dedicated `--user-data-dir` |
| UpdateManifest | Parse `latest.json` |
| Integrity | SHA-256 verify packages |
| UpdateApplier | Stage → apply → rollback |
| SimulatorGuard | Detect known simulator process names before applying updates |

## Data layout

### Install directory (replaceable)

```text
<install>\
  SimOverlay.exe
  SimOverlay.Updater.exe
  SimOverlay.Core.dll
  VERSION
  LICENSE
  previous\          # last good install snapshot (managed by updater)
```

### User data (persistent)

```text
%LOCALAPPDATA%\SimOverlay\
  settings.json
  bookmarks.json          # Phase 4
  browser-profile\        # Chromium user-data-dir
  updates\
    cache\
    staging\
```

## Update flow

```text
latest.json (HTTPS)
    -> download zip to updates\cache
    -> SHA-256 verify
    -> extract to updates\staging\<version>
    -> abort if simulator processes running
    -> snapshot current install to previous\
    -> copy staging into install
    -> write VERSION
    -> health check (process start / VERSION)
    -> rollback from previous\ on failure
```

Manifest fields: `version`, `channel`, `publishedAt`, `url`, `sha256`, `minAppVersion`, `releaseNotesUrl`.

No GitHub tokens or credentials are embedded in binaries. Public release assets (or a user-configured HTTPS base URL) are required.

## Build system

- Classic .NET Framework projects targeting `v4.7.2`
- `Microsoft.NETFramework.ReferenceAssemblies.net472` for machines without targeting packs
- MSBuild 16+ and NuGet restore (see `scripts/build.ps1`)
- SemVer from `Directory.Build.props`

## Target environment assumptions

| Item | Assumption | Verified? |
|------|------------|-----------|
| OS | Windows 10 1809+ | Assumed for target; not Phase 0 tested |
| Runtime | .NET Framework 4.7.2+ | Dev machine has 4.8 |
| Browser | Edge or Chrome installed | Dev machine: both found |
| Privileges | Standard user / local admin available but not required | Design intent |
| Display | 1920×1080 projector + possible multi-monitor | Phase 1+/6 |
| Simulator | aboutGOLF may use exclusive fullscreen / GPU flip | Unverified |

## Known limitations (Phase 3)

- Browser is a separate top-level window aligned to the host content area (not an in-process control).
- Click-through disables mouse input to the overlay; exit via hotkey or tray only.
- Global hotkeys may conflict with other apps or simulator software; failures are reported in the status bar.
- Start with Windows uses HKCU Run pointing at the current portable EXE path; moving the install folder requires re-enabling the option.
- No Authenticode signing (SHA-256 only).
- Streaming DRM in `--app` / custom profiles is unverified.
- Overlay vs aboutGOLF z-order and exclusive fullscreen coexistence is **unverified on bay hardware**.
- CI runners are not the bay PC; green CI does not equal bay compatibility.

## Future evolution

- Phase 1: dedicated overlay HWND and window management
- Phase 4: bookmarks, navigation chrome, streaming hardening
- Phase 5: simulator process profiles and per-sim preferences
- Optional later: Authenticode; evaluate WebView2 only if Evergreen can be guaranteed offline

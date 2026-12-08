# SimOverlay

Lightweight Windows desktop overlay browser for golf simulator bays. Watch live sports, stream video, and browse the web in a floating window while using aboutGOLF, GSPro, TrackMan, E6 Connect, and similar Windows simulators — without modifying simulator software.

> **Status:** Phase 3 (opacity, click-through, borderless, hotkeys). Browser bookmarks/streaming polish and production simulator validation are not complete. Do not treat this build as production-ready on a bay PC.

## Goals

- Always-on-top, resizable overlay browser (Phase 1+)
- Portable, per-user deployment (no admin required for normal use)
- Compatible with **Windows 10 Pro 1809** (build 17763) and .NET Framework 4.7.2+
- Preserve settings and browser sessions across updates
- Secure staged updates with integrity checks and rollback
- Never modify aboutGOLF files, Group Policy, or require Windows Updates

## Technology

| Area | Choice |
|------|--------|
| Language | C# |
| Runtime | .NET Framework 4.7.2 |
| UI | Windows Forms + Win32 |
| Browser (initial) | Installed Edge/Chrome in `--app` mode |
| Packaging | Portable zip |
| Updates | GitHub Releases + `latest.json` + SHA-256 |

See [ARCHITECTURE.md](ARCHITECTURE.md) and [docs/decisions](docs/decisions) for details.

## Repository layout

```text
src/SimOverlay            WinForms application shell
src/SimOverlay.Core       Shared paths, versioning, updates, browser discovery
src/SimOverlay.Updater    Staged installer / rollback CLI
tests/SimOverlay.Tests    NUnit unit tests
scripts/                  build.ps1, test.ps1, package.ps1
.github/workflows/        CI and GitHub Releases
```

## Prerequisites (development)

- Windows 10/11 development machine
- MSBuild (Visual Studio 2019 Build Tools or newer)
- NuGet CLI (`tools/nuget.exe` is downloaded by `scripts/build.ps1` if missing)
- .NET Framework 4.7.2+ runtime (4.8 is fine)
- Optional: Edge and/or Chrome for the browser smoke test

**Note:** This project intentionally does **not** require the .NET SDK. Builds use MSBuild + NuGet restore with `Microsoft.NETFramework.ReferenceAssemblies`.

## Build

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1
```

## Test

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\test.ps1
```

## Package (portable zip)

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\package.ps1
```

Output: `artifacts/SimOverlay-<version>-win-anycpu.zip` plus a local `latest.json` sample.

## Run (smoke)

After building:

```powershell
.\src\SimOverlay\bin\Release\SimOverlay.exe
```

The Phase 0 UI shows the version and can launch Edge/Chrome in app mode against a dedicated profile under `%LOCALAPPDATA%\SimOverlay\browser-profile`.

## Deploy to a simulator PC

1. Copy the portable zip from a GitHub Release (or local `artifacts/`) to the bay PC.
2. Extract to a user-writable folder (for example `%LOCALAPPDATA%\Programs\SimOverlay`).
3. Run `SimOverlay.exe` (no administrator elevation required).
4. Do **not** deploy untested builds directly to an active bay.

User data (settings, sessions, update cache) lives in `%LOCALAPPDATA%\SimOverlay\` and survives application file updates.

## Versioning and releases

- Semantic Versioning via [Directory.Build.props](Directory.Build.props)
- Changelog: [CHANGELOG.md](CHANGELOG.md)
- Tag `vX.Y.Z` to trigger the release workflow
- Current version: **0.4.0**

## Local verification

Recorded on the development host (not the simulator bay):

| Check | Result |
|-------|--------|
| MSBuild 16.11 Release build | Passed |
| NUnit suite (`scripts/test.ps1`) | Passed |
| Portable package (`scripts/package.ps1`) | `artifacts/SimOverlay-<version>-win-anycpu.zip` |
| Overlay always-on-top / resize / persist | Phase 1 |
| Tray show/hide/exit + Start with Windows | Phase 2 |
| Opacity / click-through / borderless / hotkeys | Phase 3 |
| aboutGOLF bay coexistence | **Not tested** — see [docs/manual-tests](docs/manual-tests) |

## Compatibility statement

Phase 0 validates **build/test/package infrastructure** on the development machine. Compatibility with the aboutGOLF bay (Win10 1809, GTX 1660 Ti, projector, exclusive fullscreen) is **not claimed** until Phase 6 hardware testing.

## Development roadmap

See [ROADMAP.md](ROADMAP.md). Agents and contributors: read [AGENTS.md](AGENTS.md) before making changes.

## License

MIT — see [LICENSE](LICENSE).

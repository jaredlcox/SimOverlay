# AGENTS.md — SimOverlay development instructions

Instructions for humans and coding agents working in this repository.

## Mission

Build a portable Windows overlay browser for golf simulator PCs. Compatibility with **Windows 10 Pro 1809 (build 17763)** and coexistence with aboutGOLF (and later other sims) is mandatory.

## Hard rules

1. **Never** sacrifice Win10 1809 / .NET Framework 4.7.2 compatibility without explicit human approval.
2. **Never** modify aboutGOLF files, other simulator installs, or system Group Policy.
3. **Do not** require administrator privileges unless absolutely necessary and documented.
4. **Preserve** `%LOCALAPPDATA%\SimOverlay\` settings and browser sessions across updates.
5. **Never** embed credentials, GitHub tokens, or private keys in source or binaries.
6. **Never** instruct operators to deploy untested commits directly to the simulator PC.
7. **Updates must not** apply while configured simulator processes are running.
8. Prefer clear separation of responsibilities; avoid unnecessary abstractions and NuGet packages.
9. Document known limitations. **Do not** claim Windows/bay compatibility without appropriate testing.
10. Respect phase discipline: do **not** start the next phase until the current phase has been reviewed and approved. Current baseline after Phase 3: **0.4.0**.

## Target stack (locked)

- C# / .NET Framework **4.7.2**
- Windows Forms + Win32 P/Invoke
- MSBuild + NuGet (not `dotnet build` as the primary path)
- Edge primary / Chrome fallback via `--app` + dedicated `--user-data-dir`
- Portable zip distribution
- Updater as a **separate** EXE

Avoid: .NET 6/8+ as the app runtime, WebView2 Evergreen dependency, Squirrel/ClickOnce, DI containers, heavy UI frameworks.

## API / OS constraints

- Prefer APIs available on Windows 10 1809.
- Do not require optional Windows features that need Updates/admin.
- Keep `Prefer32Bit` false; AnyCPU is the default packaging RID label `win-anycpu`.

## Project map

| Path | Own |
|------|-----|
| `src/SimOverlay.Core` | Paths, version, manifest, hash, update apply/rollback, browser discovery, simulator guard |
| `src/SimOverlay` | WinForms UI only |
| `src/SimOverlay.Updater` | CLI entry for update operations |
| `tests/SimOverlay.Tests` | NUnit tests for Core |
| `scripts/` | build / test / package |
| `docs/decisions/` | ADRs |

## Build / test conventions

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\test.ps1
powershell -ExecutionPolicy Bypass -File .\scripts\package.ps1
```

- Unit tests belong in `SimOverlay.Tests` and must not require UI, network, or admin.
- Name tests `MethodOrBehavior_Scenario_Expected`.
- Cover: path roots, semver compare, manifest parse, SHA-256 verify, stage/apply/rollback on temp dirs, browser path resolution with fake file layout where possible.
- Do not add UI automation in early phases unless requested.

## Versioning

- Single source: `Directory.Build.props`
- Update `CHANGELOG.md` under `[Unreleased]` as you go; move to a version section on release
- Tags: `vMAJOR.MINOR.PATCH`

## Update security checklist

- HTTPS manifest and package URLs only
- SHA-256 required before extract/apply
- Stage before swap; keep `previous\` for rollback
- Refuse apply when simulator processes are detected
- No tokens in repo, CI logs should mask secrets if ever introduced for private assets

## Documentation expectations

- New architectural choices → ADR under `docs/decisions/`
- Compatibility unknowns → state “unverified” in ARCHITECTURE or PR text
- User-facing behavior changes → CHANGELOG entry

## Phase discipline

| Phase | Focus | Status |
|-------|--------|--------|
| 0 | Infrastructure, docs, CI, updater, smoke app | Done (0.1.0) |
| 1 | Overlay window management | Done (0.2.0) |
| 2 | Settings polish, tray, startup | Done (0.3.0) |
| 3 | Transparency, click-through, borderless, hotkeys | Done (0.4.0) |
| 4 | Bookmarks, navigation, streaming | Next |
| 5 | Simulator detection / prefs | Pending |
| 6 | Bay testing, performance, 1.0.0 | Pending |

Do not jump ahead of the approved phase without human approval.

## Local environment notes (recorded Phase 0)

- Dev host had .NET Framework **4.8** runtime, MSBuild **16.11** (VS 2019 Build Tools), Edge + Chrome present.
- No .NET Framework 4.x targeting pack installed; builds rely on NuGet reference assemblies.
- No .NET SDK required for the supported build path.

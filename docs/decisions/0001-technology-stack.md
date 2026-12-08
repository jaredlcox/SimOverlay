# ADR 0001: Technology Stack

## Status

Accepted (Phase 0)

## Context

SimOverlay must run on a locked-down Windows 10 Pro 1809 (build 17763) golf simulator PC with no required Windows Updates, no admin elevation for normal use, and no changes to aboutGOLF or Group Policy. The initial hardware includes an Intel i7-9700K, GTX 1660 Ti, 16 GB RAM, and a 1080p projector.

## Decision

- Language/runtime: C# on **.NET Framework 4.7.2**
- UI: **Windows Forms** plus native **Win32** APIs where needed
- Browser: installed **Microsoft Edge** (primary) or **Google Chrome** (fallback) launched in `--app` mode with a dedicated user-data directory
- Dependencies: minimize NuGet; allow build-only reference assemblies and NUnit for tests
- Deployment: portable zip, per-user data under `%LOCALAPPDATA%\SimOverlay`

## Consequences

- Compatible with Windows 10 1809 out of the box (4.7.2 is present; 4.8 is fine if installed).
- Avoids WebView2 Evergreen runtime requirements under restricted update policies.
- Builds require MSBuild + NuGet restore (not `dotnet build` alone on machines without the .NET SDK).
- True HWND embedding / overlay chrome is deferred to Phase 1; Phase 0 only validates launch paths.
- Streaming DRM and exclusive-fullscreen simulator interactions remain unverified until later phases.

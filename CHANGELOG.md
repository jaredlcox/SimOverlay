# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.4.0] - 2026-12-08

### Added

- Adjustable opacity (20–100%) for host and orchestrated browser window.
- Click-through mode via `WS_EX_TRANSPARENT` (toggle from UI, tray, or hotkey).
- Borderless viewing mode with toolbar drag to move the window.
- Global hotkeys: Ctrl+Shift+O/C/B and Ctrl+Shift+Up/Down (optional, no admin).

### Fixed

- Open/Stop toolbar buttons now use black text on a light background for readability.

## [0.3.0] - 2026-12-08

### Added

- System tray icon with Show, Hide, preference toggles, and Exit.
- Minimize-to-tray and close-to-tray behavior (both enabled by default).
- Per-user Start with Windows via HKCU Run (no elevation / no GPO).
- Settings flags: `minimizeToTray`, `closeToTray`, `startWithWindows`.

## [0.2.0] - 2026-12-08

### Added

- Phase 1 overlay host: resizable, always-on-top window with URL bar and Open/Stop controls.
- Persistent window bounds and last URL via `%LOCALAPPDATA%\SimOverlay\settings.json`.
- Multi-monitor aware bounds clamping on restore.
- Chromium app-mode session orchestration (locate window by PID, align to content area).
- Manual test notes template for aboutGOLF bay validation.

### Changed

- Replaced Phase 0 fixed dialog smoke UI with the overlay shell.

## [0.1.0] - 2026-12-08

### Added

- Phase 0 project infrastructure: solution, Core library, WinForms shell, and Updater CLI.
- Portable packaging scripts and GitHub Actions CI/release workflows.
- Staged update mechanism with SHA-256 verification and rollback support.
- Architecture, roadmap, and agent development guidance documents.
- Minimal smoke UI to detect Edge/Chrome and launch Chromium app mode.

[Unreleased]: https://github.com/OWNER/SimOverlay/compare/v0.4.0...HEAD
[0.4.0]: https://github.com/OWNER/SimOverlay/releases/tag/v0.4.0
[0.3.0]: https://github.com/OWNER/SimOverlay/releases/tag/v0.3.0
[0.2.0]: https://github.com/OWNER/SimOverlay/releases/tag/v0.2.0
[0.1.0]: https://github.com/OWNER/SimOverlay/releases/tag/v0.1.0

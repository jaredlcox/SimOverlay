# Roadmap

Semantic versioning: Phase 0 **0.1.0**, Phase 1 **0.2.0**, Phase 2 **0.3.0**, Phase 3 **0.4.0**. Later phases increment minor versions until 1.0.0 production release.

---

## Phase 0 — Project infrastructure

**Goal:** Maintainable repo, CI/CD, versioning, portable packaging, updater design, minimal runnable shell.

### Deliverables

- Solution + Core / App / Updater / Tests
- README, ARCHITECTURE, ROADMAP, CHANGELOG, AGENTS
- SemVer via Directory.Build.props
- GitHub Actions CI and Releases workflows
- Staged update + SHA-256 + rollback implementation (CLI-tested)
- Portable zip package
- Smoke WinForms app (version + browser app-mode launch)

### Acceptance criteria

- [x] Repository builds with MSBuild on a Windows agent/dev machine without admin elevation for the build scripts themselves
- [x] Unit tests run via `scripts/test.ps1`
- [x] `scripts/package.ps1` produces a portable zip containing the EXEs and VERSION
- [x] Updater can verify, stage, apply, and rollback against a test install directory
- [x] No credentials embedded in source or binaries
- [x] Documentation records Win10 1809 constraints and unverified claims
- [x] Phase 1 features are not implemented yet (completed in 0.2.0)

---

## Phase 1 — Core overlay browser and window management

**Goal:** Dedicated floating browser window suitable for use beside simulator software.

### Planned work

- Always-on-top overlay host window
- Resizable / draggable chrome
- Persist position and size
- Multi-monitor aware placement
- Attach or orchestrate Chromium app window relative to host

### Acceptance criteria

- [x] Window stays above normal windows without forcing exclusive topmost over secure desktops
- [x] Position/size restore after restart
- [x] Works on primary and secondary displays at 1920×1080 (unit-tested clamp; bay projector pending)
- [x] Does not require admin
- [x] Manual test notes captured for aboutGOLF coexistence (pass/fail, not assumed) — see `docs/manual-tests/phase1-overlay.md` (bay: **Not tested**)

---

## Phase 2 — Persistent settings, tray, startup

**Goal:** Day-to-day operability without a visible settings burden.

### Planned work

- settings.json load/save
- System tray icon and menu
- Launch at Windows logon (per-user Startup, no GPO)
- Minimize to tray

### Acceptance criteria

- [x] Settings survive app updates (LocalAppData)
- [x] Tray can show/hide/exit
- [x] Startup registration works for the current user without elevation (HKCU Run)
- [x] Missing/corrupt settings fall back safely

---

## Phase 3 — Transparency, click-through, borderless, shortcuts (current)

**Goal:** Non-intrusive overlay while swinging / using sim UI.

### Planned work

- Adjustable opacity
- Click-through mode via Win32 extended styles
- Borderless viewing mode
- Global keyboard shortcuts (register/unregister cleanly)

### Acceptance criteria

- [x] Opacity adjustable and persisted
- [x] Click-through lets clicks reach windows beneath when enabled
- [x] Hotkeys do not require admin
- [x] Documented conflict guidance if sim captures the same keys — see `docs/manual-tests/phase3-overlay-modes.md`
- [x] No crash when toggling styles rapidly (idempotent helpers)

---

## Phase 4 — Browser enhancements and streaming

**Goal:** Useful browsing/streaming experience with session persistence.

### Planned work

- Bookmarks / saved sites
- Navigation controls appropriate for overlay use
- Persistent Chromium profile validation
- Streaming service smoke tests (document DRM limitations)

### Acceptance criteria

- [ ] Bookmarks persist across restarts and updates
- [ ] Session cookies persist in dedicated profile
- [ ] Documented matrix for major streaming sites (works / partial / fails)
- [ ] No dependency on modifying system browser defaults

---

## Phase 5 — Simulator detection and preferences

**Goal:** Behave politely around known simulator processes.

### Planned work

- Detect aboutGOLF, GSPro, TrackMan, E6 Connect process names
- Optional auto-show / auto-hide / per-sim window prefs
- Block update apply while sim is running (complete wiring from Phase 0 stubs)

### Acceptance criteria

- [ ] Detection list is configurable without recompile
- [ ] Update apply is refused while configured processes run
- [ ] Preferences isolated per simulator profile
- [ ] No hooks into simulator binaries

---

## Phase 6 — Compatibility, performance, production

**Goal:** Production release for the target bay hardware.

### Planned work

- Test on Windows 10 1809 / GTX 1660 Ti / aboutGOLF bay
- CPU/GPU/RAM profiling under typical overlay + sim load
- Update rollback drill on bay PC
- 1.0.0 release checklist

### Acceptance criteria

- [ ] Signed-off test report for the deployment PC profile
- [ ] Resource use within agreed budgets (documented)
- [ ] Update + rollback verified without interrupting a live round (apply only between sessions)
- [ ] CHANGELOG and version set to 1.0.0
- [ ] Explicit statement of supported vs unsupported configurations

---

## Out of scope (unless re-approved)

- Embedding credentials or tokens in the app
- Requiring Windows Update or admin for routine use
- Patching or injecting into simulator processes
- Claiming compatibility without bay testing

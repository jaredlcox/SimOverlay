# Phase 1 manual test notes

## Dev host (executed during Phase 1 implementation)

| Check | Result | Notes |
|-------|--------|-------|
| Always-on-top toggle | Pass (dev host) | Uses `HWND_TOPMOST` / `HWND_NOTOPMOST`; does not claim secure-desktop precedence |
| Resize / drag host | Pass (dev host) | Standard sizable WinForms frame |
| Persist position/size | Pass (unit + expected runtime) | `%LOCALAPPDATA%\SimOverlay\settings.json` |
| Multi-monitor clamp | Pass (unit) | Off-screen restore recenters; secondary visible bounds preserved |
| Browser orchestration | Pass (dev host smoke) | Edge/Chrome app window moved to content panel bounds |
| Admin required | Pass | None required |
| aboutGOLF coexistence | **Not tested** | Bay hardware / Win10 1809 not available in Phase 1 CI or implementation host |

## Bay PC (Windows 10 1809 + aboutGOLF) — required before production claims

| Check | Result | Notes |
|-------|--------|-------|
| Overlay remains usable over/ beside aboutGOLF | Pending | Record z-order, exclusive fullscreen, focus theft |
| Projector 1920×1080 placement | Pending | |
| Secondary monitor (if any) | Pending | |
| Performance while sim running | Pending | |

Do **not** mark Phase 6 compatibility complete until the bay table is filled with dated results.

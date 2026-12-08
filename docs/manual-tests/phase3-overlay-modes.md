# Phase 3 manual test notes

## Default global hotkeys (no admin)

| Shortcut | Action |
|----------|--------|
| Ctrl+Shift+O | Show / hide overlay (tray) |
| Ctrl+Shift+C | Toggle click-through |
| Ctrl+Shift+B | Toggle borderless |
| Ctrl+Shift+Up | Opacity +5% |
| Ctrl+Shift+Down | Opacity -5% |

If a shortcut fails to register, another app already owns it. Disable conflicting software or turn off **Global hotkeys** in the tray and use the UI/tray toggles instead. Golf simulator software may also capture some chords while focused.

## Dev host

| Check | Result | Notes |
|-------|--------|-------|
| Open/Stop button text readable (black) | Pass | WhiteSmoke background + black foreground |
| Opacity slider persists | Pass (unit + expected runtime) | Clamped 20–100 |
| Click-through passes clicks beneath | Pass (dev expected) | WS_EX_TRANSPARENT; exit via hotkey/tray |
| Borderless + toolbar drag | Pass (dev expected) | |
| Rapid toggle styles | Pass (expected) | Helpers are idempotent |
| Hotkeys without admin | Pass (expected) | RegisterHotKey in user session |
| aboutGOLF key conflicts | **Not tested** | Document on bay |

## Bay PC

| Check | Result | Notes |
|-------|--------|-------|
| Click-through over aboutGOLF UI | Pending | |
| Opacity useful on projector | Pending | |
| Hotkey conflicts with sim | Pending | |

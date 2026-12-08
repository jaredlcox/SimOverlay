# Phase 2 manual test notes

## Dev host

| Check | Result | Notes |
|-------|--------|-------|
| settings.json survives restart | Pass (dev) | Includes tray/startup flags under LocalAppData |
| Corrupt/missing settings fallback | Pass (unit) | Defaults restored |
| Tray Show / Hide | Pass (dev expected) | Context menu + double-click restore |
| Tray Exit | Pass (dev expected) | Bypasses close-to-tray |
| Minimize to tray | Pass (dev expected) | Default enabled |
| Close to tray | Pass (dev expected) | Default enabled; X hides instead of exit |
| Start with Windows | Pass (unit store) | HKCU `...\Run` value `SimOverlay`; no elevation |
| Admin required | Pass | None |

## Bay PC

| Check | Result | Notes |
|-------|--------|-------|
| Tray usable while aboutGOLF focused | Pending | |
| Startup at logon on Win10 1809 | Pending | Confirm HKCU Run allowed by local policy |
| Settings preserved across portable update | Pending | |

# FEATURE-8891-PHASE03 — Shell window and status bar

## Summary

The window is the control library's `ShellWindow`. It draws its own title bar, with the app's icon and the title that
follows the open profile. The status line is a `ShellStatusBar`. The hosts of the dialogs, the build overlay and the
notifications are the shell's, so the window no longer places any. The corners have a radius of 6.

## Files/modules touched

- Modified: `Views/MainWindow.axaml(.cs)`, `App.axaml.cs`, `Services/UnhandledErrorDialogService.cs`
- Modified tests: `Views/MainWindowTests.cs`, `Services/UnhandledErrorDialogServiceTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-8891.md`
- Created: `docs/done/FEATURE-8891-PHASE03.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- The status line is smaller than before: 12 px text in a bar of 26 px, which is the shell's own look.
- The rounded corners and the shadow exist on X11 only, and a headless window has neither.
- *Corrected in PHASE06:* this phase also added the 80 to the window's size, which made the window too large on Linux.
  A real X server showed that `Width` and `Height` leave the shadow out, and that the smallest size counts it.
- **Documentation sweep:** nothing outside the guide and the README, which PHASE06 rewrites for the whole window.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The window's size | 1200×844 and at least 900×644, which is 44 more in height | The title bar is now inside the window's size. The page, and the quick start over it, keep the room they had |
| The shadow on Linux | 80 more each way, for the smallest size | The window manager counts it there |
| The title bar's icon | `Assets/logo.png` at 20 px, scaled with high quality | It is the same artwork as the window's icon, and there is no smaller one to take |

## Build/test evidence

Against the baseline in `FEATURE-8891-PHASE01.md`:

- Build: **0 warnings, 0 errors**. Library suite: 141, 0 failed, 1 skipped.
- Desktop suite: **316**, 0 failed. New: the title bar, the status bar, no menu bar and no right panel, what the hosts
  cover, the corners. The tests of the unhandled-error dialog run on the shell's hosts, the build overlay's wait included.
- The real app, drawn by Skia: the window in both themes, the quick start in full, and a notification.

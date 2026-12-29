# CODE-REVIEW-3407 — [High] Log to a per-user folder

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding LOG-01, severity High)
**Branch:** `review/code-review-3407-per-user-log` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The app's log lands where a standard user can write, whether the app runs from Program Files, from `~/.local/share` or from a build folder, and it cannot grow without bound.

## Context & constraints

Finding `LOG-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`NLog.config`'s file target moves from `${basedir}` to `${specialfolder:folder=LocalApplicationData}/Enigma.Msi/logs/`, i.e. `%LOCALAPPDATA%\Enigma.Msi\logs` on Windows and `~/.local/share/Enigma.Msi/logs` on Linux (not the install folder `enigma-msi`, which an uninstall deletes). The file name stays `Enigma.Msi.Desktop.log`, stated literally so that a host process name cannot change it.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Folder | LocalApplicationData/Enigma.Msi/logs | per user, writable, not roamed | roaming AppData; the temp folder, which is cleaned |
| Bound | archive above 5 MB, keep 5 archives | 30 MB worst case, plenty at `Info` | daily archives, which bound nothing |
| Old log files beside the executable | left alone | not ours to delete at startup | migrating them |

## Steps

1. Change the target and add `archiveAboveSize` / `maxArchiveFiles`.
2. Correct `docs/guides/desktop-app.md`; add the unreleased section to `RELEASENOTES.md`.
3. Test: load the shipped `NLog.config` and assert the rendered path and the bounds.

## Acceptance criteria

- [ ] The rendered log path is under the user's local application data, not the base directory.
- [ ] The target has a size limit and an archive limit.
- [ ] The guide names the new location.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Log levels (LOG-02) and new log lines (LOG-03).

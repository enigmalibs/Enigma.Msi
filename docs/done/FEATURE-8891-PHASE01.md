# FEATURE-8891-PHASE01 — Enigma.Avalonia.Desktop 1.6.0

## Summary

Enigma.Avalonia.Desktop 1.4.0 → **1.6.0**. No code changed. The editors have the library's new look: the tone of the
window, a visible frame, semi-bold titles, and the unit on a band of its own. The text of a field no longer runs
under the button inside it, which *Product ID* and *Upgrade code* did.

## Files/modules touched

- Modified: `Directory.Packages.props`, `CLAUDE.md`, `docs/roadmap.md`, `docs/plan/FEATURE-8891.md`
- Created: `docs/done/FEATURE-8891-PHASE01.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Found on the way, both there before this run and left alone:**
  - *Comments* does not scroll. The field is 80 px high, and the library's `MultiLineTextEditor` gives its frame
    any height the text asks for: with 13 lines the frame is 233 px, its end is cut off and the caret with it.
    Enigma.GitClient bounds the frame itself (`PART_Border`).
  - The editors have no right-click menu with cut, copy and paste. The library's theme sets none.
    Enigma.GitClient and Enigma.HardCopy give them FluentTheme's.
- **Documentation sweep:** the version of the coupled set in CLAUDE.md.

## Decisions taken at build time

None.

## Build/test evidence

**The run's baseline**, on the run branch at `e8d5a52`:

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- Library suite: 141, 0 failed, 1 skipped (Windows only). Desktop suite: 309, 0 failed.
- The `net472` worker suite cannot start on Linux. Nothing in this run touches the worker, the library or their
  packages, so it was not run on .NET 10 either.

This phase:

- Build: **0 warnings, 0 errors**. Library suite: 141, 0 failed, 1 skipped. Desktop suite: 309, 0 failed.
- The real app, headless and drawn by Skia, before and after the update: the quick start, and the window in both
  themes. The editors and the titles are what differs.
- *Corrected in PHASE02:* this record first listed *Validate* too. That picture showed no check, because the tool's
  click ran no command. *Validate* was looked at in PHASE02, in both themes, and is fine.

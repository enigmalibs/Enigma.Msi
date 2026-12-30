# CODE-REVIEW-8612 — [Low] Theme the error dialog icon

## Summary

Finding `XAML-02`. The unexpected-error dialog's icon is bound to `EnigmaWarningBrush` while the dialog is
open, and the binding goes when it closes.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-8612.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorDialogService.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/QuickStartDialogServiceTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-8612.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/DialogHost.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/UnhandledErrorDialogServiceTests.cs`

## Deviations & follow-ups

- The tests also cover what `CODE-REVIEW-20AF` left out: the dialog waits for the build overlay to close.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| A shared `DialogHost.Click` test helper | extracted from the quick-start tests | two suites click the same dialog | a copy |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 277/277 (3 new, over the real window
and `ContentDialog`), the others unchanged. Without the disposal, `TheIconColour_IsNotLeftForTheNextDialog`
fails.

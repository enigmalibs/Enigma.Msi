# CODE-REVIEW-3185 — [Low] Cache the package validity

## Summary

Finding `PERF-04`. `IsPackageValid` is stored: the in-memory rules run once per change of the package,
reading the value costs nothing, and the view and Build are told only when it flips. Build is still gated as
you type.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-3185.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-3185.md`

## Deviations & follow-ups

- `RELEASENOTES.md` also gains the line that `CODE-REVIEW-1675` left out, on the *Copy details* button.

## Decisions taken at build time

None beyond the plan's.

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library 141 total, 0 failed, 1 skipped; desktop
304/304 (2 new); the worker suite only its 16 baseline failures. Validating on each read, or notifying
without a flip, fails the matching new test. The real `App`, run on the headless platform, opened its window
and the quick start and exited with code 0.

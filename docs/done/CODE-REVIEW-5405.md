# CODE-REVIEW-5405 — [Medium] One MSI file-name rule

## Summary

Finding `SOLID-02`. `MsiFileNameRules`, a public static class of the library, states what Windows refuses in
a file name and checks the `.msi` extension. The validator, `QuickStartViewModel.MsiFilenameError` and the
name derivation all call it, so Linux now refuses `sub\Widget` and `a:b` as Windows does.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/guides/validation.md`
  - `docs/plan/CODE-REVIEW-5405.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/QuickStartViewModel.cs`
  - `src/Enigma.Msi/Validation/MsiPackageValidator.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/QuickStartViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-5405.md`
  - `src/Enigma.Msi/Validation/MsiFileNameRules.cs`
  - `tests/Enigma.Msi.UnitTests/Validation/MsiFileNameRulesTests.cs`

## Deviations & follow-ups

- `MsiFilename_MustNotBeAPath` passes on Linux, which completes `CODE-REVIEW-A400`: the library suite has no
  failure left there.
- One new test compares the set with `Path.GetInvalidFileNameChars()` and is skipped off Windows, the only
  system that can answer it. It is owed a Windows run.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Rule shape | a per-character predicate beside the two name checks | the name derivation filters character by character | exposing a `char[]` |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library suite 136 passed, 1 skipped, 0 failed (20 new
cases); desktop suite 249/249; worker on CoreCLR unchanged.

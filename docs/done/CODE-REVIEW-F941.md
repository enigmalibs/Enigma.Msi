# CODE-REVIEW-F941 — [Medium] Bound the safety net's memory

## Summary

Finding `PERF-03`. A batch keeps its first 20 errors and counts the others: the dialog's "N more errors"
stays exact and the details end with how many they leave out. A closed error is forgotten at the first close
after its repeat window.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-F941.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorBatch.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorPolicy.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/UnhandledErrorPolicyTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-F941.md`

## Deviations & follow-ups

- `UnhandledErrorPolicy.RememberedCount` is new and public so that a test can prove the bound; the project
  has no `InternalsVisibleTo`.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| An error past the first 20, seen again after the close | shown | the reader never saw it | suppressing what was only counted |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 272/272 (2 new), the others unchanged.
Without the cap the storm test fails, and without the pruning the repeat-window test does.

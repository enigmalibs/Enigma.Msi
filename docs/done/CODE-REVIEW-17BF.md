# CODE-REVIEW-17BF — [Low] Readable file-failure messages

## Summary

Finding `EXC-05`. The dialog for a profile that cannot be opened or saved shows the path and one sentence
for the kind of failure: not there, access denied, not a valid profile, or not readable or writable. The
exception stays in the log.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-17BF.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-17BF.md`

## Deviations & follow-ups

- None.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| A malformed profile | the sentence points at the log file | someone who edits profiles by hand needs the position, and it is there | showing the parser's text after all |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 287/287 (5 new cases, one per kind,
each asserting that the raw text is absent), the others unchanged.

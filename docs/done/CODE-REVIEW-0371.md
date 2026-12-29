# CODE-REVIEW-0371 — [High] Open rejects a null section

## Summary

Finding `EXC-01`. Open now checks that every section of the profile is there before it touches the form. A
`null` `install`, `output`, `shortcuts`, shortcut entry or dialog list is refused through the existing
"Could not open the profile" dialog, and the form, the open path and the problems pane keep what they had.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-0371.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-0371.md`

## Deviations & follow-ups

- A `null` text value still opens as a blank field, like a missing one: that is an incomplete package, not a
  broken profile.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Exception type | `JsonException` | Open already handles it, and the document really does not have the expected shape | a new exception type |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 232/232 (7 new); library 116/117;
worker on CoreCLR unchanged (65 of 81). With the check removed, the six null-section cases fail.

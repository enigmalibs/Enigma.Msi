# CODE-REVIEW-3845 — [Low] CancellationToken on async seams

## Summary

Finding `ASYNC-03`. The five pickers and `IBuildProgressService.ShowAsync` take a cancellation token,
checked before anything opens, and the build passes its own to the progress card. `CLAUDE.md` records the
seams that take none and why.

## Files/modules touched

- Modified:
  - `CLAUDE.md`
  - `docs/plan/CODE-REVIEW-3845.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/BuildCoordinator.cs`
  - `src/Enigma.Msi.Desktop/Services/BuildProgressService.cs`
  - `src/Enigma.Msi.Desktop/Services/IBuildProgressService.cs`
  - `src/Enigma.Msi.Desktop/Services/IPathPickerService.cs`
  - `src/Enigma.Msi.Desktop/Services/PathPickerService.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/BuildCoordinatorTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/PackageEditorViewModelTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/QuickStartViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-3845.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/BuildProgressServiceTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/PathPickerServiceTests.cs`

## Deviations & follow-ups

- **`IBuildProgressService.HideAsync` takes no token**, where the plan had one that it would ignore: a
  parameter that does nothing promises something false. It is in the recorded exception.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The commands behind the pickers | they pass no token | nothing in the window cancels a picker | a shutdown token through the ViewModels |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 290/290 (3 new), the others unchanged.
The existing tests now match any token, the `DidNotReceive` one included, which would otherwise have passed
without looking.

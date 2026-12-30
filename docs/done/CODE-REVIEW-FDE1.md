# CODE-REVIEW-FDE1 — [Medium] Split MainWindowViewModel

## Summary

Finding `SOLID-01`. `MainWindowViewModel` goes from 518 lines and eleven constructor parameters to 389 and
seven. It keeps the commands and the state. `ProfileStore` reads, checks and writes profiles;
`BuildCoordinator` runs the pre-flight check, the progress card, the build and the append-only log, and
returns a `BuildOutcome`; `MainWindowDialogs` holds the dialogs and the notification bar.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-FDE1.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ServiceCollectionExtensions.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-FDE1.md`
  - `src/Enigma.Msi.Desktop/Services/BuildCoordinator.cs`
  - `src/Enigma.Msi.Desktop/Services/BuildOutcome.cs`
  - `src/Enigma.Msi.Desktop/Services/BuildOutcomeKind.cs`
  - `src/Enigma.Msi.Desktop/Services/IBuildCoordinator.cs`
  - `src/Enigma.Msi.Desktop/Services/IMainWindowDialogs.cs`
  - `src/Enigma.Msi.Desktop/Services/IProfileStore.cs`
  - `src/Enigma.Msi.Desktop/Services/MainWindowDialogs.cs`
  - `src/Enigma.Msi.Desktop/Services/ProfileStore.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/BuildCoordinatorTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/MainWindowDialogsTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/ProfileStoreTests.cs`

## Deviations & follow-ups

- The status line reads "Building…" from the moment Build is pressed, including during the short pre-flight
  check.
- The roadmap row of `BUG-FF66`, committed as `IN PROGRESS` by mistake, is set to `DONE` here.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Overlay and log tests | moved to `BuildCoordinatorTests`; the hide-before-report order stays with the window | the order spans both classes | duplicating them |
| Window tests | real store and coordinator over the fake build service | they keep testing what the user sees | substituting both and asserting calls |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 247/247 (three new test classes);
library 116/117; worker on CoreCLR unchanged.

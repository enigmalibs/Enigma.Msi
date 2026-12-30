# CODE-REVIEW-384A — [Low] Explicit MVVM properties

## Summary

Finding `MVVM-01`. The six ViewModels declare their properties and commands explicitly, with `field` and
`SetProperty`, and get-only commands set in the constructor. No generator attribute is left, so none of the
classes is `partial`. The views did not change.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-384A.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/DialogSequenceViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/PackageEditorViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/QuickStartViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/ShortcutViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/UiSettingsViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/DialogSequenceViewModelTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/QuickStartViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-384A.md`

## Deviations & follow-ups

- The command properties are now typed `RelayCommand` / `AsyncRelayCommand`, where the generator used the
  interfaces: the house rule. No caller noticed.
- `AppName` and `Version` of the quick start now notify before the MSI file name is derived again, where the
  generated code derived it first. The end state is the same.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to convert | a script, then a read of every file | 52 attributes by hand invite one missed notification | by hand |
| What to test | that each state tells everything that depends on it | a dropped notification is the one mistake a conversion makes silently | relying on the existing suite alone |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 302/302 (11 new), the others unchanged.
Removing the notification of `SaveAsCommand` or of `MoveDownCommand` fails its new test.

# CODE-REVIEW-1A40 — [Low] Drop ConfigureAwait(true)

## Summary

Finding `ASYNC-02`. The app no longer writes `.ConfigureAwait(true)`: 28 calls removed, no behaviour
changed.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-1A40.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/AboutDialogService.cs`
  - `src/Enigma.Msi.Desktop/Services/PathPickerService.cs`
  - `src/Enigma.Msi.Desktop/Services/QuickStartDialogService.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorDialogService.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorReporter.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/PackageEditorViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/QuickStartViewModel.cs`
  - `src/Enigma.Msi.Desktop/Views/UnhandledErrorCard.axaml.cs`
- Created:
  - `docs/done/CODE-REVIEW-1A40.md`

## Deviations & follow-ups

- None.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Record as policy or remove | remove, as planned | it states the default | a note in `CLAUDE.md` |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; every suite unchanged and green. `ConfigureAwait` no
longer occurs under `src/Enigma.Msi.Desktop`; the library is untouched.

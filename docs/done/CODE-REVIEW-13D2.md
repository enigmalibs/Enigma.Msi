# CODE-REVIEW-13D2 — [Low] ThrowIfNull guard clauses

## Summary

Finding `EXC-04`. The fourteen hand-written blocks in the app are `ArgumentNullException.ThrowIfNull(x)`.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-13D2.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/BuildProgressService.cs`
  - `src/Enigma.Msi.Desktop/Services/UiDispatcher.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorDialogService.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorPolicy.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorReporter.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledExceptionHooks.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/DialogSequenceViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/PackageEditorViewModel.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/ShortcutViewModel.cs`
- Created:
  - `docs/done/CODE-REVIEW-13D2.md`

## Deviations & follow-ups

- None.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Constructor assignments | unchanged, as planned | `?? throw` assigns and checks in one expression | converting them too |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; every suite unchanged and green. The parameter names
are the same expressions, and the existing tests that assert them pass.

# CODE-REVIEW-DC81 — [Medium] Async profile file I/O

## Summary

Finding `PERF-01`. `IProfileStore` is `LoadAsync` / `SaveAsync` with a cancellation token, over the
asynchronous `File` calls, so opening or saving on a slow disk no longer blocks the window.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-DC81.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Services/IProfileStore.cs`
  - `src/Enigma.Msi.Desktop/Services/ProfileStore.cs`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/ProfileStoreTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-DC81.md`

## Deviations & follow-ups

- The plan rejected a busy flag because `AsyncRelayCommand` refuses a second run of the *same* command. That
  leaves the others: a New during a slow save would put an empty package under the saved profile's path.
  `IsFileBusy` disables New, Open, Save, Save as and Quick start until the file operation ends.
- Editing the form while a profile loads is still possible; what was typed is replaced by the profile, as it
  was before.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The two commands and the token | they pass none | nothing in the window cancels a file operation | a Cancel affordance for file I/O |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 267/267 (3 new), the others unchanged.
With `CanReplacePackage` always true, the slow-open and the slow-save tests fail.

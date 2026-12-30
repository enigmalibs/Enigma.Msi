# CODE-REVIEW-5C00 — [High] Commands do not await the InfoBar

## Summary

Finding `ASYNC-01`. The commands start the InfoBar and no longer wait for the user to close it. `BuildAsync`
now takes the overlay down, resets `IsBuilding` and disposes the cancellation source, and only then shows
the outcome, on every path. Build and Validate are available again as soon as the message appears.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-5C00.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-5C00.md`

## Deviations & follow-ups

- `ValidateCommand` is now a synchronous `RelayCommand`: once it no longer awaits the bar, nothing in it is
  asynchronous.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How to report after the `finally` | the build body returns the notification to show | one place hides, resets and reports, instead of one per path | reporting from inside the `try` without awaiting |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 234/234 (2 new, with an InfoBar task
that never completes); library 116/117; worker on CoreCLR unchanged. With the await put back,
`Build_IsAvailableAgainWhileItsNotificationIsOpen` fails.

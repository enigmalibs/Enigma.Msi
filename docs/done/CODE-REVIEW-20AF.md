# CODE-REVIEW-20AF — [Medium] Test failure paths and dialogs

## Summary

Finding `TEST-02`. What the earlier items did not cover is tested: a save that fails, the worker's exit
codes through the built executable, and headless tests over the real markup of `MainWindow`,
`QuickStartCard` and `BuildProgressCard`. The quick-start dialog runs over the control library's real
`ContentDialog`: Apply is gated on the answers, and the gate is gone once the dialog has closed.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-20AF.md`
  - `docs/roadmap.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
  - `tests/Enigma.Msi.Worker.UnitTests/Enigma.Msi.Worker.UnitTests.csproj`
- Created:
  - `docs/done/CODE-REVIEW-20AF.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/QuickStartDialogServiceTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/BuildProgressCardTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/MainWindowTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/QuickStartCardTests.cs`
  - `tests/Enigma.Msi.Worker.UnitTests/WorkerExitCodeTests.cs`

## Deviations & follow-ups

- Null sections, an open notification and a throwing build service were covered by `CODE-REVIEW-0371`,
  `CODE-REVIEW-5C00` and `CODE-REVIEW-EF02`.
- Exit code 0 is not tested: it takes a real MSI build with the WiX CLI, which stays a manual step.
- **Owed on Windows:** the nine new `WorkerExitCodeTests` run as they are only there. Here they passed from
  a scratch copy, with the `.exe` replaced by a wrapper that runs the same assembly on CoreCLR.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| No production change | none of the new tests found a defect | the item is tests only | — |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library suite 138 passed, 1 skipped; desktop suite
261/261 (10 new); worker suite on CoreCLR 74 of 90 (9 new, all passing; the 16 failures are the baseline's).
With the disposal of the Apply gate removed, `TheGate_IsGoneOnceTheDialogHasClosed` fails.

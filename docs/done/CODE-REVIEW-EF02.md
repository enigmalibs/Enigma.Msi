# CODE-REVIEW-EF02 — [Medium] Build I/O failures are results

## Summary

Finding `EXC-02`. `MsiBuildService.BuildAsync` returns a failed result, naming the path, when its temporary
folder cannot be written and when the system refuses to start the worker. The app logs and shows both like
any failed build. What still throws is a defect: it goes to the safety net, and the window is ready for
another build with "The build failed." in its status line.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/guides/building.md`
  - `docs/plan/CODE-REVIEW-EF02.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ViewModels/MainWindowViewModel.cs`
  - `src/Enigma.Msi/Build/IMsiBuildService.cs`
  - `src/Enigma.Msi/Build/MsiBuildService.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/FakeBuildService.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/BuildCoordinatorTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/ViewModels/MainWindowViewModelTests.cs`
  - `tests/Enigma.Msi.UnitTests/Build/MsiBuildServiceTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-EF02.md`
  - `tests/Enigma.Msi.UnitTests/Build/TemporaryFolderCollection.cs`
  - `tests/Enigma.Msi.UnitTests/Build/UnwritableTemporaryFolderTests.cs`

## Deviations & follow-ups

None.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Test for the unwritable folder | redirects `TMPDIR`/`TMP` to a path under a plain file, in a collection that never runs in parallel | fails on every OS and for every user, root included | removing permissions from a folder |
| `RunWorkerAsync`'s return | the build result itself | a start failure and a worker's result reach the caller the same way | an exit code plus an error |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library suite 138 passed, 1 skipped (2 new); desktop
suite 251/251 (2 new, with a build service that throws); worker on CoreCLR unchanged.

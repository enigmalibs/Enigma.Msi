# CODE-REVIEW-D477 — [Low] Refresh stale packaging text

## Summary

Finding `STYLE-02`. The missing-worker message names what deploys the worker,
`build/CopyWorkerOutput.targets`, instead of a NuGet package that does not exist. The four comments of the
finding and a fifth in the app's project file describe the present state.

## Files/modules touched

- Modified:
  - `Directory.Packages.props`
  - `docs/plan/CODE-REVIEW-D477.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Enigma.Msi.Desktop.csproj`
  - `src/Enigma.Msi.Worker/Enigma.Msi.Worker.csproj`
  - `src/Enigma.Msi/Build/MsiBuildService.cs`
  - `tests/Enigma.Msi.UnitTests/Build/MsiPrerequisiteTests.cs`
  - `tests/Enigma.Msi.UnitTests/Build/StubWorker.cs`
  - `tests/Enigma.Msi.UnitTests/Enigma.Msi.UnitTests.csproj`
- Created:
  - `docs/done/CODE-REVIEW-D477.md`

## Deviations & follow-ups

None.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The fifth comment | the "PHASE04's copy target" one in `Enigma.Msi.Desktop.csproj` | the same leftover, which the plan includes | the listed five places only |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library suite 141 total, 0 failed, 1 skipped (1 new,
on the message), the others unchanged. `PackEnigmaMsiWorkerPayload` and "package copies it" now occur only
in `docs/` and in the history part of `CLAUDE.md`.

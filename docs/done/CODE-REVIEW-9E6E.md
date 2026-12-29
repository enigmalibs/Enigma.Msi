# CODE-REVIEW-9E6E — [Low] Share the file-access filter

## Summary

Finding `SOLID-03`. The filter for file failures is one internal source file, `FileAccessFailure`, compiled
into the library and linked into the worker. `MsiBuildService` takes an optional `IMsiPackageValidator`, and
the app passes the one it registers.

## Files/modules touched

- Modified:
  - `docs/guides/building.md`
  - `docs/plan/CODE-REVIEW-9E6E.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/ServiceCollectionExtensions.cs`
  - `src/Enigma.Msi.Worker/Enigma.Msi.Worker.csproj`
  - `src/Enigma.Msi.Worker/Program.cs`
  - `src/Enigma.Msi/Build/MsiBuildService.cs`
  - `tests/Enigma.Msi.UnitTests/Build/MsiBuildServiceTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-9E6E.md`
  - `src/Enigma.Msi/Build/FileAccessFailure.cs`
  - `tests/Enigma.Msi.UnitTests/Build/RefusingValidator.cs`

## Deviations & follow-ups

- The worker still creates its own validator: it is an entry point of its own, and the library cannot reach
  into its process.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The filter's content | unchanged | the finding is the duplication | dropping `ArgumentException` |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings, the net472 worker included; library suite 139 passed,
1 skipped (1 new); desktop suite 272/272; worker suite unchanged. With the parameter ignored, the
injected-validator test fails.

# CODE-REVIEW-9875 — [Medium] Coverage package for MTP v2

## Summary

Finding `TEST-03`. `Microsoft.Testing.Extensions.CodeCoverage` 18.12.0 replaces `coverlet.collector` in the
central versions and in the library and desktop suites. `CLAUDE.md` names the package and gives the command.

## Files/modules touched

- Modified:
  - `CLAUDE.md`
  - `Directory.Packages.props`
  - `docs/plan/CODE-REVIEW-9875.md`
  - `docs/roadmap.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/Enigma.Msi.Desktop.UnitTests.csproj`
  - `tests/Enigma.Msi.UnitTests/Enigma.Msi.UnitTests.csproj`
  - `tests/Enigma.Msi.Worker.UnitTests/Enigma.Msi.Worker.UnitTests.csproj`
- Created:
  - `docs/done/CODE-REVIEW-9875.md`

## Deviations & follow-ups

- `RELEASENOTES.md`'s 1.7.0 section still names `coverlet.collector`: released sections are not rewritten.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Version | 18.12.0 | built for Microsoft.Testing.Platform 2.5, which xunit.v3 4.0.2 brings | an older line for MTP 2.4 |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; every suite as in `docs/done/CODE-REVIEW-20AF.md`.
`dotnet test --project … -- --coverage` wrote a Cobertura report for both suites. Line coverage is 95.6% of
`Enigma.Msi` from its own suite, and 80.5% of `Enigma.Msi.Desktop` from the desktop suite. That second report
also counts `Enigma.Avalonia.Desktop`, which ships its symbols.

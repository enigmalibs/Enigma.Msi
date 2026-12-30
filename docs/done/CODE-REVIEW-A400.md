# CODE-REVIEW-A400 — [Medium] Library suite runs off Windows

## Summary

Finding `TEST-01`. Fifteen of the sixteen failing library tests now run on Linux, against a real child
process. The stub's file name is resolved per OS. The WiX CLI that fails is a copy of the stub with a
`fail` directive beside it, instead of `where.exe`. The "hanging" wait races the build, so a build that
returns early fails the test at once with its own reasons.

## Files/modules touched

- Modified: `tests/Enigma.Msi.StubWorker/Program.cs`, `tests/Enigma.Msi.UnitTests/Build/StubWorker.cs`,
  `tests/Enigma.Msi.UnitTests/Build/MsiPrerequisiteTests.cs`,
  `tests/Enigma.Msi.UnitTests/Build/MsiBuildServiceTests.cs`, `docs/roadmap.md`,
  `docs/plan/CODE-REVIEW-A400.md`
- Created: `docs/done/CODE-REVIEW-A400.md`

## Deviations & follow-ups

- Built ahead of its roadmap order: its two 60-second waits were in every other item's check.
- The sixteenth test, `MsiPackageValidatorTests.MsiFilename_MustNotBeAPath`, still fails on Linux. It is a
  product defect, not a test problem, and `CODE-REVIEW-5405` (`SOLID-02`) fixes it. The criterion "no
  failure on Linux" is met once that item lands.
- Nothing needed `Assert.SkipUnless`: no library test is Windows-only.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How the stub learns to fail `--version` | a directive file beside a copy of the executable | the same mechanism as the build directives, with no global state | an environment variable; `/bin/false` per OS |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings. Library suite 116 of 117 (was 101), in one second
instead of two minutes; desktop suite 225/225; worker suite on CoreCLR unchanged (65 of 81).

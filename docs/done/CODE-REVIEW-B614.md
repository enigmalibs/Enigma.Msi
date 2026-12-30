# CODE-REVIEW-B614 — [Low] Worker defects exit with 2

## Summary

Finding `EXC-03`. The runner's broad catch covers `BuildMsi()` alone and writes the whole exception to
stderr, which is the build log. An exception from the translation is a defect: it reaches `Program`'s
handler and exits 2.

## Files/modules touched

- Modified:
  - `docs/guides/worker-cli.md`
  - `docs/plan/CODE-REVIEW-B614.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Worker/MsiBuildRunner.cs`
  - `tests/Enigma.Msi.Worker.UnitTests/MsiBuildRunnerTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-B614.md`

## Deviations & follow-ups

- The plan said that no result file is written for exit code 2; one is, and it already carries the
  exception. Unchanged.
- **Owed on Windows:** a real build, to see the net472 worker succeed through the new seam.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Testing without WixSharp | an overload of `Run` that takes the translation step and the error writer | both branches run on any machine | reflection over a real `ManagedProject` |
| The vendored worker | untouched, as planned | a released binary | rebuilding it |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings, the net472 worker included; worker suite on CoreCLR
77 of 93 (3 new, all passing; the 16 failures are the baseline's); the others unchanged. A valid profile
given to the real worker here, where the translation cannot load `System.Windows.Forms`, printed the stack
and exited 2; before, that was exit 1.

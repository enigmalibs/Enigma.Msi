# CODE-REVIEW-221E — [Low] Log fatal errors as Critical

## Summary

Finding `LOG-02`. An exception that ends the process is logged at `Critical`, the others at `Error`. Before
the safety net exists, an exception past the 32 kept ones, or one that ends the process, goes to the log
file through NLog with its stack.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-221E.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Program.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledErrorReporter.cs`
  - `src/Enigma.Msi.Desktop/Services/UnhandledExceptionHooks.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/UnhandledErrorReporterTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/UnhandledExceptionHooksTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-221E.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/InMemoryLog.cs`

## Deviations & follow-ups

- **`Program.Main` no longer catches and logs.** What escapes it reaches the same `AppDomain` hook, which
  now writes it, so the catch would have logged every crash twice.
- Not in the plan: an early `AppDomain` exception is written at once instead of only being queued. The
  process ends before anything could read the queue.
- The desktop suite runs with an in-memory NLog configuration (`InMemoryLog`, an assembly fixture). The
  shipped `NLog.config` lies beside the tests, and the overflow test would have written to the user's real
  log.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| `Trace` for the early exceptions | kept beside the log | a debugger shows it at once | dropping it |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 281/281 (4 new cases), the others
unchanged. With the direct write removed, both new hook tests fail. The real executable, started without a
display, wrote one `FATAL` line with the full stack to a redirected data folder.

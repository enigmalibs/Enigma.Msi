# CODE-REVIEW-C893 — [Low] Await process exit in tests

## Summary

Finding `TEST-04`. `StubWorker.AssertExitedAsync` awaits the process's exit under a 30-second limit instead
of polling against the wall clock. A process that outlives the limit is an assertion failure that names it;
a cancelled run stays a cancellation.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-C893.md`
  - `docs/roadmap.md`
  - `tests/Enigma.Msi.UnitTests/Build/StubWorker.cs`
- Created:
  - `docs/done/CODE-REVIEW-C893.md`

## Deviations & follow-ups

None.

## Decisions taken at build time

None beyond the plan's.

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; library suite 140 total, 0 failed, 1 skipped, the
others unchanged. The helper was run on its own with a 3-second limit: it fails on a live process with its
message, returns 510 ms after the start for one killed at 500 ms, and passes for one already gone.

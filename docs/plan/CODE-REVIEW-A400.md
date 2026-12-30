# CODE-REVIEW-A400 — [Medium] Library suite runs off Windows

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding TEST-01, severity Medium)
**Branch:** `review/code-review-a400-library-suite-linux` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

`dotnet test` is green on Linux for the library suite, with the build client exercised against a real child process there too.

## Context & constraints

Finding `TEST-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The stub's file name is resolved per OS, `where.exe` is replaced by a stub directive that exits non-zero, and the "hanging" wait races the build task so that an early return fails at once. A test that truly needs Windows is skipped with a reason.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Skip the cluster or run it? | run it | process start, stream pumping and tree-kill are platform behaviour the library targets | `SkipUnless(IsWindows)` on all sixteen |
| The worker suite on Linux | unchanged | net472 has no runtime here; a different problem | retargeting it |

## Steps

1. Fix `StubWorker`, the prerequisite tests and the cancellation tests.
2. Skip only what remains Windows-only.

## Acceptance criteria

- [ ] The library suite passes on Linux with no failure.
- [ ] No cancellation test can wait 60 s for a build that already returned.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Polling for process exit (TEST-04).

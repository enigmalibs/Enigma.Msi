# CODE-REVIEW-C893 — [Low] Await process exit in tests

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding TEST-04, severity Low)
**Branch:** `review/code-review-c893-await-process-exit` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The cancellation tests wait for the process's own exit signal.

## Context & constraints

Finding `TEST-04` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`AssertExitedAsync` uses `Process.GetProcessById(id).WaitForExitAsync(token)` under a linked 30-second token; `ArgumentException` means it has already exited.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| On timeout | an assertion failure naming the process | a bare cancellation would read as an aborted run | letting the exception escape |

## Steps

1. Rewrite the helper.

## Acceptance criteria

- [ ] No `Task.Delay` and no wall-clock comparison remain in it.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Other waits, which already use signals.

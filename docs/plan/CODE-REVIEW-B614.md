# CODE-REVIEW-B614 — [Low] Worker defects exit with 2

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding EXC-03, severity Low)
**Branch:** `review/code-review-b614-worker-defect-exit` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

A defect in the worker's own translation is distinguishable from a failed build, and an unexpected exception keeps its stack.

## Context & constraints

Finding `EXC-03` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`MsiBuildRunner` keeps its broad catch around `BuildMsi()` alone. `MsiProjectFactory.Create` moves out of it, so a defect there reaches `Program`'s handler and exits 2. The catch writes `ex.ToString()` to stderr, which the library streams into the build log, and still returns the chain of messages.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The result file for exit code 2 | unchanged: none is written | the library already explains a missing result by its exit code | a failed result file |
| The vendored 1.7.0 worker | untouched | it is a released binary; the next release decides | rebuilding it |

## Steps

1. Narrow the catch, write the stack.
2. Worker test for the stderr text and for a translation defect escaping the runner.

## Acceptance criteria

- [ ] An exception from `Create` is not turned into a failed build.
- [ ] A failed `BuildMsi()` leaves its stack in the build log.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The documented meaning of the three codes.

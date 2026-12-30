# CODE-REVIEW-1675 — [Low] Observe the abandoned tasks

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding ASYNC-04, severity Low)
**Branch:** `review/code-review-1675-observe-tasks` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

No task in the Copy button or in the WiX probe can fault unobserved.

## Context & constraints

Finding `ASYNC-04` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The Copy handler delegates to a private `Task` method that catches the clipboard failure and says so on the button. On its timeout path the probe kills the process, then awaits both read tasks and swallows their I/O failures.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Feedback when the copy fails | the button says so | the dialog reporting errors must not raise another | a log line only |
| Awaiting the reads after the kill | bounded by a short timeout | a grandchild can keep the pipe open | an unbounded await |

## Steps

1. Change both places.
2. Tests: a throwing clipboard does not escape; a hanging `wix` leaves no unobserved exception.

## Acceptance criteria

- [ ] Neither path can raise `UnobservedTaskException` or an unhandled dispatcher exception.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The probe's 30 s limit.

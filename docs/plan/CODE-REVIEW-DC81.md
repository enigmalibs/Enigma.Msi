# CODE-REVIEW-DC81 — [Medium] Async profile file I/O

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding PERF-01, severity Medium)
**Branch:** `review/code-review-dc81-async-profile-io` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

Opening and saving a profile never block the UI thread on the file system.

## Context & constraints

Finding `PERF-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`IProfileStore` becomes `LoadAsync` / `SaveAsync` with a cancellation token, over `File.ReadAllTextAsync` and `File.WriteAllTextAsync`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Atomic save through a temporary file? | no | not in the finding; it changes permissions and link behaviour | write-then-rename |
| Re-entrancy | `AsyncRelayCommand` already refuses a second run | no new state needed | a busy flag |

## Steps

1. Change the seam, the implementation and the two commands.
2. Test that a pending load leaves the command running and the form untouched.

## Acceptance criteria

- [ ] No synchronous `File` call remains on the open and save paths.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The disk rules of `ValidateAll`, which run on demand.

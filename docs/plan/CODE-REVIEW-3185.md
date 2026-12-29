# CODE-REVIEW-3185 — [Low] Cache the package validity

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding PERF-04, severity Low)
**Branch:** `review/code-review-3185-cache-validity` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

One edit validates the package once.

## Context & constraints

Finding `PERF-04` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`IsPackageValid` becomes stored state, computed at construction and on `Package.Changed`. Its change notification and `BuildCommand.NotifyCanExecuteChanged` fire only when the value flips.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Debounce? | no | the rules are in memory and cheap once per edit | a timer, which would let Build lag behind the form |

## Steps

1. Store the value.
2. Test with a counting validator: one validation per change, no notification without a flip.

## Acceptance criteria

- [ ] Reading `IsPackageValid` or `CanBuild` runs no validation.
- [ ] Build is still gated as you type.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The validator.

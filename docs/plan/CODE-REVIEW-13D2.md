# CODE-REVIEW-13D2 — [Low] ThrowIfNull guard clauses

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding EXC-04, severity Low)
**Branch:** `review/code-review-13d2-throw-if-null` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The app's guard clauses use the framework's.

## Context & constraints

Finding `EXC-04` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The fourteen hand-written blocks become `ArgumentNullException.ThrowIfNull(x)`. The library and the worker keep theirs: `netstandard2.0` and `net472` have no such method. Constructor `?? throw` assignments stay.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Constructor assignments | unchanged | the review excludes them; they assign and check in one expression | converting them too |

## Steps

1. Replace the blocks.

## Acceptance criteria

- [ ] No `throw new ArgumentNullException` statement remains in the app outside `??` expressions.
- [ ] Parameter names in the exceptions are unchanged (existing tests).
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

New guards.

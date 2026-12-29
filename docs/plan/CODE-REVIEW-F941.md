# CODE-REVIEW-F941 — [Medium] Bound the safety net's memory

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding PERF-03, severity Medium)
**Branch:** `review/code-review-f941-bound-safety-net` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

An error storm on an unattended app does not grow memory.

## Context & constraints

Finding `PERF-03` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`UnhandledErrorBatch` keeps the first 20 exceptions and counts the rest, so `More` stays exact. `UnhandledErrorPolicy` drops closed signatures older than `RepeatWindow` whenever it records one.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which to keep | the first ones | the first error is usually the cause | the latest |
| Cap | 20 | well past what anyone reads in one dialog | 32, the early queue's number, with full stacks |

## Steps

1. Cap the batch, prune the policy.
2. Tests: 1,000 errors keep 20 and count 999 more; an expired signature is gone after the next close.

## Acceptance criteria

- [ ] Both collections have a bound that a test proves.
- [ ] The details text says how many errors it leaves out.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Log volume, bounded by LOG-01.

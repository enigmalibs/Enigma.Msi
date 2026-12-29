# CODE-REVIEW-221E — [Low] Log fatal errors as Critical

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding LOG-02, severity Low)
**Branch:** `review/code-review-221e-critical-log-level` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The log separates an error that ended the process from one the app survived, and keeps early ones whole.

## Context & constraints

Finding `LOG-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`UnhandledErrorReporter` logs the `AppDomain` source at `Critical`. When the early queue is full, `UnhandledExceptionHooks` writes the exception through NLog, stack included, instead of `Trace`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Early overflow through NLog directly | yes | no container exists yet, and `Program.Main` already does it | a larger queue |

## Steps

1. Change the level and the overflow path.
2. Tests for both.

## Acceptance criteria

- [ ] An `AppDomain` exception is logged at `Critical`, the other sources at `Error`.
- [ ] An overflowed early exception reaches the log with its stack.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

What the dialog shows.

# CODE-REVIEW-5C00 — [High] Commands do not await the InfoBar

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding ASYNC-01, severity High)
**Branch:** `review/code-review-5c00-infobar-not-awaited` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

Validate and Build finish when their work is done, not when the user dismisses the notification.

## Context & constraints

Finding `ASYNC-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`InfoBarService.ShowAsync` returns a task that completes when the bar closes. The commands start the bar and do not await it. `BuildAsync` resets `IsBuilding` and the cancellation source before it reports, so the Build button is live again as soon as the bar appears.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Timed bar or untimed? | untimed, as today | a build result must not vanish before it is read | `DisplayDuration` |
| The discarded task | kept discarded | it faults only when no host is registered, which startup rules out, and the unobserved-task hook logs it | a continuation per call |

## Steps

1. Make the reporting helper `void`.
2. Reset the build state before the outcome is reported.
3. Test with an InfoBar task that never completes: both commands end, `IsBuilding` is false, Build is executable.

## Acceptance criteria

- [ ] With an open InfoBar, `ValidateCommand` and `BuildCommand` are not running and can execute.
- [ ] The overlay still comes down before any report.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Changing any notification text.

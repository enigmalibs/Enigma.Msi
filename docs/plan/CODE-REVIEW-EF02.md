# CODE-REVIEW-EF02 — [Medium] Build I/O failures are results

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding EXC-02, severity Medium)
**Branch:** `review/code-review-ef02-build-io-failures` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

An environment failure during a build is a failed build with a reason, not an unexpected-error dialog.

## Context & constraints

Finding `EXC-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`MsiBuildService.BuildAsync` returns `MsiBuildResult.Failed(…)` when the temporary directory or the request file cannot be written (`IOException`, `UnauthorizedAccessException`) and when the worker cannot be started (`Win32Exception`), as it already does for a missing worker and an unreadable result. The coordinator then logs and reports it like any failed build.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Catch in the service or in the app? | in the service | its documentation already promises that failures come back as data, and the CLI-less consumer gains too | a wide catch in the ViewModel |
| Anything else that throws | still propagates to the safety net | an unknown exception is a defect, not an environment failure | `catch (Exception)` |

## Steps

1. Catch around the preparation and around `Process.Start`, each with a message naming the path.
2. Library tests for an unwritable temporary directory and an unstartable worker; an app test with a throwing fake proving the state is reset.

## Acceptance criteria

- [ ] Both failures return a failed result that names what could not be written or started.
- [ ] An unexpected exception still leaves `IsBuilding` false and the overlay hidden.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The worker's own exit codes (EXC-03).

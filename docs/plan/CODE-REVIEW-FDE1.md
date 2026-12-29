# CODE-REVIEW-FDE1 — [Medium] Split MainWindowViewModel

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding SOLID-01, severity Medium)
**Branch:** `review/code-review-fde1-split-main-viewmodel` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The window's ViewModel keeps commands and state; profile files, build orchestration and dialogs each live behind their own seam.

## Context & constraints

Finding `SOLID-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

- `IProfileStore` (`Load`, `Save`): JSON, file access and the structural check of EXC-01.
- `IBuildCoordinator`: pre-flight, the progress overlay, the build and the append-only log. It returns a `BuildOutcome` and never touches the ViewModel.
- `IMainWindowDialogs`: About, quick start, the replace confirmation, the failure message and the notification bar.

The constructor goes from eleven parameters to seven: package, validator, profile store, build coordinator, path picker, dialogs, logger.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Only the two extractions the review names? | a third one for the dialogs | the finding counts dialogs among the four jobs, and two extractions leave ten parameters | stopping at ten; a mediator |
| Store signature | synchronous here | PERF-01 changes the I/O; this item moves code without changing behaviour | an async signature over blocking calls |
| Cancellation source | stays in the ViewModel | it is the state behind `IsBuilding` and Cancel | moving it into the coordinator |

## Steps

1. Extract the three services and register them as singletons.
2. Move the tests with the behaviour: coordinator and store get suites of their own.
3. Keep every user-visible text and the overlay-before-report order.

## Acceptance criteria

- [ ] `MainWindowViewModel` has at most seven constructor parameters and no `File`, `IContentDialogService`, `IInfoBarService` or `IMsiBuildService`.
- [ ] The build log is still append-only, one `Add` per line.
- [ ] No behaviour change beyond the status reading "Building…" during the pre-flight check.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Asynchronous I/O (PERF-01), build exceptions (EXC-02), property style (MVVM-01).

# CODE-REVIEW-20AF — [Medium] Test failure paths and dialogs

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding TEST-02, severity Medium)
**Branch:** `review/code-review-20af-failure-path-tests` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The paths the review found untested are pinned: what earlier items did not already cover gets its test here.

## Context & constraints

Finding `TEST-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

Null sections, the never-completing InfoBar and the throwing build service are tested by EXC-01, ASYNC-01 and EXC-02. This item adds the unwritable save, the worker's exit codes run through the built executable, and headless tests for `MainWindow`, `QuickStartCard`, `BuildProgressCard` and the quick-start dialog's Apply gate, including that its binding is gone once the dialog has closed.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where the exit-code tests live | the net472 worker suite | it builds beside the worker and is its suite | the library suite, which has no reference to the worker |
| Code 1 without WiX | an invalid package through `build` | validation fails before WixSharp is reached | a real MSI build |

## Steps

1. Add the tests; no production change unless one of them finds a defect.

## Acceptance criteria

- [ ] Every location TEST-02 names has at least one test.
- [ ] Exit codes 0 (where reachable), 1 and 2 are asserted against the real worker, or the gap is stated.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

A coverage target.

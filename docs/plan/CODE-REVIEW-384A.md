# CODE-REVIEW-384A — [Low] Explicit MVVM properties

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding MVVM-01, severity Low)
**Branch:** `review/code-review-384a-explicit-mvvm` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The six ViewModels follow the house rule: no source-generator attribute.

## Context & constraints

Finding `MVVM-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

Every `[ObservableProperty]` becomes a `field`-based property and every `[RelayCommand]` a get-only command property set in the constructor, with a private `On…` handler. Dependent notifications move into the setters. Public names and types stay, so the views are unchanged.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Convert or record the deviation? | convert | the request is to fix, and new ViewModels copy what is there | a note in `CLAUDE.md` |
| All six at once? | yes | the two styles must not be mixed | one ViewModel per commit |

## Steps

1. Convert the ViewModels; drop `partial`.
2. Rely on the existing suite, and add notification tests where a generated dependency had none.

## Acceptance criteria

- [ ] No CommunityToolkit generator attribute remains in the solution.
- [ ] All ViewModel tests pass unchanged apart from handler-independent additions.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Any behaviour change.

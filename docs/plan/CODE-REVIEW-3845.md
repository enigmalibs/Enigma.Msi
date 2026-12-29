# CODE-REVIEW-3845 — [Low] CancellationToken on async seams

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding ASYNC-03, severity Low)
**Branch:** `review/code-review-3845-async-seam-tokens` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The app's async seams follow the token rule wherever a token can do something, and the exception is written down.

## Context & constraints

Finding `ASYNC-03` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

Enigma.Avalonia.Desktop 1.3.0 accepts no token on any dialog, overlay or picker call. A token on the pickers and on the progress overlay is therefore checked before the UI call. The three dialog seams, which end by user action, take none, and `CLAUDE.md` records that.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Dialogs | documented exception, as the review suggests | a token that cannot close the dialog would promise something false | closing the shared host on cancellation |
| Hiding the overlay | takes a token but never skips its work when cancelled | a cancelled hide would leave the window locked | throwing from `HideAsync` |

## Steps

1. Add the parameters and the note.
2. Tests: a cancelled token opens no picker and shows no overlay; hiding still hides.

## Acceptance criteria

- [ ] Every seam that is not a dialog takes a trailing optional token.
- [ ] `CLAUDE.md` states the dialog exception.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Plumbing a shutdown token through the ViewModels.

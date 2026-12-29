# CODE-REVIEW-8612 — [Low] Theme the error dialog icon

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding XAML-02, severity Low)
**Branch:** `review/code-review-8612-theme-error-icon` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The unexpected-error dialog's icon uses the theme's warning brush and follows a variant switch.

## Context & constraints

Finding `XAML-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`UnhandledErrorDialogService` binds the host's `IconBrush` to the `EnigmaWarningBrush` resource while its dialog is open and disposes the binding when it closes, like the quick start does for its button.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Resolve once or bind? | bind | the dialog can be open during a theme switch | a one-time lookup |

## Steps

1. Replace the constant.
2. Headless test over the real `ContentDialog`: the brush is the theme's, in both variants.

## Acceptance criteria

- [ ] No colour literal remains in the service.
- [ ] The next dialog does not inherit the binding.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Other dialogs' icons.

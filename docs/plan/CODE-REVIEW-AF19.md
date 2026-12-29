# CODE-REVIEW-AF19 — [Low] Share repeated XAML styles

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding XAML-01, severity Low)
**Branch:** `review/code-review-af19-shared-xaml-styles` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The hint text, the compact buttons, the secondary text and the monospace font are each defined once.

## Context & constraints

Finding `XAML-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`App.axaml` gets the styles `TextBlock.hint`, `TextBlock.secondary` and `Button.compact` and a monospace `FontFamily` resource; the views use them and drop their copies.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The two paddings, 4,2 and 6,2 | both kept, as `compact` and `compact wide` | a layout change is not what the finding asks for | one padding for all |
| Dimmed text | `EnigmaForegroundSecondaryBrush` | follows the theme like the rest of the window | keeping `Opacity` |

## Steps

1. Add the shared styles, replace the literals.
2. Headless test: the styles resolve in both views.

## Acceptance criteria

- [ ] None of the listed literals remains in the views.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Any other restyling.

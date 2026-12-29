# CODE-REVIEW-E011 — [Medium] Virtualised build log

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding PERF-02, severity Medium)
**Branch:** `review/code-review-e011-virtualised-log` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

A long build log costs the UI what is visible, not what was ever logged.

## Context & constraints

Finding `PERF-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The log pane becomes a `ListBox`, which virtualises, with its selection, hover and padding styled off. The code-behind scrolls to the end once per dispatcher pass, however many lines arrived in it.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Control | `ListBox` | virtualises out of the box | `ItemsRepeater`, a separate package |
| Trim the log? | no | the log is append-only by repository rule and Clear exists | a ring buffer |

## Steps

1. Replace the control, coalesce the scroll.
2. Headless tests: a 5,000-line log realises only a screenful, and a burst of lines ends at the last one.

## Acceptance criteria

- [ ] Realised containers stay far below the line count.
- [ ] The pane still follows the last line; long lines still scroll sideways.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Copying text out of the log.

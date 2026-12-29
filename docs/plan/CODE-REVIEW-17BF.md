# CODE-REVIEW-17BF — [Low] Readable file-failure messages

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding EXC-05, severity Low)
**Branch:** `review/code-review-17bf-file-failure-messages` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

A failed open or save tells the user what happened in one sentence.

## Context & constraints

Finding `EXC-05` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The dialog body becomes the path and one sentence chosen by failure kind: not found, access denied, not a valid profile, or the file could not be read or written. The exception stays in the log.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Null-section detail of EXC-01 | one sentence for every malformed profile | the member is in the log; the user cannot act on parser terms | showing the member path |
| Localisation | English, like the whole app | no resources exist | adding `.resx` |

## Steps

1. Map the exception to a sentence and use it.
2. One test per kind, asserting that the raw message is absent.

## Acceptance criteria

- [ ] No `exception.Message` reaches the dialog.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Build failure texts, which come from the tools.

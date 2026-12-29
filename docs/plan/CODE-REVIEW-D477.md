# CODE-REVIEW-D477 — [Low] Refresh stale packaging text

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding STYLE-02, severity Low)
**Branch:** `review/code-review-d477-stale-packaging-text` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

No message or comment describes the removed NuGet packaging or a finished phase as pending.

## Context & constraints

Finding `STYLE-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The missing-worker message names the hosting project's import of `build/CopyWorkerOutput.targets`. The listed comments, and any other the same search finds, describe the present state.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Scope | the listed places plus identical leftovers in build files and code | leaving a twin behind would reopen the finding | the listed five only |

## Steps

1. Reword the message, correct the comments.

## Acceptance criteria

- [ ] `PackEnigmaMsiWorkerPayload` and "package copies it" occur nowhere outside `docs/` history and `CLAUDE.md`.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

History documents.

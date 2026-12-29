# CODE-REVIEW-1A40 — [Low] Drop ConfigureAwait(true)

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding ASYNC-02, severity Low)
**Branch:** `review/code-review-1a40-drop-configureawait` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The app's awaits carry no `ConfigureAwait`.

## Context & constraints

Finding `ASYNC-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

Every `.ConfigureAwait(true)` under `src/Enigma.Msi.Desktop` is removed. The library keeps `ConfigureAwait(false)`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Remove or record as policy? | remove | it states the default, and the house rule omits it in applications | a note in `CLAUDE.md` |

## Steps

1. Remove the calls and rejoin the lines they split.

## Acceptance criteria

- [ ] `ConfigureAwait` no longer occurs in the app; the library's count is unchanged.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The library and the worker.

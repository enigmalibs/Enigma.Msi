# CODE-REVIEW-9875 — [Medium] Coverage package for MTP v2

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding TEST-03, severity Medium)
**Branch:** `review/code-review-9875-mtp-coverage` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

Collecting coverage produces a report.

## Context & constraints

Finding `TEST-03` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`Microsoft.Testing.Extensions.CodeCoverage` replaces `coverlet.collector` in `Directory.Packages.props` and in the two modern test projects. `CLAUDE.md` and the comments follow.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Package | Microsoft.Testing.Extensions.CodeCoverage | the house choice, hosted by MTP v2 | coverlet.MTP |
| The net472 worker suite | still without coverage | it collected none before; its comment says why | adding it there |

## Steps

1. Swap the package and correct the comments.
2. Run `dotnet test … --coverage` and check that a non-empty report exists.

## Acceptance criteria

- [ ] `coverlet` is gone from the build files.
- [ ] A coverage run writes a report with covered lines.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

CI or coverage thresholds.

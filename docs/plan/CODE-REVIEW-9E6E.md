# CODE-REVIEW-9E6E — [Low] Share the file-access filter

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding SOLID-03, severity Low)
**Branch:** `review/code-review-9e6e-share-file-filter` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

One file-access exception filter, and a build service whose validator can be replaced.

## Context & constraints

Finding `SOLID-03` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`FileAccessFailure` is one internal source file, compiled into the library and linked into the worker. `MsiBuildService` gets an optional `IMsiPackageValidator` parameter, and the app passes the one it registers.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Sharing | a linked source file, as recommended | the worker is a separate assembly and the filter is no public API | `InternalsVisibleTo`; a public helper |
| Constructor | an optional trailing parameter | source compatible, and the library has no binary consumers | an overload |

## Steps

1. Extract the filter, add the parameter, update the registration.
2. Test that an injected validator decides the gate.

## Acceptance criteria

- [ ] The filter is defined once.
- [ ] `new MsiBuildService()` and `new MsiBuildService(options)` still compile.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Other duplicated helpers.

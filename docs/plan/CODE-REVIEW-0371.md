# CODE-REVIEW-0371 — [High] Open rejects a null section

**Status:** TODO
**Type:** CODE-REVIEW (single-phase, finding EXC-01, severity High)
**Branch:** `review/code-review-0371-open-null-section` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

Opening a profile is all-or-nothing: a structurally null one is reported through the existing "Could not open the profile" dialog, and the form, the open path and the problems pane stay as they were.

## Context & constraints

Finding `EXC-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

The validator already reports each null section by member path, but it also reports ordinary incompleteness, and an incomplete profile must still open. So a dedicated structural check runs between deserialization and `Package.LoadFrom`: `install`, `output`, `shortcuts`, each shortcut, and each dialog list of `ui`. A hit raises `JsonException` (the profile does not have the expected shape), which Open already handles.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Reject or normalise? | reject, naming the null member | normalising would silently drop what the user wrote and let Save make it permanent | substituting empty sections |
| Where | the app's open path | the library's `Deserialize` is a public contract whose leniency the validator relies on | throwing from `MsiPackageJson.Deserialize` |

## Steps

1. Add the structural check and call it before `LoadFrom`.
2. One test per null section, plus one proving that an incomplete but well-formed profile still opens.

## Acceptance criteria

- [ ] Each null section leads to the open-failure dialog; form, path and problems are unchanged.
- [ ] An incomplete profile without null sections opens as before.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

The wording of the dialog body (EXC-05).

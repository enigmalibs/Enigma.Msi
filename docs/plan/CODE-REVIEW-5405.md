# CODE-REVIEW-5405 — [Medium] One MSI file-name rule

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding SOLID-02, severity Medium)
**Branch:** `review/code-review-5405-msi-filename-rule` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

One public rule decides what an MSI file name may be, with the Windows character set on every OS.

## Context & constraints

Finding `SOLID-02` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

A public static `MsiFileNameRules` in `Enigma.Msi.Validation` holds the invalid-character set (`"<>|:*?\/` and U+0000 to U+001F) and the `.msi` extension check. The validator, `QuickStartViewModel.MsiFilenameError` and the name derivation call it.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Shape | a public static class of pure functions | stateless, and the app needs it as well as the library | a member of `IMsiPackageValidator`; an internal copy |
| Reserved names (`CON`, trailing dot) | not added | no finding, and it would change what validates on Windows | extending the rule |

## Steps

1. Add the rule and use it in the three places.
2. Tests: every Windows-invalid character is rejected, on any OS, in the validator and in the quick start.

## Acceptance criteria

- [ ] `Path.GetInvalidFileNameChars` is no longer used for MSI names.
- [ ] `MsiFilename_MustNotBeAPath` passes on Linux.
- [ ] `sub\Widget` and `a:b` are refused by Validate and by the quick start on Linux.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

New rules beyond the two that exist.

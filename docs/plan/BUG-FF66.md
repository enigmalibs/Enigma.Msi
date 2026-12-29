# BUG-FF66 — System.Text.Json security patch

**Status:** DONE
**Type:** BUG (single-phase)
**Branch:** `review/code-review-5c00-infobar-not-awaited`, as a commit of its own ahead of that item's.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

The build is warning-free again, and no project resolves a `System.Text.Json` with a known vulnerability.

## Context & constraints

Not a finding of the review. Two high-severity advisories of December 2026, `GHSA-jhxf-6qff-p2jg`
(CVE-2026-128145) and `GHSA-mr7c-36pq-2g89` (CVE-2026-136570), both denial of service, cover
`System.Text.Json` 10.0.0 to 10.0.15. NuGet's audit reports them as `NU1903`, and `TreatWarningsAsErrors`
fails the restore of every commit of this repository, including the one the run started from. The run's
baseline did not show it because its restore was up to date.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Fix or silence? | bump the pin to 10.0.16, the first patched version | the worker ships this assembly and parses profiles with it | `NuGetAuditSuppress`; `WarningsNotAsErrors` for NU1903 |
| Other packages | untouched | none is reported | bumping `Microsoft.Extensions.Hosting` along |
| Its own item | yes, added mid-run | no dev can meet the Definition of Done without it, and it is no review finding | folding it into an unrelated fix |

## Acceptance criteria

- [ ] `dotnet build` restores and builds with 0 warnings.
- [ ] `dotnet list package --vulnerable --include-transitive` reports nothing.

## Out of scope

The vendored 1.7.0 worker under `packaging/windows/`, which is a released binary.

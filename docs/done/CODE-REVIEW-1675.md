# CODE-REVIEW-1675 — [Low] Observe the abandoned tasks

## Summary

Finding `ASYNC-04`. The Copy handler hands over to `CopyDetailsAsync`, which never faults: when the
clipboard refuses, the button says so. When `wix --version` hangs, the two abandoned reads are observed
whenever they end.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-1675.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Views/UnhandledErrorCard.axaml`
  - `src/Enigma.Msi.Desktop/Views/UnhandledErrorCard.axaml.cs`
  - `src/Enigma.Msi/Build/MsiBuildService.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/UnhandledErrorCardTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-1675.md`

## Deviations & follow-ups

- The reads are **observed by a continuation**, where the plan awaited them for a short while. That covers a
  grandchild that keeps the pipes open for longer, and the pre-flight check returns without the extra wait.
- The probe has no test in the suite: its limit is a private 30 s, and a killed process ends its pipes
  rather than faulting them. It was checked by hand, below.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| `CopyDetailsAsync` is public | yes | the test passes it a clipboard that throws | replacing the headless platform's clipboard |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 291/291 (1 new), the others unchanged.
With the catch narrowed, the clipboard test fails. A scratch program left two faulting reads alone (2
unobserved exceptions) and with the continuation (0); with a `wix` that hangs and has a child, the check
reported it after 30 s, killed both processes and left nothing unobserved.

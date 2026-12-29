# BUG-FF66 — System.Text.Json security patch

## Summary

The central pin of `System.Text.Json` goes from 10.0.14 to 10.0.16, the first version without
CVE-2026-128145 and CVE-2026-136570. Every build of the repository had started to fail on `NU1903`.

## Files/modules touched

- Modified:
  - `Directory.Packages.props`
  - `RELEASENOTES.md`
  - `docs/roadmap.md`
- Created:
  - `docs/plan/BUG-FF66.md`
  - `docs/done/BUG-FF66.md`

## Deviations & follow-ups

- **Follow-up:** `packaging/windows/Enigma.Msi.Worker/`, the vendored 1.7.0 worker, still carries
  `System.Text.Json` 10.0.14. It only reads the profile that `buildmsi.ps1` writes itself, and it is never
  installed. Refresh it with the next worker release.
- Committed on the branch of `CODE-REVIEW-5C00`: that dev was open when the audit data changed.

## Decisions taken at build time

None beyond the plan's.

## Build/test evidence

`dotnet build Enigma.Msi.slnx -c Release --no-incremental`: 0 warnings, 0 errors; before the bump, two
`NU1903` errors. `dotnet list package --vulnerable --include-transitive`: nothing reported. Suites as in
`docs/done/CODE-REVIEW-0371.md`, no new failure.

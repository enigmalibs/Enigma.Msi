# FEATURE-CEED — Desktop app 1.10.0 release

**Status:** DONE
**Type:** FEATURE
**Branch:** `feature/feature-ceed-release-1-10-0`
**Run:** feature/2026-12-30-release-1-10-0

## Objective

Prepare **Enigma.Msi.Desktop 1.10.0**, an app-only SemVer minor. It ships what `develop` holds since 1.9.0:
the 28 `CODE-REVIEW` items of the 2026-12-29 review and `BUG-FF66`. Follow `docs/RELEASE.md` and the shape of
1.9.0 (`FEATURE-F30B`).

## Context & constraints

- The app declares `<Version>1.9.0</Version>` in `src/Enigma.Msi.Desktop/Enigma.Msi.Desktop.csproj`.
  `buildmsi.ps1` reads that element, requires `X.Y.Z` in digits, and names the MSI after it. The bump is the
  installer's whole change.
- `RELEASENOTES.md` already has an `(unreleased)` section, written by the review run. `docs/RELEASE.md` §1 has
  the release rename it.
- **This run is on Linux**, as for 1.4.0 and 1.6.0. There is no WiX, .NET Framework or PowerShell here. The
  worker suite's real run, the library's one Windows-only test and the MSI build cannot happen here.
- **The worker and the library changed since the vendored 1.7.0 worker** (`CODE-REVIEW-B614`, `-5405`,
  `-9E6E`, `-EF02`, `BUG-FF66`), so the refresh rule in `packaging/windows/Enigma.Msi.Worker/README.md` applies
  to this release. Its step 1 is a build **on the release tag** and its step 3 a real MSI build.
- The library is never published. It stays at 1.0.0 although its code changed.
- The Avalonia packages move only together with `Enigma.Avalonia.Desktop`, whose latest, 1.3.0, is built
  against 12.1.4.
- Never tag, push, or merge into `develop` or `main` inside the run.

## Steps

1. Check that `git tag --list 1.10.0` is empty.
2. Set `<Version>1.10.0</Version>`.
3. Update the packages outside the held sets in `Directory.Packages.props`:
   - `Microsoft.Extensions.Hosting` 10.0.14 → 10.0.16;
   - `NLog.Extensions.Logging` 6.2.2 → 6.3.0;
   - `PolySharp` 1.16.0 → 1.17.1;
   - `xunit.v3` 4.0.2 → 4.0.4.
4. `RELEASENOTES.md`: rename `(unreleased)` to `1.10.0 — Enigma.Msi.Desktop` and complete it in 1.9.0's shape:
   - a summary;
   - what the section leaves out, checked against every item's completion record;
   - *Upgrading from 1.9*, *Dependencies*, *Compatibility*;
   - the current-version table.
5. Point the `README.md` callout at 1.10.0, and make `SECURITY.md` support 1.10.x.
6. Add a paragraph to CLAUDE.md's build-state block: the review run, this release, and what is owed on Windows.
7. Verify:
   - a warning-free Release build, and every suite against the run's baseline;
   - no vulnerable package;
   - the `win-x64` publish stamps 1.10.0 on the app and carries `app.ico` and the worker with its six seeded
     `.wixsharp` files;
   - the `linux-x64` publish, installed by `install.sh` into scratch directories and removed by
     `uninstall.sh`. This also closes the Linux check that 1.9.0 left owed.

## Acceptance criteria

- The published app carries 1.10.0.
- `RELEASENOTES.md` leads with 1.10.0, has no `(unreleased)` heading, and covers every user-visible change since
  1.9.0. README, SECURITY and CLAUDE.md name 1.10.0.
- The Release build is warning-free, and no test fails that the run's baseline did not already fail.
- No package is reported vulnerable, and every held update is recorded with its reason.
- What only Windows can verify is recorded as owed, with the commands.
- Nothing in the dev tags, pushes, or merges outside the run branch.

## Out of scope

- The MSI build and its install, upgrade and uninstall checks (`docs/RELEASE.md` §§2 and 5).
- Tagging, merging into `develop` or `main`, and publishing the MSI.
- Refreshing the vendored worker, here and in the other Enigma apps.
- `WixSharp_wix4` 2.15.1, Avalonia 12.2 and the .NET 11 packages.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Release from Linux? | Prepare it here, and list the Windows checks as owed before the tag | 1.4.0 and 1.6.0 were prepared this way, and everything else can be verified here | Stopping until a Windows session |
| Vendored worker | Not refreshed in this release; refreshed after its tag | Its README builds the copy on the release tag and proves it with an MSI build. By design a released worker builds the release. The copy's old System.Text.Json only reads the profile the script writes itself | Committing binaries built on Linux that no one has run |
| `WixSharp_wix4` 2.15.1 | Held at 2.14.2 | The drift guards and a real MSI build are what prove a WixSharp upgrade, and neither runs here | Taking it untested into the release |
| Other packages | Patch and minor updates applied; Avalonia held as a set; majors (11.x) not taken | The rule of earlier releases. The app targets .NET 10 | Updating everything; updating nothing |
| Library version | Stays 1.0.0, and the notes say that its code changed | It has no release flow (`docs/RELEASE.md`) | Bumping it; repeating "the library is unchanged" |
| Release notes | Rename `(unreleased)` and complete it | The runbook asks for it | A second section |
| Breakdown | One dev | A routine release, as 1.8.0 and 1.9.0 were | Splitting the packages from the version |

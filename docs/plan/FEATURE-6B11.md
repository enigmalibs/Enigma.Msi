# FEATURE-6B11 — Desktop app 1.11.0 release

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-6b11-release-1-11-0`
**Run:** feature/2026-12-31-latest-packages-release

## Objective

Prepare **Enigma.Msi.Desktop 1.11.0**, an app-only SemVer minor that ships `FEATURE-9BDE`, the package
update. Follow `docs/RELEASE.md` and the shape of 1.10.0 (`FEATURE-CEED`).

## Context & constraints

- The app declares `<Version>1.10.0</Version>`. `buildmsi.ps1` reads that element, so the bump is the
  installer's whole change.
- `RELEASENOTES.md` has no `(unreleased)` section: 1.10.0 leads it, and tag `1.10.0` is on `main`.
- **This run is on Linux**, as for 1.10.0. The `net472` worker suite's real run and the MSI build cannot happen
  here.
- **1.10.0's Windows verification is not recorded anywhere in the repository**, although the tag exists.
  CLAUDE.md lists it as owed. This release's list covers it, because it asks for the same checks on newer code.
- The vendored worker is still the 1.7.0 copy. Its README builds a refresh on a release tag and proves it with
  a real MSI build.
- Never tag, push, or merge into `develop` or `main` inside the run.

## Steps

1. Check that `git tag --list 1.11.0` is empty.
2. Set `<Version>1.11.0</Version>`.
3. `RELEASENOTES.md`: a new 1.11.0 section on top, in 1.10.0's shape. It says what the user notices, lists
   every package transition, and covers upgrading and compatibility. Update the current-version table.
4. Point the `README.md` callout at 1.11.0, and make `SECURITY.md` support 1.11.x.
5. Add a paragraph to CLAUDE.md's build-state block, with what is owed on Windows.
6. Verify:
   - a warning-free Release build, and every suite against the run's baseline;
   - no outdated and no vulnerable package;
   - the `win-x64` publish: 1.11.0 on the app, `app.ico`, the worker and its six seeded `.wixsharp` files;
   - the `linux-x64` publish, installed by `install.sh` into scratch folders, started, and removed by
     `uninstall.sh`.

## Acceptance criteria

- The published app carries 1.11.0.
- `RELEASENOTES.md` leads with 1.11.0 and lists each package transition. README, SECURITY and CLAUDE.md name
  1.11.0.
- The Release build is warning-free, and no test fails that the run's baseline did not already fail.
- What only Windows can verify is recorded as owed, with the commands.
- Nothing in the dev tags, pushes, or merges outside the run branch.

## Out of scope

- The MSI build and its install, upgrade and uninstall checks (`docs/RELEASE.md` §§2 and 5).
- Tagging, merging into `develop` or `main`, and publishing the MSI.
- Refreshing the vendored worker.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Version | 1.11.0 | "x.y+1.z", with the patch number at 0 as in every minor here | 2.0.0 |
| Release from Linux? | Prepare it here, and list the Windows checks as owed before the tag | 1.4.0, 1.6.0 and 1.10.0 were prepared this way | Stopping until a Windows session |
| Library version | Stays 1.0.0 | It has no release flow (`docs/RELEASE.md`), and only its System.Text.Json reference moved | Bumping it |
| Vendored worker | Not refreshed; owed from the `1.11.0` tag instead of `1.10.0` | One refresh covers both releases' changes, and its README needs a tag and an MSI build | Committing binaries built on Linux that no one has run |
| Breakdown | One dev | A routine release | Splitting the notes from the version |

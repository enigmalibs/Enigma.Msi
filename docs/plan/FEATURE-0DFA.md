# FEATURE-0DFA — Desktop app 1.12.0 release

**Status:** TODO
**Type:** FEATURE
**Run:** feature/2027-01-02-enigma-shell-window

## Objective

Prepare **Enigma.Msi.Desktop 1.12.0**, an app-only SemVer minor that ships `FEATURE-8891`, the shell window and the
settings page. Follow `docs/RELEASE.md` and the shape of 1.11.0 (`FEATURE-6B11`).

## Context & constraints

- The app declares `<Version>1.11.0</Version>`, tagged `1.11.0` on `main` at the commit this run starts from.
  `buildmsi.ps1` reads that element, so the bump is the installer's whole change.
- **This run is on Linux**, as for 1.10.0 and 1.11.0. The `net472` worker suite's real run and the MSI build cannot
  happen here.
- **1.11.0's Windows verification is not recorded in the repository**, although the tag exists. This release asks
  for the same checks on newer code.
- **The shell window has never been run on Windows**, by this app or by the library. It draws its own title bar, so
  it is the first thing to look at there.
- The vendored worker is still the 1.7.0 copy.
- Never tag, push, or merge into `develop` or `main` inside the run.

## Steps

1. Check that `git tag --list 1.12.0` is empty.
2. Set `<Version>1.12.0</Version>`.
3. `RELEASENOTES.md`: a 1.12.0 section on top, in 1.11.0's shape, and the current-version table.
4. Point the `README.md` callout at 1.12.0, and make `SECURITY.md` support 1.12.x.
5. Add a paragraph to CLAUDE.md's build-state block, with what is owed on Windows.
6. Verify:
   - a warning-free Release build, and every suite against the run's baseline;
   - outdated and vulnerable packages, listed;
   - the `win-x64` publish: 1.12.0 on the app, `app.ico`, the worker and its six seeded `.wixsharp` files;
   - the `linux-x64` publish, installed by `install.sh` into scratch folders, and removed by `uninstall.sh`.

## Acceptance criteria

- The published app carries 1.12.0.
- `RELEASENOTES.md` leads with 1.12.0. README, SECURITY and CLAUDE.md name 1.12.0.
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
| Version | 1.12.0 | "x.y+1.z", with the patch number at 0 as in every minor here | 2.0.0 |
| Release from Linux? | Prepare it here, and list the Windows checks as owed before the tag | 1.10.0 and 1.11.0 were prepared this way | Stopping until a Windows session |
| Library version | Stays 1.0.0 | Nothing in it changed | Bumping it |
| Other packages | Listed, not bumped | The request names Enigma.Avalonia.Desktop; 1.11.0 took every latest version two days ago | A second sweep |
| Vendored worker | Not refreshed; still owed | Its README needs a build from a tag and a real MSI build, on Windows | Committing binaries nobody has run |
| Breakdown | One dev | A routine release | Splitting the notes from the version |

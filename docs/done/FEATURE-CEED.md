# FEATURE-CEED — Desktop app 1.10.0 release

## Summary

**Enigma.Msi.Desktop 1.10.0** is prepared, on Linux. It is an app-only SemVer minor that ships the 28
`CODE-REVIEW` items of the 2026-12-29 review and `BUG-FF66`. The library stays at 1.0.0. **Its Windows
verification is still owed, before the tag** (see *Deviations & follow-ups*).

- **Version:** `<Version>1.10.0</Version>` in the desktop csproj. `buildmsi.ps1` reads it, so the script did not
  change.
- **Packages:** Microsoft.Extensions.Hosting 10.0.16, NLog.Extensions.Logging 6.3.0, PolySharp 1.17.1 and
  xunit.v3 4.0.4.
- **Docs:** `(unreleased)` in `RELEASENOTES.md` is now the 1.10.0 section. It gains a summary, *Changed*,
  *Upgrading from 1.9* and *Compatibility*. The README callout, `SECURITY.md` and `CLAUDE.md` name 1.10.0.

## Files/modules touched

- Modified:
  - `src/Enigma.Msi.Desktop/Enigma.Msi.Desktop.csproj`, `Directory.Packages.props`
  - `RELEASENOTES.md`, `README.md`, `SECURITY.md`, `CLAUDE.md`
  - `docs/roadmap.md`, `docs/plan/FEATURE-CEED.md`
- Created: `docs/done/FEATURE-CEED.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Owed on Windows, before the tag** (`docs/RELEASE.md` §§1, 2 and 5):
  - `dotnet test --solution Enigma.Msi.slnx -c Release`, with the `net472` worker suite, its drift guards and the
    library's one Windows-only test;
  - `packaging\windows\buildmsi.bat`, whose log and tables show 1.10.0;
  - building one MSI from the installed app, which is what runs the changed worker;
  - install, upgrade over 1.9.0, launch and uninstall.
- **Owed after the tag:** refresh the vendored worker from the `1.10.0` tag, here and in the other Enigma apps
  (`packaging/windows/Enigma.Msi.Worker/README.md`, *Refreshing it*). The 1.7.0 copy still carries
  System.Text.Json 10.0.14.
- **Held:** the Avalonia set (12.2.2 is out) until Enigma.Avalonia.Desktop moves; `WixSharp_wix4` 2.15.1, which
  needs a Windows session of its own; the 11.x majors of Microsoft.Extensions.Hosting and System.Text.Json.
- **Found, not fixed: the app ignores `SIGTERM`.** The generic host takes the signal and stops itself, but
  nothing closes the window, so on Linux `kill` leaves the app running. 1.9.0 starts its host the same way and
  does the same.
- **Pre-existing:** the worker suite cannot start on Linux, so `dotnet test --solution` exits 1 here. On .NET 10
  16 of its tests fail, because they need Windows Forms.
- **Documentation sweep:** nothing beyond the edits above. `docs/RELEASE.md` names no current version, and
  the guides were updated by the review items themselves.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the `(unreleased)` section left out | Four entries under *Changed*: the profile commands wait for the file, the log's new lines, exit code `2` for a worker defect, the error icon's colour | Found by reading every item's completion record against the notes |
| "The library is unchanged", as earlier notes say | Replaced by what changed in it | `MsiFileNameRules`, the optional validator and the failed results are new since 1.9.0 |
| The new packages at run time | Checked with the real `App` on the headless platform, beside the suites | The desktop suite logs in memory, so it does not exercise the shipped `NLog.config` |

## Build/test evidence

Baseline, on the run branch at `8006ee2`: 0 warnings; library 141 (0 failed, 1 skipped); desktop 304/304; worker
suite on .NET 10, from a scratch copy: 93, of which 16 fail for want of Windows Forms.

- `git tag --list 1.10.0` was empty.
- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**.
- Every suite again: the same counts as the baseline, and **no new failure**.
- `dotnet list package --vulnerable --include-transitive`: nothing reported in any project.
- **`win-x64` publish** (ReadyToRun, scratch clone): 107 files, as many as 1.9.0's MSI installed.
  - `Enigma.Msi.Desktop.exe` and `.dll` are `FileVersion` 1.10.0.0;
  - `app.ico` is the asset (`cmp`);
  - `worker\` carries System.Text.Json 10.0.16 and the six seeded `.wixsharp\` files.
- **Linux:** `publish.sh`, `install.sh` (a fresh install, then an upgrade with `--from`) and `uninstall.sh` all
  exit 0 against scratch XDG directories. The eight icons are the repository's (`cmp`), which closes the
  check 1.9.0 left owed.
- **The real `App`, headless:** it opens the main window and the quick start, writes `INFO` and `FATAL` lines to
  the per-user log through NLog.Extensions.Logging 6.3.0, and exits with code 0.
- No test was added: no code changed.

# CODE-REVIEW-3407 — [High] Log to a per-user folder

## Summary

Finding `LOG-01`. The app's log moved from beside the executable, where an installed app cannot write, to
`%LOCALAPPDATA%\Enigma.Msi\logs` (`~/.local/share/Enigma.Msi/logs` on Linux). It is archived at 5 MB, and
five archives are kept.

## Files/modules touched

- Modified: `src/Enigma.Msi.Desktop/NLog.config`, `docs/guides/desktop-app.md`, `RELEASENOTES.md`,
  `docs/roadmap.md`, `docs/plan/CODE-REVIEW-3407.md`
- Created: `tests/Enigma.Msi.Desktop.UnitTests/LogConfigurationTests.cs`, `docs/done/CODE-REVIEW-3407.md`

## Deviations & follow-ups

- A log an earlier version wrote beside the executable is left where it is.
- .NET returns an empty path for `LocalApplicationData` when the folder does not exist. That is only
  possible on a Linux account without `~/.local/share`, and the Linux installer creates that folder.
- `buildmsi.ps1` needed no change: the finding cites it only for the install location.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| File name | the literal `Enigma.Msi.Desktop.log` | `${processname}` reads `dotnet` when the app is started through the host | keeping `${processname}` |

## Build/test evidence

**Run baseline** (run branch at `c0939a6`, Linux, no mono; later done docs cite this section):

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Msi.slnx -c Release`: 340 tests, 324 passed, 16 failed. The 16 are
  `Enigma.Msi.UnitTests`' Windows-only cluster: ten `MsiBuildServiceTests`, five `MsiPrerequisiteTests` and
  `MsiPackageValidatorTests.MsiFilename_MustNotBeAPath`. The `net472` worker suite does not start.
- The worker suite was also run on CoreCLR (`dotnet exec --runtimeconfig …`), which is a partial check and
  not a substitute for Windows: 81 tests, 65 passed. The 16 failures come from `WixSharp.Forms.Dialogs`,
  which needs `System.Windows.Forms`.

**This item:** 0 warnings; no failure beyond the baseline; desktop suite 225/225 (2 new). The app was then
started against a display that does not exist, with `XDG_DATA_HOME` redirected: the `FATAL` startup line was
written to `Enigma.Msi/logs/Enigma.Msi.Desktop.log`, and nothing beside the executable.

# FEATURE-6B11 — Desktop app 1.11.0 release

## Summary

**Enigma.Msi.Desktop 1.11.0** is prepared, on Linux. It is an app-only SemVer minor that ships `FEATURE-9BDE`:
every NuGet package at its latest. The library stays at 1.0.0. **Its Windows verification is still owed, before
the tag** (see *Deviations & follow-ups*).

- **Version:** `<Version>1.11.0</Version>` in the desktop csproj. `buildmsi.ps1` reads it, so the script did not
  change.
- **Docs:** a 1.11.0 section leads `RELEASENOTES.md`, with every package transition. The README callout,
  `SECURITY.md` and `CLAUDE.md` name 1.11.0.

## Files/modules touched

- Modified:
  - `src/Enigma.Msi.Desktop/Enigma.Msi.Desktop.csproj`
  - `RELEASENOTES.md`, `README.md`, `SECURITY.md`, `CLAUDE.md`
  - `docs/roadmap.md`, `docs/plan/FEATURE-6B11.md`
- Created: `docs/done/FEATURE-6B11.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Owed on Windows, before the tag** (`docs/RELEASE.md` §§1, 2 and 5). The repository records none of these for
  1.10.0 either, so they cover both releases:
  - `dotnet test --solution Enigma.Msi.slnx -c Release`, with the `net472` worker suite, its drift guards and the
    library's one Windows-only test;
  - `packaging\windows\buildmsi.bat`, whose log and tables show 1.11.0;
  - install, upgrade over the installed version, launch and uninstall;
  - **one MSI built from the installed app, and that MSI installed.** `buildmsi` uses the vendored worker, so this
    is the only check that runs WixSharp 2.15.1. The build must succeed from Program Files, where the worker
    cannot write to its `.wixsharp` folder.
- **Owed after the tag:** refresh the vendored worker from the `1.11.0` tag, here and in the other Enigma apps
  (`packaging/windows/Enigma.Msi.Worker/README.md`, *Refreshing it*).
- **If WixSharp 2.15.1 fails on Windows,** `FEATURE-9BDE-PHASE03` is one commit and can be reverted alone. The
  release documents then need 2.14.2 again.
- **Documentation sweep:** CLAUDE.md's 1.10.0 paragraph said that its checks were owed before a tag that now
  exists. It says what is recorded instead.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the notes say about the dialogs | *Fixed*, with the exact dialogs | Measured on both package sets: with 1.10.0's, Enter and Escape did nothing in the replace question and the failure messages |

## Build/test evidence

Baseline: see `FEATURE-9BDE-PHASE01.md`.

- `git tag --list 1.11.0` was empty.
- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: 309, 0 failed. Worker suite on .NET 10, from a scratch
  copy: 93, 0 failed. **No new failure.**
- `dotnet list package --outdated` and `--vulnerable --include-transitive`: nothing reported in any project.
- **`win-x64` publish** (ReadyToRun, scratch clone): 109 files, 63 MB.
  - `Enigma.Msi.Desktop.exe` and `.dll` are `FileVersion` 1.11.0.0;
  - `app.ico` is the asset (`cmp`);
  - `worker\` carries System.Text.Json 11.0.1 and the six seeded `.wixsharp\` files, each identical to its
    original and no older;
  - `BouncyCastle.Cryptography` and `Enigma.Core` are gone.
- **Linux:** `publish.sh`, `install.sh` (a fresh install, then an upgrade with `--from`) and `uninstall.sh` all
  exit 0 against scratch XDG directories, and the eight icons are the repository's (`cmp`).
- **The real `App` with its desktop lifetime, headless:** it opens the main window and the quick start, writes to
  the per-user log, and exits with code 0 when the window closes. The published executable itself was not
  started on a display.
- **Keyboard, in the four dialogs opened through `IMainWindowDialogs`**, with 1.10.0's packages and with these.
  The release notes state the difference.
- No test was added: no code changed.

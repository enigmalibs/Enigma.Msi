# FEATURE-0DFA — Desktop app 1.12.0 release

## Summary

**Enigma.Msi.Desktop 1.12.0** is prepared, on Linux. It is an app-only SemVer minor that ships `FEATURE-8891`: the
Enigma shell window and the settings page. The library stays at 1.0.0. **Its Windows verification is still owed,
before the tag** (see *Deviations & follow-ups*).

- **Version:** `<Version>1.12.0</Version>` in the desktop csproj. `buildmsi.ps1` reads it, so the script did not
  change.
- **Docs:** a 1.12.0 section leads `RELEASENOTES.md`. The README callout, `SECURITY.md` and `CLAUDE.md` name 1.12.0.

## Files/modules touched

- Modified: `src/Enigma.Msi.Desktop/Enigma.Msi.Desktop.csproj`, `RELEASENOTES.md`, `README.md`, `SECURITY.md`,
  `CLAUDE.md`, `docs/roadmap.md`, `docs/plan/FEATURE-0DFA.md`
- Created: `docs/done/FEATURE-0DFA.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Owed on Windows, before the tag** (`docs/RELEASE.md` §§1, 2 and 5). The repository records none of these for
  1.10.0 and 1.11.0 either:
  - **the window**, which has never run there: dragging, snapping, maximising, the three buttons, both themes, and
    the navigation bar on each side;
  - `dotnet test --solution Enigma.Msi.slnx -c Release`, with the `net472` worker suite and its drift guards;
  - `packaging\windows\buildmsi.bat`, whose log and tables show 1.12.0;
  - install, upgrade over the installed version, launch and uninstall;
  - one MSI built from the installed app, and that MSI installed: the only check that runs WixSharp 2.15.1.
- **Still owed from 1.11.0:** the vendored worker is the 1.7.0 copy. Its tag exists now, so it can be refreshed.
- With *Small icons and names* on a side, the form's column is narrow at the default size too: two descriptions
  wrap inside words until the splitter is moved. It is the user's choice, and not the default.
- **Documentation sweep:** CLAUDE.md said that 1.11.0's checks were owed before a tag that now exists.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Run the worker suite under CoreCLR, as for 1.11.0? | No | `git diff main` is empty for the library, the worker, `build/` and `packaging/`, and no package of theirs moved |

## Build/test evidence

Baseline: see `FEATURE-8891-PHASE01.md`.

- `git tag --list 1.12.0` was empty.
- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: 385, 0 failed. **No new failure.** The worker suite
  cannot start on Linux, as in the baseline.
- `dotnet list package --outdated` and `--vulnerable --include-transitive`: nothing reported in any project.
- **`win-x64` publish** (ReadyToRun, scratch clone): 109 files, 63 MB. `Enigma.Msi.Desktop.exe` and `.dll` are
  `FileVersion` 1.12.0.0, `app.ico` is the asset (`cmp`), and each of the six seeded `.wixsharp\` files is identical
  to its original and no older.
- **Linux:** `publish.sh`, `install.sh` (a fresh install, then an upgrade with `--from`) and `uninstall.sh` all
  exit 0 against scratch XDG directories. The user's `settings.json` stays.
- **The published app on a real X server** (Xwayland in a virtual compositor): it starts, and shows the theme, the
  navigation bar and the corners of a settings file written beforehand.
- No test was added: no code changed.

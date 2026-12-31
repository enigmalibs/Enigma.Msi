# FEATURE-9BDE — Every NuGet package at its latest

**Status:** IN PROGRESS
**Type:** FEATURE
**Branch:** one per phase, see below
**Run:** feature/2026-12-31-latest-packages-release

## Objective

Bring every package of `Directory.Packages.props` to its latest stable version, Enigma.Avalonia.Desktop
first.

## Context & constraints

`dotnet list Enigma.Msi.slnx package --outdated`, 2026-12-31:

| Package | Now | Latest |
|---|---|---|
| Enigma.Avalonia.Desktop | 1.3.0 | 1.4.0 |
| Enigma.Icons.Avalonia | 1.0.0 | 1.1.1 |
| Avalonia, .Desktop, .Fonts.Inter, .Themes.Fluent, .Headless | 12.1.4 | 12.2.2 |
| Microsoft.Extensions.Hosting | 10.0.16 | 11.0.1 |
| System.Text.Json (netstandard2.0 only) | 10.0.16 | 11.0.1 |
| WixSharp_wix4 | 2.14.2 | 2.15.1 |

Already latest: AvaloniaUI.DiagnosticsSupport 2.2.3, CommunityToolkit.Mvvm 8.4.2, NLog 6.2.2,
NLog.Extensions.Logging 6.3.0, PolySharp 1.17.1, System.Buffers 4.6.1, xunit.v3 4.0.4,
Microsoft.Testing.Extensions.CodeCoverage 18.12.0, NSubstitute 6.2.0.

- **This run is on Linux.** There is no .NET Framework, WiX or PowerShell here. The `net472` worker suite
  only runs as a partial check on CoreCLR, and no MSI can be built.
- **The Avalonia set moves as a whole** (CLAUDE.md). Enigma.Avalonia.Desktop 1.4.0 needs Avalonia 12.1.4 or
  later, and its release notes say that its own suite passes on 12.2.2.
- **What Enigma.Avalonia.Desktop 1.4.0 changes here** (read in its source at tag `1.4.0`):
  - a dialog focuses its main button when it opens (`ContentDialog.FocusMainButton`, `true` by default) and
    gives the focus back when it closes. The main button is the one `DefaultButton` names, or else the first
    one that can be pressed;
  - it does so at `Loaded` priority. `QuickStartCard` and `AboutCard` focus themselves at `Input` priority,
    which runs *after* it. The quick start's *Apply* is disabled on an empty form, so the focus would go to
    *Cancel* first and then to the first field;
  - `IContentDialogService` shows one dialog at a time, a second one waits, and `ContentDialog.ShowAsync` on
    an open dialog throws;
  - `ResetDialog` still *assigns* `IsPrimaryButtonEnabled` and still leaves the six `Dialog*` sizes alone, so
    both traps in CLAUDE.md stand. It puts `FocusMainButton` back to the value the host was registered with;
  - `Enigma.Core` and `BouncyCastle.Cryptography` no longer come along. The app uses neither.
- **System.Text.Json 11 reaches both sides.** The worker gets it through the library's `netstandard2.0`
  build. The app gets it through Hosting's own dependencies, so it reads and writes profiles with it.
- **WixSharp 2.15.1 against 2.14.2, decompiled:**
  - the members of `InstallScope`, `CompressionLevel` and `WUI` are the same;
  - `Utils.WixsharpBuildDir`, `IsolateAsm` and the list of assemblies packed with the custom action are the
    same, so the `.wixsharp` seed should be too;
  - most changes are about signing, which the worker does not use. The signing calls lost their `?.`, but the
    new helper accepts `null`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Avalonia 12.2.2, newer than what Enigma.Avalonia.Desktop is built on | Taken | The request is the latest version; the library states that it works on 12.2.2, and the sibling apps run it | Holding the set at 12.1.4, as 1.10.0 did |
| The 11.0.1 majors, held by 1.10.0 | Taken | "Update all the other nuget packages to latest version" is explicit. Hosting has a `net10.0` build, System.Text.Json a `netstandard2.0` one | Holding them at 10.0.16 |
| Target frameworks | Unchanged | The request is about packages, and .NET 10 is the LTS | `net11.0` |
| WixSharp 2.15.1 without a Windows session | Taken, in a phase of its own | The request is explicit, and the decompiled difference touches nothing the worker uses. What only Windows can prove is listed as owed before the tag. One commit to revert if it fails there | Holding it a second time |
| The quick start's focus | `FocusMainButton = false` for that dialog; the card keeps focusing its first field | One owner: the focus must not pass through *Cancel* | Letting both run; dropping the card's focus, which would leave *Cancel* focused |
| The About card's focus | Removed, together with `Focusable` | It was a workaround for a library that focused nothing. *Close* is now focused, so Enter closes the dialog too | Keeping a workaround whose reason is gone |
| Prereleases | Not taken | Stable versions only, as always here | — |
| Phasing | The UI set, the Microsoft packages, WixSharp | Three sets that move for different reasons, each reviewable and revertible alone | One commit |

## PHASE01 — Avalonia 12.2.2 and the Enigma UI set

**Status:** DONE
**Branch:** `feature/feature-9bde-phase01-avalonia-set`

1. `Directory.Packages.props`: the five Avalonia packages at 12.2.2, Enigma.Avalonia.Desktop 1.4.0,
   Enigma.Icons.Avalonia 1.1.1. Correct the comments: what the set is built against, that Enigma.Core no
   longer comes along, and why `Avalonia.Headless.XUnit` stays out (check its 12.2.2 dependencies).
2. `QuickStartDialogService`: turn `FocusMainButton` off for its dialog.
3. `AboutCard`: remove the self-focus and `Focusable`.
4. Correct the comments that 1.4.0 made false: `QuickStartCard`, and `UnhandledErrorDialogService` ("showing
   would replace that dialog's content").
5. Check every dialog flow against 1.4.0's rules: no dialog awaited inside another, no `ShowAsync` on an open
   dialog.
6. Fix what the new versions break.
7. CLAUDE.md: the coupled-set versions, and the paragraph on the `ContentDialog` traps.

**Acceptance criteria**

- Warning-free Release build and no new test failure.
- On the real `ContentDialog`, tests show that:
  - the quick start opens with the focus on its first field, never on *Cancel* before that;
  - About opens with the focus on *Close*;
  - the dialog after a quick start focuses its main button again.
- All packages of the Avalonia set are on one version.

## PHASE02 — Microsoft packages 11.0.1

**Status:** DONE
**Branch:** `feature/feature-9bde-phase02-microsoft-11`

1. Microsoft.Extensions.Hosting and System.Text.Json at 11.0.1.
2. Check what the app and the worker now carry: the app's `deps.json`, and the worker's output with its
   binding redirects.
3. Check that a profile written by either System.Text.Json version is read by the other, and that the text
   is the same.

**Acceptance criteria**

- Warning-free Release build and no new test failure.
- The `.msipkg.json` text of a package is byte-identical before and after.
- `dotnet list package --vulnerable --include-transitive` reports nothing.

## PHASE03 — WixSharp 2.15.1

**Status:** TODO
**Branch:** `feature/feature-9bde-phase03-wixsharp`

1. WixSharp_wix4 at 2.15.1.
2. Run the worker suite on CoreCLR, drift guards included, and compare it with the baseline.
3. Compare the assemblies WixSharp puts into `.wixsharp` in both versions, and correct the version named in
   the worker csproj, `WixSharpBuildDirTests`, `WixSharpDriftTests` and `README.md`. State what was proven by
   reading the code and what a real MSI build still has to prove.

**Acceptance criteria**

- Warning-free Release build; the seed target does not fail, and seeds the same six files.
- The drift guards pass on CoreCLR, and the worker suite has no failure that the baseline did not have.
- `dotnet list package --outdated` reports nothing for any project.
- What only Windows can verify is listed as owed.

## Out of scope

- Moving to `net11.0`, or changing the SDK pin in `global.json`.
- Using the new `AccentPalette`, or any other new feature of the updated packages.
- Refreshing the vendored worker in `packaging/windows/Enigma.Msi.Worker/`.

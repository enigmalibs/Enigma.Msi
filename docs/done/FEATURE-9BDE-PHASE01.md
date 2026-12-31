# FEATURE-9BDE-PHASE01 — Avalonia 12.2.2 and the Enigma UI set

## Summary

The coupled UI set is at its latest: Avalonia (with `.Desktop`, `.Fonts.Inter`, `.Themes.Fluent` and `.Headless`)
12.1.4 → **12.2.2**, Enigma.Avalonia.Desktop 1.3.0 → **1.4.0**, Enigma.Icons.Avalonia 1.0.0 → **1.1.1**. The code
compiled unchanged. Two dialogs were adapted, because Enigma.Avalonia.Desktop 1.4.0 focuses a dialog's main
button when it opens:

- **Quick start:** `FocusMainButton` is off, and the card still focuses its first field. Left on, the focus went
  to *Cancel* first, since *Apply* is disabled on an empty form.
- **About:** the card no longer focuses itself, so *Close* has the focus. **Enter now closes the dialog too**;
  before, only Escape did.

`Enigma.Core` and `BouncyCastle.Cryptography` are no longer in the app's output.

## Files/modules touched

- Modified:
  - `Directory.Packages.props`, `CLAUDE.md`
  - `src/Enigma.Msi.Desktop/Services/{AboutDialogService,QuickStartDialogService,UnhandledErrorDialogService}.cs`
  - `src/Enigma.Msi.Desktop/Views/{AboutCard.axaml,AboutCard.axaml.cs,QuickStartCard.axaml.cs}`
  - `tests/Enigma.Msi.Desktop.UnitTests/HeadlessAvaloniaFixture.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Services/{MainWindowDialogsTests,QuickStartDialogServiceTests}.cs`
  - `docs/roadmap.md`, `docs/plan/FEATURE-9BDE.md`
- Created: `tests/Enigma.Msi.Desktop.UnitTests/Services/AboutDialogServiceTests.cs`,
  `docs/done/FEATURE-9BDE-PHASE01.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **The dialog flows need no change.** No dialog is awaited inside another, and nothing calls
  `ContentDialog.ShowAsync` directly. `UnhandledErrorDialogService` keeps its own wait: the library now queues
  dialogs, but it knows nothing of the window or of the build overlay.
- **`Avalonia.Headless.XUnit` stays out:** 12.2.2 still requires `xunit.v3.extensibility.core` below 4.0.0.
- **Documentation sweep:** CLAUDE.md's coupled-set versions, and a paragraph on `FocusMainButton`. The release
  notes come with `FEATURE-6B11`.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Which button the replace-package question opens on | Left to the library, and pinned by a test | It is *No*, its `DefaultButton`, so Enter never discards work |

## Build/test evidence

**The run's baseline**, on the run branch at `376a98f`:

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- Library suite: 141, 0 failed, 1 skipped (Windows only). Desktop suite: 304, 0 failed.
- The `net472` worker suite cannot start on Linux, so `dotnet test --solution` exits 1. **Run on .NET 10 from a
  scratch copy it passes 93 of 93.** Earlier records had 16 failures there for want of Windows Forms; this
  time the assemblies of the `win-x64` runtime pack were put beside it. It is still not .NET Framework.

This phase:

- Build: **0 warnings, 0 errors**.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: **309, 0 failed**. Worker suite on .NET 10: 93, 0 failed.
- **Five test cases added**, on the real `ContentDialog`. Before the change, three of them failed: About's two
  (focus on the card, not on *Close*) and the quick start's (focus on *Cancel*, then on the field).
- **The window rendered with both package sets**, in both theme variants: quick start, main window, after
  *Validate*, About. Outside the two random GUIDs, the only pixels that differ are the focus on About's *Close*.
- `dotnet list package --vulnerable --include-transitive`: nothing reported.

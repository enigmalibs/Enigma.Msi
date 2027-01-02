# FEATURE-8891-PHASE05 — Title bar buttons

## Summary

The title bar has three buttons before the window's own: the theme (a moon or a sun, for the theme a click brings),
*About* and *Settings*. Each has a tooltip and a name for a screen reader, and waits while a dialog or a build is open.
The command bar lost its own *About* button, and its message about an incomplete package now ends in an ellipsis in a
narrow window instead of running under that button.

## Files/modules touched

- Modified: `Views/MainWindow.axaml`, `Views/PackagePage.axaml`, `ViewModels/MainWindowViewModel.cs`,
  `ViewModels/SettingsPageViewModel.cs`, `Services/IMainWindowDialogs.cs` (a comment)
- Created tests: `Views/TitleBarTests.cs`
- Modified tests: `ViewModels/MainWindowViewModelTests.cs`, `ViewModels/SettingsPageViewModelTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-8891.md`
- Created: `docs/done/FEATURE-8891-PHASE05.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Documentation sweep:** the guide and the README still place *About* in the command bar. PHASE06 corrects both.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Whose the theme and *About* commands are | The settings page's ViewModel, which the title bar binds to | One command each, so the page and the title bar cannot disagree |
| The theme button's icon | The theme that a click brings, as the tooltip says | The same as in the sibling apps |

## Build/test evidence

Against the baseline in `FEATURE-8891-PHASE01.md`:

- Build: **0 warnings, 0 errors**. Library suite: 141, 0 failed, 1 skipped.
- Desktop suite: **356**, 0 failed. New: the three buttons clicked with the mouse in the app's own window, the theme
  from *System* too, the page and the title bar in agreement, and the buttons under a dialog and a build.
- The real app, drawn by Skia, in both themes and in the smallest window. The theme button wrote `settings.json`.

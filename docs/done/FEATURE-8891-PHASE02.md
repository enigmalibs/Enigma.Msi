# FEATURE-8891-PHASE02 — The form becomes a page

## Summary

The form, its command bar and the two panes beside it are a page of their own, `PackagePage`, with the ViewModel
that was the window's (`PackagePageViewModel`, renamed). The window keeps what is a window's: the title, the status
line and the three hosts. Its new, small `MainWindowViewModel` holds the page and *About*. Nothing changes on screen.

## Files/modules touched

- Renamed: `ViewModels/MainWindowViewModel.cs` → `PackagePageViewModel.cs`, and its tests likewise
- Created: `Views/PackagePage.axaml(.cs)`, `ViewModels/MainWindowViewModel.cs`, and in the tests `TestViewModels.cs`,
  `Views/PackagePageTests.cs`, `ViewModels/MainWindowViewModelTests.cs`
- Modified: `Views/MainWindow.axaml(.cs)`, `ServiceCollectionExtensions.cs`, `Services/IMainWindowDialogs.cs` (comments),
  `tests/…/Views/MainWindowTests.cs`, `docs/done/FEATURE-8891-PHASE01.md` (a correction), the roadmap and the plan
- Created: `docs/done/FEATURE-8891-PHASE02.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- The command bar's *About* button reaches the window's ViewModel through the visual tree. PHASE05 removes it.
- **Documentation sweep:** nothing to change. No document describes the two ViewModels as they are today.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| `IMainWindowDialogs` | Keeps its name | Both ViewModels use it, and every dialog still opens in the main window |
| The window's title and status line | Stay properties of the page's ViewModel | They say which profile is open and what happened to it |

## Build/test evidence

Against the baseline in `FEATURE-8891-PHASE01.md`:

- Build: **0 warnings, 0 errors**. Library suite: 141, 0 failed, 1 skipped.
- Desktop suite: **312**, 0 failed. Three tests are new; the others moved with the code they cover.
- The window drawn by Skia before and after: the only pixels that differ are the two random GUIDs.
- With real mouse clicks: *Validate* in both themes, its notification, and *About*.

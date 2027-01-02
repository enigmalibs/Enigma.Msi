# FEATURE-8891-PHASE06 — Shell settings section

## Summary

The settings page has a *Shell* card: a switch each for the title bar's icon, title and three buttons and for the
status bar, and a list each for the navigation bar's side, its entries and the window's corner radius. A choice shows
at once, and is there after a restart. The corners' row is there on Linux only, where the app draws the frame.

A look at the app on a real X server also corrected the window's size on Linux, which PHASE03 had made 80 too large
each way.

## Files/modules touched

- Created: `Settings/ShellSettings.cs`, `Settings/NavigationSide.cs`, `Settings/NavigationDisplay.cs`,
  `ViewModels/ShellSettingsViewModel.cs`, `Views/ShellConverters.cs`
- Modified: `Settings/AppSettings.cs`, `Settings/AppSettingsStore.cs`, `ViewModels/SettingsPageViewModel.cs`,
  `Views/MainWindow.axaml`, `Views/MainWindow.axaml.cs`, `Views/SettingsPage.axaml`
- Created tests: `Views/ShellSettingsTests.cs`
- Modified tests: `Settings/AppSettingsStoreTests.cs`, `Views/MainWindowTests.cs`
- Modified: `README.md`, `docs/guides/desktop-app.md`, `docs/done/FEATURE-8891-PHASE03.md`, `docs/roadmap.md`,
  `docs/plan/FEATURE-8891.md`
- Created: `docs/done/FEATURE-8891-PHASE06.md`

## Deviations & follow-ups

- **No deviation from the plan**, apart from the corrected size.
- With a wide navigation bar on a side (*Small icons and names*), the form is narrow in the smallest window. It stays
  usable, and the splitter moves.
- **Documentation sweep:** the guide describes the window, the package's page and the settings; the README has the
  window, and *About* is no longer in the command bar.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The names in the settings file | The app's own, not the control library's | A package that renames a mode must not break a user's file |
| A radius out of range in the file | The nearest allowed one | The rest of the file is good; an unknown name or number for a side still gives the defaults |
| Every title bar button switched off | Allowed | The navigation bar always leads to the settings |

## Build/test evidence

Against the baseline in `FEATURE-8891-PHASE01.md`:

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: **385**, 0 failed. New: each setting changed on the page in
  the app's own window, all of them after a restart, and damaged or partial settings files.
- The real app drawn by Skia: the page in both themes and in the smallest window, the bar at the top with large icons
  and names, and on the right with everything else off.
- **The real app on a real X server** (Xwayland in a virtual compositor): rounded corners, shadow, and a page of
  1248×844 that the window manager does not let go under 948×644.

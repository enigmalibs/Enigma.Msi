# FEATURE-8891-PHASE04 — Navigation bar and settings page

## Summary

The window has a navigation bar on its left, with small icons and tooltips: *Package*, and *Settings* at its foot.
The settings page has the theme (System, Light, Dark) and a row for *About*. The theme is kept in
`%APPDATA%\Enigma.Msi\settings.json` (`~/.config/Enigma.Msi/settings.json` on Linux) and is applied before the window
shows. Each page is created once, so the form comes back as it was left.

## Files/modules touched

- Created: `Settings/` (`AppSettings`, `AppTheme`, `IAppSettingsStore`, `AppSettingsStore`, `CurrentSettings`),
  `Services/IThemeService.cs`, `ThemeService.cs`, `IPageNavigator.cs`, `PageNavigator.cs`,
  `ViewModels/SettingsPageViewModel.cs`, `SettingOption.cs`, `Views/SettingsPage.axaml(.cs)`
- Created tests: `TestShell.cs`, `InMemorySettingsStore.cs`, `Settings/AppSettingsStoreTests.cs`,
  `Settings/CurrentSettingsTests.cs`, `ViewModels/SettingsPageViewModelTests.cs`, `Views/NavigationTests.cs`
- Modified: `App.axaml.cs`, `ServiceCollectionExtensions.cs`, `Services/UnhandledErrorSource.cs`,
  `Views/MainWindow.axaml(.cs)`, `tests/…/Views/MainWindowTests.cs`, the roadmap and the plan
- Created: `docs/done/FEATURE-8891-PHASE04.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- An app that reads a settings file from a later version uses the defaults, and its next change replaces that file.
- **Documentation sweep:** the remark in `ServiceCollectionExtensions` that explained why the app has no navigation
  service is gone. The guide and the README follow in PHASE06.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Who knows the entries and the pages | A seam of its own, `IPageNavigator` | The app's ViewModels name no control, and a `NavigationItem` is one | The entries in `MainWindowViewModel`, as in Enigma.HardCopy |
| How the tests get the window | `App.CreateMainWindow` is public, and the tests run it over a settings store in memory | They test the real composition and never touch the user's settings | A second composition in the tests |
| A page that fails | Reported as `UnhandledErrorSource.Navigation` | The log then says where it comes from | One of the three existing sources |
| The window's width | 48 more, for the size and the smallest size | The bar takes 44 of it, so the form keeps its room | The old width |

## Build/test evidence

Against the baseline in `FEATURE-8891-PHASE01.md`:

- Build: **0 warnings, 0 errors**. Library suite: 141, 0 failed, 1 skipped.
- Desktop suite: **347**, 0 failed. New: the file in every broken state, the settings in use, the theme, and the two
  pages in the app's own window, used with the mouse: the form after a visit to the settings, the theme after a
  restart, a page that fails, a build overlay that covers the bar.
- The real app, drawn by Skia: both pages, both themes, and the smallest window.

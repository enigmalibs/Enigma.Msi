# FEATURE-8891 — Enigma shell window

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-02-enigma-shell-window

## Objective

The desktop app runs in the `ShellWindow` of Enigma.Avalonia.Desktop 1.6.0. Its title bar has the icon and the
title on the left and, on the right, a button for the theme, one for *About* and one for the settings. The
navigation bar is on the left, with small icons and tooltips, and the status line is the shell's. A new settings
page has a *Shell* section where the user changes all of that, and it is kept between runs.

## Context & constraints

- `MainWindow` is a plain `Window` that lays out the command bar, the form, the *Problems* and *Build log* panes,
  the status line and the three dialog hosts itself. `MainWindowViewModel` is that form's ViewModel.
- The app has no navigation, no settings page and no stored setting. It follows the system's theme.
- **No menu bar exists.** The command bar is a row of buttons that act on the package.
- `UnhandledErrorDialogService` waits on the window's dialog host and on its overlay host. The shell has both
  (`DialogHost`, `OverlayHost`), in the order this app needs: the build overlay above a dialog.
- The library draws the window's corners and its shadow on X11 only. The shadow takes 40 px on each side, inside
  the window's own size. On Windows and macOS the frame is the system's.
- The library is built on Avalonia 12.1.4 and runs here on 12.2.2. Its notes say that the shell has never been run
  on Windows or macOS.
- Enigma.HardCopy, Enigma.Draw, Enigma.Backup, Enigma.WorkTracker and Enigma.GitClient have made the same change
  on 2027-01-02. This plan follows their shape, and the Enigma.Avalonia showcase.

## Decisions

- The shell's settings and the theme live in one `settings.json`, each with a default.
- One object holds the settings in use and writes them. The page, the title bar and the window all follow it.
- The app's own enums name the sides and the displays in the file, not the library's types.
- The shell follows an `INavigationService`. The two pages are created once and kept, so the form, its expanders
  and its scroll positions survive a visit to the settings.

## PHASE01 — Enigma.Avalonia.Desktop 1.6.0

**Status:** DONE

1. `Directory.Packages.props`: 1.4.0 → 1.6.0, and the comment above it.
2. Correct whatever the new version breaks or makes wrong.

**Acceptance criteria**

- No warning and no failing test that the baseline does not have.
- The window and its dialogs, rendered before and after, show no defect of the new editors' look.

## PHASE02 — The form becomes a page

**Status:** DONE

1. `MainWindowViewModel` → `PackagePageViewModel`, without *About*. The command bar, the form and the two panes go
   to `Views/PackagePage`, with the code that keeps the log at its end.
2. A new `MainWindowViewModel` for what is the window's: the title, the page, *About*.
3. The tests follow: the page's with the page, the window's with the window.

**Acceptance criteria**

- Nothing the user sees or does changes.
- The window holds the page, the status line and the hosts, and nothing of the form.

## PHASE03 — Shell window and status bar

**Status:** DONE

1. `MainWindow` is a `ShellWindow`: the icon and the title in its title bar, a corner radius of 6.
2. The status line is a `ShellStatusBar`.
3. The hosts are the shell's: `App` registers them, and `UnhandledErrorDialogService` waits on them.
4. On Linux the window's size and its smallest size make room for the shadow.
5. Tests: the title bar, the status bar, the hosts, no right panel, no menu bar.

**Acceptance criteria**

- The title bar shows the icon and the title, which follows the open profile. The status bar shows the message.
- Every dialog, the build card and the notifications open in the new window, and an error during a build still
  waits for its end.
- The window is looked at in both themes.

## PHASE04 — Navigation bar and settings page

**Status:** DONE

1. `Settings/`: `AppSettings` with the theme, the store (`settings.json`), and the one holder of the settings in use.
2. `IThemeService`, which applies a theme and says which one is on screen. `App` applies the stored one before the
   window shows.
3. `SettingsPage`: *Theme* (System, Light, Dark) and *About*.
4. The navigation bar through `AddNavigationBar` with the service: left, `SmallIconWithTooltip`, *Package* and, in
   the footer, *Settings*. A page that cannot be created reaches the unhandled-error dialog.
5. Tests: the store's failures, the theme, both pages through the real window.

**Acceptance criteria**

- The form, its expanders and its scroll position are as they were after a visit to the settings.
- A theme chosen on the page shows at once and after a restart.
- A settings file that is missing, unreadable, malformed or from a later version gives the defaults and a log line,
  never an error.
- Each entry of the bar has its name as tooltip and for a screen reader.

## PHASE05 — Title bar buttons

**Status:** TODO

1. Theme, *About* and *Settings*, in this order, as `ShellTitleBarButton`s with a tooltip and an accessible name.
2. The command bar loses its own *About* button.
3. Tests for the three buttons, from the *System* theme too.

**Acceptance criteria**

- Each button does what it says, and waits while a dialog or a build is open.
- A theme chosen in one place is the one shown in the other.

## PHASE06 — Shell settings section

**Status:** TODO

1. `ShellSettings`: the icon, the title, the three buttons, the status bar, the side and the display of the
   navigation bar, the corner radius, with defaults and validation.
2. The window follows them, at start and while it runs.
3. A *Shell* card on the settings page with a row for each. The corners' row on Linux only.
4. Tests in the real window. `README.md` and `docs/guides/desktop-app.md`.

**Acceptance criteria**

- Every setting can be changed on the page, shows its effect at once, and is there after a restart.
- A file without the new keys gives the defaults of this plan.
- The page is looked at in both themes.

## Out of scope

- The shell's right panel and its menu bar.
- The size and the place of the window, which are not remembered today either.
- A button that resets the settings.
- Rounded corners on Windows: the library cannot draw them yet.
- Running the window on Windows, which the release lists as owed.

## Beyond the draft

| Dimension | Resolution |
|---|---|
| Security & authorisation | Not applicable: no credential and no access path changes |
| Input validation | The settings file is checked on load: version, enum values, radius brought into 0–16 |
| Performance | The pages are created once; the settings are one small file, written at a change |
| Concurrency | Settings are read and changed on the UI thread only |
| Errors & resilience | The store never throws: the defaults, or a dropped save, and a log line |
| UX edge cases | A long title, a maximised window, a bar at the top or the bottom, an open dialog, a running build |
| Accessibility | Names on every button and entry. Title bar buttons are no tab stops, so the settings page has *About* and the theme too |
| Observability | Settings and navigation failures are logged |
| Data migration | None: the settings file is new, and `.msipkg.json` is untouched |
| Deployment | No new file is shipped; the settings are per user, outside the install folder |
| Licensing | No new package |
| Testing | Headless tests for each criterion, plus rendered windows |
| Documentation | README and the desktop-app guide in PHASE06, the release notes in `FEATURE-0DFA` |

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Is the command bar the "menu bar" of the request? | No: it goes to the package's page | It is buttons that act on the package, and *Build* on the settings page would act on a form nobody sees. Enigma.GitClient kept its own strip in the page too | The shell's menu row; a real menu, which would put *Build* one level down |
| What the navigation bar holds | *Package*, and *Settings* in its footer | The only two places of the app | *Problems* and *Build log* as pages: they are read beside the form |
| The two panes on the right | They stay in the page | The request forbids the shell's right panel | `AddRightPanel` |
| A ViewModel per page | The form's ViewModel is renamed, and the window gets its own | The window's state is not the form's | One ViewModel for the window, the form and the settings |
| The theme button | Brings the opposite of what is on screen, saved as Light or Dark | The request asks for a light/dark switch; *System* stays on the page | A cycle of three, whose next step an icon cannot show |
| The command bar's *About* | Moved to the title bar, with a row on the settings page | Two buttons on screen would do the same; the row keeps it for the keyboard, and when the title bar's is hidden | Keeping both |
| What can be customised | Icon, title, each button, status bar, side and display of the navigation bar, corners | "All that" in the request | The navigation bar only |
| Corner radius | 6, from 0 to 16, offered on Linux only | Relatively small, as asked; the library's own default is 8. Elsewhere it changes nothing | 8; a custom frame on Windows |
| How the radius is chosen | A list of the allowed values | Nothing invalid can be typed, and every allowed value is shown | An `IntEditor`, which writes at each keystroke and has no range |
| Text fields | No work item | Every field of the form and of the quick start is an Enigma editor already. The one `TextBox` left is the error dialog's read-only details, a view all Enigma apps share | Changing it here alone |
| Where the settings are | `%APPDATA%\Enigma.Msi\settings.json`, `~/.config/Enigma.Msi/settings.json` on Linux | The place the sibling apps use | Beside the log, in the local application data |

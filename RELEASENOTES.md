# Release notes

Release notes for both artifacts of this repository: the **Enigma.Msi.Desktop** application, released as an
MSI installer, and the **Enigma.Msi** library it is built on, which is **not published anywhere** — it is
consumed in-repo by `ProjectReference` and stays at 1.0.0. The two version independently — they coincided
at 1.0.0 for the first release and part from 1.1.0 onwards. Newest release first.

| Artifact | Current version |
|---|---|
| Enigma.Msi.Desktop (application, MSI) | **1.12.0** |
| Enigma.Msi (library, in-repo) | **1.0.0** |

The sections below are the record of each release as it was made, and are not rewritten: the earlier ones
describe the library as a NuGet package, which it no longer is — and, as it turned out, never was, since
no version of it was ever pushed to a feed.

## 1.12.0 — Enigma.Msi.Desktop

An **application-only release** with a new window and a settings page. The form, the quick start, *Validate* and
*Build* work as before. **The library remains at 1.0.0 and is not re-released.** The `.msipkg.json` format
(`schemaVersion` 1) is unchanged, so profiles saved by 1.0.0 to 1.11.0 open in 1.12.0 with no migration.

### New

- **The window draws its own title bar**, with the app's icon, the open profile's name and three buttons: the
  light or dark theme, *About* and the settings. *About* is no longer at the right of the command bar.
- **A navigation bar** on the left, with *Package*, where the app opens, and *Settings*. The form is as you left
  it when you come back to it.
- **A settings page.** Every choice takes effect at once and is kept for the next start:
  - the theme: *System*, as before, *Light* or *Dark*;
  - a *Shell* section for what is around the page: the title bar's icon, title and buttons, the side and the
    entries of the navigation bar, and the status bar. On Linux, also the radius of the window's corners.

  The settings are in `%APPDATA%\Enigma.Msi\settings.json` (`~/.config/Enigma.Msi/settings.json` on Linux).
- **Rounded corners and a shadow on Linux**, where the app now draws the window's frame. On Windows
  the system draws it, as for any other window.

### Fixed

- **The message about an incomplete package is shortened in a narrow window**, where it ran under the *About*
  button.

### Upgrading from 1.11

- **An Enigma Msi 1.11.0 (or 1.7.0 to 1.10.0) installed from its MSI is upgraded in place.** The upgrade code is
  unchanged, so *Installed apps* lists one Enigma Msi, at 1.12.0, in the same folder and with the same
  shortcuts.
- The installer is built the same way. `packaging/windows/buildmsi.ps1` reads the version from the app's
  `<Version>` and writes `artifacts\Enigma.Msi.1.12.0.msi`.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.12.0 in **both** directions.
- **The library and the worker are unchanged.** The library is still 1.0.0, consumed in-repo by
  `ProjectReference`. The app's own installer is still built by the 1.7.0 copy of the worker in
  `packaging/windows/Enigma.Msi.Worker/`, which is never installed.
- **Dependencies:** Enigma.Avalonia.Desktop 1.4.0 → 1.6.0. Nothing else moved.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.11.0 — Enigma.Msi.Desktop

An **application-only release** that brings every package the app is built on to its latest version. The one
change you can notice is that the dialogs now work from the keyboard. **The library remains at 1.0.0 and is
not re-released.** The `.msipkg.json` format (`schemaVersion` 1) is unchanged, so profiles saved by 1.0.0 to
1.10.0 open in 1.11.0 with no migration.

### Fixed

- **Enter and Escape answer the question before a package is replaced, and close the messages about a failure.**
  Both keys were ignored, because the keyboard stayed with the window behind the dialog. These dialogs now
  open on their main button. For the question that is *No*, so pressing Enter by mistake keeps the package.
- **Enter closes the About dialog**, as Escape already did.
- **The keyboard goes back where it was when a dialog closes.** After the quick start or About, nothing in the
  window had the focus.

### Upgrading from 1.10

- **An Enigma Msi 1.10.0 (or 1.7.0 to 1.9.0) installed from its MSI is upgraded in place.** The upgrade code is
  unchanged, so *Installed apps* lists one Enigma Msi, at 1.11.0, in the same folder and with the same
  shortcuts.
- The installer is built the same way. `packaging/windows/buildmsi.ps1` reads the version from the app's
  `<Version>` and writes `artifacts\Enigma.Msi.1.11.0.msi`.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.11.0 in **both** directions.
- **The library's code is unchanged.** It is still 1.0.0, consumed in-repo by `ProjectReference`, and targets
  `netstandard2.0` and `net10.0`. Its `netstandard2.0` build now references System.Text.Json 11.0.1.
- **The worker beside the app builds MSIs with WixSharp 2.15.1.** Its code is unchanged. The app's own installer
  is still built by the 1.7.0 copy in `packaging/windows/Enigma.Msi.Worker/`, which is never installed.
- **Dependencies:**
  - Avalonia, with its Desktop, Fluent theme and Inter font packages, 12.1.4 → 12.2.2;
  - Enigma.Avalonia.Desktop 1.3.0 → 1.4.0, which no longer brings Enigma.Core and BouncyCastle.Cryptography;
  - Enigma.Icons.Avalonia 1.0.0 → 1.1.1;
  - Microsoft.Extensions.Hosting 10.0.16 → 11.0.1;
  - System.Text.Json 10.0.16 → 11.0.1. The app now carries it, where it used the one of the .NET runtime;
  - WixSharp_wix4 2.14.2 → 2.15.1.

  On the test side, Avalonia.Headless 12.1.4 → 12.2.2. Nothing is held back.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.10.0 — Enigma.Msi.Desktop

An **application-only release** that fixes what a code review of the whole solution found. The installed app
now keeps a log, files and builds that fail are explained instead of ending in the unexpected-error dialog,
and the window stays responsive during file access and long builds. **The library remains at 1.0.0 and is not
re-released.** The `.msipkg.json` format (`schemaVersion` 1) is unchanged, so profiles saved by 1.0.0 to 1.9.0
open in 1.10.0 with no migration.

### Fixed

- **The installed app writes its log.** It went beside the executable, where a standard user cannot create a
  file under Program Files, so nothing was recorded. It is now written to
  `%LOCALAPPDATA%\Enigma.Msi\logs` (`~/.local/share/Enigma.Msi/logs` on Linux), and its size is limited.
- **Build and Validate are available again at once.** Both stayed disabled until the notification with
  their outcome was closed.
- **A profile that cannot be opened or saved is explained in plain words**, not with the system's or the JSON
  parser's own message. That one is in the log.
- **A long build log no longer slows the window down.** The log pane draws only the lines in view, and a line
  wider than the pane can be scrolled to instead of being cut off.
- **A slow disk no longer freezes the window.** Opening and saving a profile blocked it for as long as a
  network share or a sleeping drive took to answer.
- **Opening a damaged profile leaves the form alone.** A profile with a `null` section, such as
  `"install": null`, ended in the unexpected-error dialog with half of it loaded over the open package, and
  the next *Save* could write that mix to the open file. It is now refused with *Could not open the
  profile*.
- **A build that cannot start says why.** When the temporary folder could not be written, or Windows refused
  to start the worker, the app showed the unexpected-error dialog. Both are now reported as a failed build,
  in the log and in the notification.
- **Copying the details of an error no longer causes a second one.** When another program holds the clipboard,
  the *Copy details* button says that it could not copy.
- **The MSI file name is checked by Windows' rules on Linux too.** *Validate* and the quick start accepted
  names such as `sub\Widget` or `a:b` there, and the profile failed only when it was built on Windows.

### Changed

- **New, Open, Save, Save as and Quick start wait for the file.** They are disabled while a profile is being
  read or written, so none of them can change the package under a save that has not finished.
- **The log says what worked too.** Each profile opened or saved and each build finished or cancelled leaves
  one line, a build that could not start leaves a warning, and an error that closes the app is marked as
  critical.
- **A defect in the worker exits with `2`, not `1`.** A script that runs `Enigma.Msi.Worker.exe build` can
  tell it from a package that does not build. When the MSI build itself fails, the whole exception, stack
  trace included, is now in the build log.
- **The icon of the *Something went wrong* dialog takes the theme's warning colour.**

### Security

- System.Text.Json is updated to 10.0.16, which fixes two denial-of-service vulnerabilities
  (CVE-2026-128145 and CVE-2026-136570). The worker beside the app reads profiles with it.

### Upgrading from 1.9

- **An Enigma Msi 1.9.0 (or 1.7.0 or 1.8.0) installed from its MSI is upgraded in place.** The upgrade code is
  unchanged, so *Installed apps* lists one Enigma Msi, at 1.10.0, in the same folder and with the same
  shortcuts.
- A log that an earlier version could write beside its executable stays where it is.
- The installer is built the same way. `packaging/windows/buildmsi.ps1` reads the version from the app's
  `<Version>` and writes `artifacts\Enigma.Msi.1.10.0.msi`.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.10.0 in **both** directions.
- **The library keeps its version, but its code changed with the app.** It is still 1.0.0, consumed in-repo by
  `ProjectReference`, and targets `netstandard2.0` and `net10.0`:
  - `MsiFileNameRules` is new. It holds the rules for the MSI file name.
  - `MsiBuildService` takes an optional `IMsiPackageValidator`.
  - A temporary folder that cannot be written and a worker that cannot be started are now failed results, not
    exceptions.
- **The worker changed too**, and the installer puts the new one beside the app. The installer itself is
  still built by the 1.7.0 copy in `packaging/windows/Enigma.Msi.Worker/`, which is never installed.
- **Dependencies:**
  - System.Text.Json and Microsoft.Extensions.Hosting 10.0.14 → 10.0.16;
  - NLog.Extensions.Logging 6.2.2 → 6.3.0;
  - PolySharp 1.16.0 → 1.17.1, at compile time only.

  On the test side, xunit.v3 is now 4.0.4, and Microsoft.Testing.Extensions.CodeCoverage 18.12.0 replaces
  coverlet.collector.
- **Held back:**
  - Avalonia 12.2.2 is out, but the Avalonia set stays at 12.1.4 together with Enigma.Avalonia.Desktop 1.3.0,
    which is built against it.
  - WixSharp stays at 2.14.2. 2.15.1 is out, and it needs a real MSI build to be proven.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.9.0 — Enigma.Msi.Desktop

An **application-only release** with a larger icon. **The library remains at 1.0.0 and is not
re-released.** Nothing else in the app changes. The validator, the build client, the worker protocol and
the `.msipkg.json` format (`schemaVersion` 1) are untouched, so profiles saved by 1.0.0 to 1.8.0 open in
1.9.0 unchanged, with no migration.

### Changed

- **The icon fills its frame.** It is the same taped cube on a transparent background, now drawn about a
  quarter larger, so it reaches the edges of the icon instead of leaving a wide margin. The small sizes
  were redrawn on the pixel grid, so they are sharper. It appears wherever the app shows an icon:
  - the executable, the window and the taskbar;
  - the shortcuts and the *Installed apps* entry;
  - the About dialog;
  - the Linux launcher.

  It has the same ten sizes as before, 16 to 256 px, and the same file names
  (`src/Enigma.Msi.Desktop/Assets/appicon.ico`, `src/Enigma.Msi.Desktop/Assets/logo.png`,
  `packaging/linux/icons/`).

### Upgrading from 1.8

- **An Enigma Msi 1.8.0 (or 1.7.0) installed from its MSI is upgraded in place.** The upgrade code is
  unchanged, so *Installed apps* lists one Enigma Msi, at 1.9.0, in the same folder and with the same
  shortcuts.
- The installer is built the same way. `packaging/windows/buildmsi.ps1` reads the version from the app's
  `<Version>` and writes `artifacts\Enigma.Msi.1.9.0.msi`.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.9.0 in **both** directions.
- **The library is unchanged.** It is still 1.0.0, consumed in-repo by `ProjectReference`, and targets
  `netstandard2.0` and `net10.0`. The worker that builds the installer,
  `packaging/windows/Enigma.Msi.Worker/`, is still the 1.7.0 copy, because the worker has not changed
  since then.
- **No dependency moved.** Avalonia 12.1.5 is out, but the Avalonia set stays at 12.1.4 together with
  Enigma.Avalonia.Desktop 1.3.0, which is built against it.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.8.0 — Enigma.Msi.Desktop

An **application-only release** with a new icon and a one-command Windows installer build. **The library
remains at 1.0.0 and is not re-released.** Nothing else in the app changes. The validator, the build
client, the worker protocol and the `.msipkg.json` format (`schemaVersion` 1) are untouched, so profiles
saved by 1.0.0 to 1.7.0 open in 1.8.0 unchanged, with no migration.

### Added

- **One command builds the installer.** `packaging/windows/buildmsi.ps1` (or `buildmsi.bat` from a cmd
  prompt) works in three steps:
  1. It cleans the repository with `git clean -dxf`, which deletes every file git does not track.
  2. It publishes the app with `publish.ps1`.
  3. It builds `artifacts\Enigma.Msi.X.Y.Z.msi`, beside the `Enigma.Msi.X.Y.Z.msipkg.json` profile it
     was built from. `X.Y.Z` is the app's `<Version>`.

  It checks for `git`, the .NET 10 SDK and the WiX CLI before it cleans anything.
- **A vendored worker.** `packaging/windows/Enigma.Msi.Worker/` holds the worker CLI as released with 1.7.0,
  the same copy every Enigma app carries. That copy builds the installer. The worker the installer puts
  beside the app is still the one built from `src/`. The copy's README says where it came from and how to
  refresh it.

### Changed

- **A new application icon, without the tile.** The taped cube now stands on a transparent background
  instead of a dark rounded tile. It appears wherever the app shows an icon:
  - the executable, the window and the taskbar;
  - the shortcuts and the *Installed apps* entry;
  - the About dialog;
  - the Linux launcher.

  It has the same ten sizes as before, 16 to 256 px.
- **The installer is "Enigma Msi".** That is the MSI's product name, its install folder
  (`%ProgramFiles%\Enigma Msi`) and its desktop and program-menu shortcuts. The file is
  `Enigma.Msi.X.Y.Z.msi`. It carries the upgrade code of the installed 1.7.0. Inside the app, the name is
  still `Enigma.Msi`.
- **The MSI is uncompressed** (`None`), so it builds in seconds. It is about 74 MB.
- **No committed profile per release.** The runbook's profile clone rule is retired, because
  `buildmsi.ps1` writes the profile on every build. `msiProfiles/` keeps the profiles of the 1.0.0 to
  1.7.0 dogfood MSIs as their record.

### Upgrading from 1.7

- **An Enigma Msi 1.7.0 installed from its MSI is upgraded in place.** *Installed apps* lists one Enigma Msi,
  at 1.8.0, in the same folder and with the same shortcuts.
- **An MSI built from a committed `msiProfiles/` profile** carries another upgrade code
  (`3405046f-527a-439e-a22f-866247dc8314`). Such an install is named "Enigma.Msi.Desktop" and sits in
  `%ProgramFiles%\Enigma.Msi`. 1.8.0 would install beside it, so uninstall it first.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.8.0 in **both** directions.
- **The library is unchanged.** It is still 1.0.0, consumed in-repo by `ProjectReference`, and targets
  `netstandard2.0` and `net10.0`.
- **No dependency moved.** Avalonia 12.1.5 is out, but the Avalonia set stays at 12.1.4 together with
  Enigma.Avalonia.Desktop 1.3.0, which is built against it.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.7.0 — Enigma.Msi.Desktop

An **application-only release** that brings the app to the baseline every Enigma app shares. It starts
straight on its window, its About dialog is the shared one, an unexpected error no longer closes it, and it
can be published and installed on Linux. **The library remains at 1.0.0 and is not re-released.** Its one
change is that it drops its `net8.0` target (see *Compatibility*). The validator, the build client, the
worker protocol and the `.msipkg.json` format (`schemaVersion` 1) are untouched, so profiles saved by 1.0.0
to 1.6.0 open in 1.7.0 unchanged and there is no migration.

### Added

- **A safety net for unexpected errors.** An error nothing else handles no longer closes the app. It is
  logged to `Enigma.Msi.Desktop.log` beside the executable and shown in a **Something went wrong** dialog.
  The dialog says the app is still running and gives the error's message. A collapsed **Details** section
  holds the type, message and stack trace for a bug report, with a **Copy details** button.
  - Several errors in a row share one dialog ("1 more error occurred.").
  - The same error is not shown again for a minute after you close it.
  - The dialog waits for any other dialog, or a running build, to finish first.
  - A failure to start, which no dialog could report, is written to the log.
- **The icon as a file.** `app.ico` is written beside `Enigma.Msi.Desktop.exe` in the build output, in the
  publish folder and so in the installed folder. Shortcuts and launchers can point at it.
- **Publish scripts.** `packaging/windows/publish.ps1` and `publish.bat` publish the app for `win-x64`, and
  `packaging/linux/publish.sh` for `linux-x64`. Each is a Release, ReadyToRun build that runs on an
  installed .NET 10 runtime, and each runs from any directory.
- **Linux install and uninstall.** `packaging/linux/install.sh` installs the app for the current user, with
  no root, in the XDG directories, with a launcher entry, an `enigma-msi` command and the icon.
  `uninstall.sh` removes exactly that. On Linux the app opens, edits, validates and saves profiles.
  **Building the MSI still needs Windows.**

### Changed

- **No splash screen.** The app opens straight on its main window.
- **The About dialog is the one every Enigma app shares.** It shows the logo, the name, `Version X.Y.Z`,
  the `Build <sha>` the app was cut from (selectable, for a bug report) and the copyright, with a single
  **Close**. The tagline, the author line, the repository URL and the **View on GitHub** button are gone.
- **ReadyToRun.** The installer now packages the ReadyToRun publish, so the app starts faster. Its own
  assemblies are larger.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.7.0 in **both** directions.
- **The library's public surface is unchanged.** It is still 1.0.0 and still consumed in-repo by
  `ProjectReference`. It now targets `netstandard2.0` and `net10.0`: **`net8.0` is dropped** ahead of its end
  of support on 10 November 2026. Every consumer in this repository is `net472` or `net10.0`.
- **Dependencies moved to their latest versions:**
  - Avalonia 12.1.4, together with Enigma.Avalonia.Desktop 1.3.0;
  - Microsoft.Extensions.Hosting and System.Text.Json 10.0.14;
  - NLog 6.2.2;
  - WixSharp_wix4 2.14.2.

  On the test side, xunit.v3 is now 4.0.2, coverlet.collector 10.1.0 and NSubstitute 6.2.0.
  Avalonia.Headless.XUnit, which does not support xunit.v3 4, is replaced by a fixture of the suite's own.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.6.0 — Enigma.Msi.Desktop

An **application-only release** that gives the app a new look: a new icon and a new logo. **The library
remains at 1.0.0 and is not re-released.** Nothing else changes. The validator, the build client, the
worker protocol and the `.msipkg.json` format (`schemaVersion` 1) are untouched, so profiles saved by
1.0.0 to 1.5.0 open in 1.6.0 unchanged and there is no migration.

### Changed

- **A new application icon.** It appears wherever the app shows an icon: the executable, the window and
  the taskbar, the Start menu and desktop shortcuts, and the Control Panel entry. It has ten sizes from
  16 to 256 px, up from seven. The new 20, 40 and 96 px sizes keep it sharp at 125 % and 150 % display
  scaling.
- **A new logo.** The splash screen and the About dialog show the same artwork.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.6.0 in **both** directions.
- **The library's public surface is unchanged.** It is still 1.0.0, still consumed in-repo by
  `ProjectReference`, and still multi-targets `netstandard2.0`, `net8.0` and `net10.0`.
- No dependency moved: every package holds at the version 1.5.0 shipped with.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.5.0 — Enigma.Msi.Desktop

An **application-only release** with one fix and one changed default. The fix: the app builds MSIs when it
is installed under Program Files. The changed default: a new package builds fast. **The library remains at
1.0.0 and is not re-released.** Its one change is the default value of `MsiPackage.Compression`, described
below. The validator, the build client, the worker protocol and the `.msipkg.json` format
(`schemaVersion` 1) are untouched, so profiles saved by 1.0.0 to 1.4.0 open in 1.5.0 unchanged and there is
no migration.

### Fixed

- **An app installed under Program Files can build MSIs.** The `net472` worker packages the installer's
  managed UI from a `worker\.wixsharp\` folder. Until now WixSharp created that folder on the first build.
  A per-machine install is read-only to a standard user, so every build failed with
  `UnauthorizedAccessException: Access to the path '…\worker\.wixsharp' is denied.` The folder is now
  produced when the app is built and ships inside its MSI, so nothing is written beside the worker at run
  time. Installs of 1.0.0 to 1.4.0 are fixed by installing 1.5.0. Until then, building one MSI with the app
  run as administrator creates the folder.

### Changed

- **A new package builds uncompressed.** The default cabinet compression is now **`None`** instead of
  `High`: much faster builds and a larger MSI. It applies to a package started with *New*, at startup or
  from the quick start, and to `new MsiPackage()` in the library. Choose `High` under *Product* →
  *Compression* when the installer's size matters more.
- **Saved profiles are unaffected.** Every profile written by 1.0.0 to 1.4.0 states its compression level,
  so it opens with the level it was saved with. Only a hand-written `.msipkg.json` that leaves
  `compression` out changes meaning: it now builds at `None`. The format (`schemaVersion` 1) is unchanged.

### Compatibility

- No change to the `.msipkg.json` profile format. It is still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.5.0 in **both** directions. The one change in meaning is the one under
  *Changed*: a profile that leaves `compression` out now builds at `None`.
- **The library's public surface is unchanged.** It is still 1.0.0, still consumed in-repo by
  `ProjectReference`, and still multi-targets `netstandard2.0`, `net8.0` and `net10.0`. Only the default of
  `MsiPackage.Compression` moved, from `High` to `None`.
- The installed app holds six more files, the worker's seeded `.wixsharp\` folder.
- No dependency moved: every package holds at the version 1.4.0 shipped with.
- The app still targets **.NET 10.0** (`WinExe`) and is published framework-dependent for `win-x64`. It
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.4.0 — Enigma.Msi.Desktop

An **application-only release**, and a small one: the quick start shows the MSI file name it is about to
use, and lets it be changed before Apply rather than after. **The library remains at 1.0.0 and is not
re-released.** The model, the validator, the build client, the `net472` worker and the `.msipkg.json`
format (`schemaVersion` 1) are all untouched, so profiles saved by 1.0.0 to 1.3.0 open in 1.4.0 unchanged
and there is no migration.

### What's new

- **The quick start shows the MSI file name — eight answers, one of them pre-filled.** **MSI file name**
  sits directly under Version, with the `.msi` unit beside it, and **fills itself in as the application
  name and the version are typed**: characters a file name cannot hold are dropped, every run of spaces
  becomes a dot and the version is appended — `Enigma Msi` at `1.4.0` gives **`Enigma.Msi.1.4.0`**. It is
  an ordinary answer otherwise: **type a name of your own and it is left alone** from then on, whatever
  happens to the name and the version afterwards; empty the field and it follows them again from their
  next edit. Apply stays disabled while it is blank, holds an invalid character or ends in `.msi`, and the
  dialog says which. 1.3.0 derived the name silently, from the application name alone, at Apply — and fell
  back to `package` when nothing of the name survived; that fallback is gone, because the field is now in
  plain sight.
- **What a quick start names the installer has changed** — `Widget` at `2.1.0` now gives `Widget.2.1.0`
  where 1.3.0 gave `Widget`. **Saved profiles are unaffected:** `msiFilename` has always been a stored
  field, so whatever a 1.0.0 to 1.3.0 profile carries opens verbatim, and the main form's *MSI file name*
  field is the same plain field it always was.

### Compatibility

- No change to the `.msipkg.json` profile format — still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0, 1.1.0, 1.2.0, 1.3.0 and 1.4.0 in **both** directions.
- **The library's public surface is unchanged** — still 1.0.0, still in-repo by `ProjectReference`, still
  multi-targeting `netstandard2.0`, `net8.0` and `net10.0`.
- No dependency moved: every package holds at the version 1.3.0 shipped with.
- The app still targets **.NET 10.0** (`WinExe`), is published framework-dependent for `win-x64`, and
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.3.0 — Enigma.Msi.Desktop

An **application-only release**, and the one that settles what this repository publishes. The quick start
stops guessing where the `.msi` should go, the splash screen is down to what identifies the app, and the
**Enigma.Msi library stops being a NuGet package** — it was never published to a feed, and now it cannot
be. **The library remains at 1.0.0 and is not re-released.** The model, the validator, the build client,
the `net472` worker and the `.msipkg.json` format (`schemaVersion` 1) are all untouched, so profiles saved
by 1.0.0, 1.1.0 or 1.2.0 open in 1.3.0 unchanged and there is no migration.

### What's new

- **The quick start asks where the `.msi` goes — seven answers, not six.** **Output folder** sits
  immediately after Release folder, and is stated rather than derived: 1.2.0 silently used the release
  folder's *parent*, which was a reasonable guess and still only a guess. It is required — Apply stays
  disabled while it is blank — and otherwise unconstrained: an output folder **inside** the release folder
  is accepted, with a permanent hint and no warning. Its **Browse…** button is the one that is ungated,
  because unlike the icon and executable pickers (which open at the release folder and need one first) the
  output folder depends on nothing. A folder that does not exist yet is reported **once**, by the Problems
  pane on Validate — the dialog applies string and parse rules only and never touches the disk.
  **Saved profiles are unaffected:** `outputPath` has always been a stored field, so whatever a 1.0.0,
  1.1.0 or 1.2.0 profile carries opens verbatim.
- **A quieter splash screen.** It shows the logo, **Enigma.Msi** and `Version X.Y.Z` — and nothing else.
  The tagline and the author line are off it (both are still in **About**, which is unchanged), and the
  card is 420×260 with a subtler border. **Its behaviour is untouched:** about two seconds, dismissed
  immediately by any click or key press, still the only window on screen until the main one takes over.
- **The Enigma.Msi library is no longer packaged, and cannot be.** It is on no feed, no version of it ever
  was, and this release removes the machinery that suggested otherwise: the packaging metadata, the
  worker-payload pack target and `build/Enigma.Msi.targets` are deleted, and the project declares
  `IsPackable=false` plus a guard that makes an accidental `dotnet pack` **fail loudly** — on its own,
  `IsPackable=false` would make it a silent no-op. **Consume the library in-repo by `ProjectReference`**:
  clone the repository and reference `src/Enigma.Msi/Enigma.Msi.csproj`. Nothing about the build changed —
  `build/CopyWorkerOutput.targets` still copies the `net472` worker into `$(OutDir)worker/` beside each
  host, and is now the only mechanism that does.

### Compatibility

- No change to the `.msipkg.json` profile format — still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0, 1.1.0, 1.2.0 and 1.3.0 in **both** directions.
- **The library's public surface is unchanged** — the `MsiPackage` model, `IMsiPackageValidator`,
  `MsiPackageJson` and `IMsiBuildService` are exactly what 1.0.0 shipped; only its packaging is gone. It
  still multi-targets `netstandard2.0`, `net8.0` and `net10.0`.
- The app still targets **.NET 10.0** (`WinExe`), is published framework-dependent for `win-x64`, and
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.

## 1.2.0 — Enigma.Msi.Desktop

An **application-only release**: the app gets a visual identity and a fast path from a published folder to
a buildable package. **The Enigma.Msi library remains at 1.0.0 and is not re-released** — no NuGet package
is published for this version. The model, the validator, the build client, the `net472` worker and the
`.msipkg.json` format (`schemaVersion` 1) are all untouched, so profiles saved by 1.0.0 or 1.1.0 open in
1.2.0 unchanged and there is no migration.

### What's new

- **Quick start — six answers, and the form is filled in.** A **Quick start** button at the head of the
  command bar (and, on a freshly launched app with an empty form, one automatic opening) asks for the
  application name, version, manufacturer, release folder, an `.ico` and the main executable. From those
  six it derives the rest of a package that passes Validate with nothing outstanding: the install path
  `%ProgramFiles%\<application name>`, an output folder (the release folder's **parent**, so the `.msi`
  lands beside the payload rather than inside it), the MSI file name sanitized to the validator's rule, the
  product icon with the Control Panel section switched on, and **two shortcuts** — `%ProgramMenu%` then
  `%Desktop%` — each named after the application, carrying the icon and targeting
  `[INSTALLDIR]\<executable>`, where a nested executable keeps its sub-folder (`[INSTALLDIR]\bin\App.exe`).
  Apply stays disabled until all six are answered, the version parses and the executable is inside the
  release folder; applying **replaces** the package — fresh `productId` and `upgradeCode` included — and
  asks first when the form already holds work. Everything it produces stays editable: the quick start is
  assistance, never the only path.
- **Control Panel information is on by default.** A **new** package no longer starts with that section
  switched off — the section carries no validation rule of its own and every field in it is optional, while
  leaving it off is what produces an installed product with no Add/Remove Programs entry at all. An
  untouched new package saves as `"controlPanel": {}`, which is exactly what the switch says.
  **Opening a profile is unaffected:** the switch still follows what the profile carries, so a 1.0.0 or
  1.1.0 profile written without the section opens with it off and saving it again does not add one.
- **A splash screen.** The app opens on an undecorated card showing the logo, **Enigma.Msi**, the tagline,
  the running version and the author. It is the only window on screen while it is up — the main window
  appears when it goes — stays for about two seconds, and **any click or key press dismisses it
  immediately**. It behaves the same in Debug and Release, and there is no setting to turn it off.
- **An About dialog.** An icon-only button at the far right of the command bar opens a modal dialog with
  the logo, the name and tagline, the app version, the copyright, the author and the repository URL, plus
  a **View on GitHub** button that opens it in your browser. The URL is selectable text as well, so it can
  be copied by hand on a machine with no browser association. Close or Escape dismisses it.

### Compatibility

- No change to the `.msipkg.json` profile format — still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0, 1.1.0 and 1.2.0 in **both** directions.
- The app still targets **.NET 10.0** (`WinExe`), is published framework-dependent for `win-x64`, and
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.
- No new package references; the pinned Avalonia 12.1.1 / `Enigma.Avalonia.Desktop` 1.0.0 /
  `Enigma.Icons.Avalonia` 1.0.0 UI stack is unchanged.
- **Upgrading in place works as intended**: the installer keeps the app's permanent `UpgradeCode`, so
  1.2.0 upgrades an installed 1.1.0 (or 1.0.0) rather than installing alongside it.

## 1.1.0 — Enigma.Msi.Desktop

An **application-only release**: five user-facing improvements to the desktop app. **The Enigma.Msi
library remains at 1.0.0 and is not re-released** — no NuGet package is published for this version. The
model, the validator, the build client, the `net472` worker and the `.msipkg.json` format
(`schemaVersion` 1) are all untouched, so profiles saved by 1.0.0 open in 1.1.0 unchanged and there is no
migration.

### What's new

- **Variable hints that stay put.** The three fields that accept WixSharp path tokens — *Install path*,
  and a shortcut's *Location* and *Target* — now carry permanent helper text underneath naming the tokens
  they accept: `%ProgramFiles%`, `%ProgramFiles64%`, `%LocalAppData%`, `%CommonAppData%` for the install
  path; `%Desktop%`, `%ProgramMenu%`, `%StartMenu%`, `%Startup%` (sub-folders allowed) for a shortcut's
  location; `[INSTALLDIR]` for its target. Previously the only guidance was the placeholder, which
  disappeared the moment you started typing. The hints cite a common subset — WixSharp resolves the
  tokens and the validator does not restrict them.
- **A build-progress overlay.** Building an MSI now raises a modal card — title, indeterminate progress
  bar, the latest streamed log line, and Cancel — so a long build is visibly in progress instead of
  looking like nothing happened. It appears once validation passes, comes down before the outcome is
  reported so the result is never shown under the dimming, and is guaranteed to be taken down on every
  exit path: success, build failure, missing prerequisites, cancellation, or an unexpected error. The
  toolbar's Cancel button is **gone** — it was unreachable behind the modal overlay, so the card's Cancel
  is now the single cancel affordance. Cancelling still terminates the worker together with its child
  processes, leaving no orphaned `wix` processes.
- **Shortcuts as self-contained cards.** Each shortcut is a bordered card headed by its own name (falling
  back to *Shortcut* while unnamed) with its own remove button, replacing the selected-row-plus-*Remove
  selected*-button arrangement. The list-selection concept is deleted outright, which removes the root
  cause of the selection/pressed background that used to flash across a row every time you clicked into
  one of its editors.
- **Icons on the section headers.** The five left-hand sections — *Product*, *Install and output*,
  *Control Panel information*, *Shortcuts*, *Managed UI* — carry icons, so the form is scannable at a
  glance rather than five identically-shaped headers.
- **A legible incomplete-package warning.** The *Package incomplete — press Validate for details.*
  message renders in the theme's warning colour at full opacity instead of dimmed default text, in both
  the Dark and Light variants.

### Compatibility

- No change to the `.msipkg.json` profile format — still **`schemaVersion` 1**. Profiles are
  interchangeable between 1.0.0 and 1.1.0 in both directions.
- The app still targets **.NET 10.0** (`WinExe`), is published framework-dependent for `win-x64`, and
  still requires **Windows and the WiX CLI** (`dotnet tool install --global wix`) to build an MSI.
- No new package references; the pinned Avalonia 12.1.1 / `Enigma.Avalonia.Desktop` 1.0.0 /
  `Enigma.Icons.Avalonia` 1.0.0 UI stack is unchanged.
- **Upgrading in place works as intended**: the installer keeps the app's permanent `UpgradeCode`, so
  1.1.0 upgrades an installed 1.0.0 rather than installing alongside it.

## 1.0.0 — Enigma.Msi and Enigma.Msi.Desktop

The first public release of **Enigma.Msi** — a library that builds Windows MSI installers from a single
declarative model. One `MsiPackage` is the input everywhere: the validator reports on it, the build
client builds it, a saved `.msipkg.json` profile is its serialization, and the companion desktop app
binds to it. The MSI authoring itself is done by WixSharp (WiX v4), which is .NET Framework-only; it is
confined to a `net472` worker process shipped inside the package, so it never reaches the public API and
modern .NET consumers take no .NET Framework dependency.

This release covers both artifacts: the **Enigma.Msi** library (NuGet) and the **Enigma.Msi.Desktop**
application (MSI installer), both at **1.0.0**.

### Feature overview

- **The package model** — `MsiPackage` describes product identity (name, version, `ProductId` /
  `UpgradeCode`, manufacturer), install `Scope` (per-machine or per-user), `InstallSettings` (the source
  folder packaged and the install target), `OutputSettings` (where the `.msi` is written and under which
  name), cabinet `Compression`, optional `ControlPanelInfo` (`ProductIcon`, `Comments`, `Contact`,
  `HelpLink`, `UrlInfoAbout`), a list of `Shortcut` entries, and optional `UiSettings` carrying the
  managed-UI flavour (`Wui`) and the install/modify dialog sequences.
  Members are permissive data with defaults rather than `required`, so a half-filled package can be
  deserialized, edited and reported on; required-ness is a validation concern.
- **Validation** — `IMsiPackageValidator` returns every violation at once as `MsiValidationError`
  entries (`{ Path, Message }`), never a first-error bool. In-memory rules (shape, identity, GUIDs,
  version, tokens, dialog sequences) are separated from environment rules that touch the disk, so an
  editor can validate as-you-type and hit the filesystem only when asked.
- **Profiles** — `MsiPackageJson` serializes and deserializes `<name>.msipkg.json`. The file *is* the
  model, carrying a `schemaVersion`; a version above the one the library understands is reported as a
  validation error rather than silently misread. The legacy `<App>.msiprofile.<version>.json` format of
  the predecessor project is a deliberate clean break — there is no importer.
- **Building** — `IMsiBuildService.BuildAsync` validates the package, then drives the WiX toolchain out
  of process and returns an `MsiBuildResult` (`Success`, `MsiPath`, `Errors`). Failures arrive as data,
  not exceptions. `CheckPrerequisitesAsync` reports a missing worker or a missing WiX CLI ahead of time
  as `MsiPrerequisites`. The build log streams line by line through `IProgress<string>`, and
  cancellation terminates the worker together with its child processes, so a cancelled build leaves no
  orphaned `wix` processes.
- **The worker CLI** — the bundled `net472` worker also runs headless:
  `Enigma.Msi.Worker.exe build <file.msipkg.json>`. It needs no library reference, which makes a
  committed profile buildable straight from a CI job. Exit codes are a contract: `0` success, `1` the
  operation failed on well-formed input (validation or MSI build), `2` bad arguments, unparseable input,
  or an unexpected error.
- **Packaging plumbing** — the package ships the worker and its whole dependency closure under
  `tools/worker/`, plus `build/Enigma.Msi.targets`, which NuGet imports into every consuming project and
  which copies the payload to `$(OutDir)worker/` where the build client discovers it. Two MSBuild
  properties adjust it: `IncludeEnigmaMsiWorker` (set `false` for a project that reads profiles but
  never builds an MSI) and `EnigmaMsiWorkerFolderName`.
- **The desktop app** — **Enigma.Msi.Desktop 1.0.0**, an Avalonia application over the same
  `MsiPackage`: fill in the form, validate, build, watch the live log, and save or load a
  `.msipkg.json` profile. It hosts the same worker the library ships.
- **WixSharp is isolated, and that isolation is tested** — the public `InstallScope`,
  `CompressionLevel`, `Wui` and `Dialog` enums are WixSharp-free mirrors mapped inside the worker, and
  reflection-based drift tests assert them against WixSharp's real member sets so an upstream rename or
  addition fails the build instead of silently mis-mapping.

### Dependencies

- **Library** — `System.Text.Json` **10.0.10**, `System.Buffers` **4.6.1** and `PolySharp` **1.16.0**
  (compile-only) on `netstandard2.0` only; on `net8.0`/`net10.0` those are framework-provided, so the
  library has **no** runtime package dependencies there.
- **Worker (bundled, `net472`)** — `WixSharp_wix4` **2.14.1**, which brings `WixSharp_wix4.bin` and the
  WixToolset assemblies it needs.
- **Desktop app** — Avalonia **12.1.1** (`Avalonia`, `.Desktop`, `.Themes.Fluent`, `.Fonts.Inter`),
  `Enigma.Avalonia.Desktop` **1.0.0**, `Enigma.Icons.Avalonia` **1.0.0**, `CommunityToolkit.Mvvm`
  **8.4.2**, `Microsoft.Extensions.Hosting` **10.0.10**, NLog **6.1.4**
  (+ `NLog.Extensions.Logging`), and `AvaloniaUI.DiagnosticsSupport` **2.2.3** in Debug builds only. The
  four Avalonia-coupled packages move as a set.

### Compatibility

- The library targets **.NET Standard 2.0**, **.NET 8.0**, and **.NET 10.0**. `netstandard2.0` is what
  lets the `net472` worker consume the very same model assembly as modern consumers.
- The desktop app targets **.NET 10.0** (`WinExe`).
- **Building an MSI requires Windows and the WiX CLI** (`dotnet tool install --global wix`). The library
  itself loads on any supported runtime; the build does not.
- The `.msipkg.json` profile format is at **`schemaVersion` 1**.

### Version

- Initial release: **1.0.0** (Enigma.Msi library and Enigma.Msi.Desktop application).

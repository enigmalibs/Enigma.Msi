# CLAUDE.md

Guidance for Claude Code (and other AI agents) working in this repository.

## What this is

**Enigma.Msi** builds Windows MSI installers from a single declarative model, on top of
[WixSharp](https://github.com/oleg-shilo/wixsharp) (WiX v4). It is the successor of the older
`MsiBuilder` project. A consumer describes the package — app identity, install scope, source folder,
shortcuts, control-panel info, compression, managed-UI dialogs — as an `MsiPackage`, and the library
turns it into an `.msi`. A companion Avalonia desktop app drives the same model through a UI.

> **Build state.** `FEATURE-43A9` is complete (`PHASE01`…`PHASE05`) and works end to end: the
> `MsiPackage` model with its WixSharp-free enum mirrors, the `.msipkg.json` serialization contract, the
> aggregating validator, the net472 worker that translates a package to WixSharp and builds the MSI —
> usable on its own through `Enigma.Msi.Worker.exe build <file.msipkg.json>` — the `IMsiBuildService`
> build client that drives it out of process with the MSBuild plumbing that puts the worker where the
> client looks for it, and the Avalonia desktop app over the same model. The first release
> (`FEATURE-5F00`) is under way: `PHASE01` made the library packable, with a `dotnet pack` that produced a
> complete nupkg (`lib/` for all three TFMs, a `tools/worker/` payload, `build/Enigma.Msi.targets`, README,
> LICENSE) — **all of that is gone; see `FEATURE-2D02` `PHASE03`** — `PHASE02`: the five per-category
> guides plus their index live in `docs/guides/`,
> every snippet in them compiled and asserted against the real assembly — and `PHASE03`: the packed
> `README.md`, `RELEASENOTES.md` (covering both the library and the desktop app at 1.0.0) and
> `SECURITY.md` are authored, and `<PackageReleaseNotes>` is finalized — and `PHASE04`: the desktop app
> is releasable (explicit `<Version>` 1.0.0, an application icon, and `msiProfiles/` holding its own
> `.msipkg.json`), and **the dogfood loop is closed** — the worker built the app's 17 MB installer from
> that profile, which is also `FEATURE-43A9`'s manual end-to-end acceptance step, performed — and
> `PHASE05`: `docs/RELEASE.md` became the release runbook, and a pack-verify confirmed from a real
> `dotnet pack` that the nupkg carried what it should (three `lib/` TFMs with their XML docs, a 23-file
> `tools/worker/` payload byte-identical to the worker's build output, `build/Enigma.Msi.targets`, an
> embedded non-empty README and LICENSE, the intended dependency floors). The packaging half of that is
> **history**, not current state.
>
> **`FEATURE-5F00` is complete, and the library was never published — nor will it be.** `origin` is
> `https://github.com/enigmalibs/Enigma.Msi.git` and the tags `1.0.0` and `1.1.0` exist, but no version of
> `Enigma.Msi` was ever packed and pushed to NuGet, and `FEATURE-2D02` `PHASE03` settled the question:
> **the library is an in-repo `ProjectReference` consumer at 1.0.0 with `IsPackable=false`**, and the
> desktop app's MSI is the only artifact this repository releases. Nothing here ever runs an
> outward-facing command — follow `docs/RELEASE.md`.
>
> **`FEATURE-6C35` is complete (`PHASE01`, `PHASE02`) — the desktop app 1.1.0, prepared but never built as
> an MSI.** `PHASE01` was the app-only UI polish: permanent variable hints under the three token fields, a
> modal build-progress card (its Cancel is now the *only* cancel affordance — the toolbar's is gone) driven
> through the `IBuildProgressService` seam over the control library's overlay, shortcuts as one
> self-removing card per row with the selection concept deleted, icons on the five section expanders, and
> the incomplete-package message in the theme's warning brush. `PHASE02` was the release prep: the app
> declared `<Version>1.1.0`, `msiProfiles/Enigma.Msi.Desktop.1.1.0.msipkg.json` is committed (fresh
> `productId`, `upgradeCode` reused verbatim — that reuse is what makes each release *upgrade* the
> installed one), and `RELEASENOTES.md` became a newest-first multi-version document. Its dogfood MSI was
> never built (`PHASE02` ran on Linux) and 1.2.0 has superseded it; the profile is kept as history.
> **The library stays at 1.0.0 and is not re-released** — which at the time meant skipping the runbook's
> pack/push sections; since `FEATURE-2D02` `PHASE03` there are no such sections and `docs/RELEASE.md` is
> the app release runbook outright.
>
> **`FEATURE-74C4` is complete (`PHASE01`…`PHASE03`) — the app-only 1.2.0, prepared *and* verified.**
> `PHASE01` gave the app a visual identity: a ~2 s dismissable `SplashWindow` that hands over to the real
> window, and an About dialog behind an icon-only button at the right of the command bar, both fed by
> `AppInfo` and `Assets/logo.png`. `PHASE02` removed the tedium from first-time setup: **Control Panel
> information is on by default for a new package** (`Reset()` only — `LoadFrom` still derives the toggle
> from the profile, so an existing 1.0.0/1.1.0 profile opens unchanged), and a one-page **quick start** —
> six answers in, a form that passes Validate with zero problems out, deriving the install path, the output
> folder, the MSI name, the product icon and two shortcuts. It opens from the toolbar and once by itself on
> an empty form, and replaces the package after a Yes/No confirmation when there is work to lose.
> `PHASE03` was the release prep, and it **closed the Windows verification debt 1.1.0 left**: the app
> declares `<Version>1.2.0`, `msiProfiles/Enigma.Msi.Desktop.1.2.0.msipkg.json` is committed, the whole
> solution builds warning-free and all **444** tests pass on Windows (the previously Windows-only library
> cases and the entire `net472` worker suite, drift guards included), and the **dogfood MSI is built** —
> `artifacts\Enigma.Msi.Desktop.msi`, 17.25 MB, from the committed profile with WiX 7.0.0.
> Install/launch/uninstall verification stays the maintainer's step.
>
> **`FEATURE-2D02` is complete (`PHASE01`…`PHASE04`) — the app-only 1.3.0, and what this repository
> publishes is settled.**
> `PHASE01` is done: the quick start asks **seven** answers, not six. **Output folder** sits after Release
> folder and is stated rather than derived — 1.2.0 silently used the release folder's *parent*, and
> `ParentDirectoryOrSelf` is gone with its single call site. It is required (Apply gates on it) but
> otherwise unconstrained: an output folder *inside* the release folder is accepted with a hint and no
> warning, and one that does not exist is still reported once, by the Problems pane, because the dialog
> applies string and parse rules only. Its Browse button is the one that is **ungated** — the icon and
> executable pickers open *at* the release folder, the output folder depends on nothing. 447 tests pass.
> `PHASE02` is done too: the **splash shows the logo, `Enigma.Msi` and `Version X.Y.Z` and nothing else**
> at 420×260 — the tagline and the author line are off it (both stay in About) — and with two lines left
> `SplashViewModel` is **deleted**: the markup reads `AppInfo` through `{x:Static}`, so the splash has no
> ViewModel, no DI registration and no `DataContext`. Its behaviour is untouched (2 s timer, click or key,
> `App`-owned handover). That is also what brought the repository its **first headless-Avalonia suite** —
> `SplashWindowTests` over the real markup, with an assembly-level `[AvaloniaTestApplication]` hook
> building the app's own `App` on `UseHeadless` (the test session sets up no lifetime, so the app's
> composition never runs). 453 tests pass. `PHASE03` is done: **the NuGet packaging is gone.**
> `build/Enigma.Msi.targets`, the whole `PackEnigmaMsiWorkerPayload` target, the packaging
> `PropertyGroup` and the README/LICENSE pack items are deleted; the library keeps `<Version>1.0.0`, moved
> into its first `PropertyGroup`, and declares `IsPackable=false` **plus a `RefuseToPack` guard target** —
> `IsPackable=false` alone makes `dotnet pack` a *silent* no-op (exit 0, no package, nothing said), and
> the guard is what turns that into an error naming the reason. `README.md` now leads with the app (obtained
> by building from source — no feed, no Releases page), `docs/RELEASE.md` is the app release runbook with
> no pack/push sections, and `RELEASENOTES.md`, `SECURITY.md` and the two affected guides describe the
> library as in-repo. **Nothing about the build changed**: `build/CopyWorkerOutput.targets` is untouched
> and is now the *only* worker-deployment mechanism, and the same 453 tests pass. `PHASE04` shipped the
> release: the app declares `<Version>1.3.0`, `msiProfiles/Enigma.Msi.Desktop.1.3.0.msipkg.json` is
> committed (fresh `productId`, `upgradeCode` reused verbatim), `RELEASENOTES.md` leads with a 1.3.0
> section, and it was **verified on Windows** — warning-free rebuild, all **453** tests green including the
> 16 WixSharp drift guards (none fired), and the **dogfood MSI built** from the committed profile:
> `artifacts\Enigma.Msi.Desktop.msi`, 17.25 MB, WiX 7.0.0, its Property/Upgrade/Shortcut tables read back
> and checked. The library is still at 1.0.0. The run tagged and pushed nothing; the maintainer tagged
> `1.3.0` on `main` later. Install/launch/uninstall stays the maintainer's step.
>
> **`FEATURE-1DEF` is complete (`PHASE01`, `PHASE02`) — the app-only 1.4.0, tagged `1.4.0` on `main`.**
> `PHASE01`: the quick start asks **eight** answers, and the new one — **MSI file name**,
> directly under Version — arrives pre-filled. It is derived live from the application name and the
> version (invalid file-name characters dropped, each run of whitespace → one `.`, `.` + version appended:
> `Enigma Msi` at `1.4.0` → `Enigma.Msi.1.4.0`; blank while the name is) and follows both **only while it
> still holds what was last derived** — a name typed by hand is never overwritten, and emptying the field
> hands it back. Apply gates on the validator's two string rules for `output.msiFilename`, with an inline
> warning. `PackageEditorViewModel.ToMsiFilename` and the silent `package` fallback are gone:
> `ApplyQuickStart` takes `QuickStartSettings.MsiFilename` verbatim. `PHASE02` was the release prep: the
> app declares `<Version>1.4.0`, `msiProfiles/Enigma.Msi.Desktop.1.4.0.msipkg.json` is committed (fresh
> `productId`, `upgradeCode` reused verbatim; it deserializes with zero in-memory errors), and
> `RELEASENOTES.md` and the README callout lead with 1.4.0. **Both phases ran on Linux**: warning-free
> build, the desktop suite 153/153, the library suite failing only on its documented Windows-only cluster,
> and a `win-x64` cross-publish stamping 1.4.0. The Windows test run they owed was done afterwards:
> `BUG-7325`'s baseline passed all **464** tests at `a2fd60c`. The repo records no 1.4.0 dogfood MSI build.
> The library is still at 1.0.0. The run tagged nothing; the maintainer tagged `1.4.0` later.
>
> **`BUG-7325` and `FEATURE-1399` are complete — released in the app's 1.5.0 (`FEATURE-1E7D`).**
> `BUG-7325`: the worker's build seeds its `.wixsharp/` folder (see *Project layout*), so an app installed
> under Program Files can build MSIs. Before, its first build failed creating that folder, and the folder never reached an MSI
> because nothing created it before first use. Verified on Windows end to end: a worker taken from an
> MSI's administrative extract built an MSI from a folder it could not create files in. `FEATURE-1399`:
> **the default compression is `None`**, not `High` — in `MsiPackage` and in the app's new package (startup,
> *New*, quick start). Saved profiles always state their level, so they are unaffected; the committed
> `msiProfiles/` keep their explicit `High`. Both are recorded in `RELEASENOTES.md`'s 1.5.0 section.
>
> **`FEATURE-1E7D` is complete — the app-only 1.5.0, prepared *and* verified on Windows.** It releases
> `BUG-7325` and `FEATURE-1399` and adds nothing else. The app declares `<Version>1.5.0`, and
> `msiProfiles/Enigma.Msi.Desktop.1.5.0.msipkg.json` is committed: fresh `productId`, `upgradeCode` reused
> verbatim, `compression` still `High`, because the shipped installer's size matters more than one slow
> build per release. `RELEASENOTES.md` and the README callout lead with 1.5.0, and `SECURITY.md` supports
> 1.5.x. Verified on Windows: warning-free build, all **471** tests green, and the **dogfood MSI built**.
> It is `artifacts\Enigma.Msi.Desktop.msi`, 17.29 MB, from WiX 7.0.0. Its Property, Upgrade and Shortcut
> tables were read back, and its File table holds the six seeded `worker\.wixsharp\` files. The library is
> still at 1.0.0. The run tagged and pushed nothing; the maintainer tagged `1.5.0` on `main` later.
> Install/launch/uninstall stays the maintainer's step.
>
> **`FEATURE-25EF` is complete (`PHASE01`, `PHASE02`): the app-only 1.6.0, a new icon and logo.**
> `PHASE01` replaced the artwork in place. `Assets/appicon.ico` is the new icon, with ten PNG frames from 16
> to 256 px, and `Assets/logo.png` is its 256 px frame. **The file names were kept on purpose.** The
> csproj, the XAML, `AppInfo.LogoUri` and every committed profile name these paths, so no reference
> changed. Only those two files came from the maintainer's drop. The artwork's SVG master lives outside
> this repo (`Branding/Apps`), so regenerate the artwork there and overwrite the two files.
> `PHASE02` was the release prep. The app declares `<Version>1.6.0`, and
> `msiProfiles/Enigma.Msi.Desktop.1.6.0.msipkg.json` is committed: fresh `productId`, `upgradeCode`
> reused verbatim, `compression` still `High`. `RELEASENOTES.md`, the README callout and `SECURITY.md` lead
> with 1.6.0. **Both phases ran on Linux**:
> - What ran: a warning-free build, the desktop suite 156/156, the library suite failing only on its
>   documented Windows-only cluster, and a `win-x64` cross-publish stamping 1.6.0.
> - Still owed on Windows: the whole suite, including the worker suite and its drift guards, and the
>   dogfood MSI build.
>
> The library is still at 1.0.0. The run tagged and pushed nothing.
>
> **The app-only 1.7.0 is prepared and verified on Windows: the uniform Enigma-app baseline.** It was the
> `/vibe` run `feature/2026-10-29-uniform-enigma-apps`, eight items:
> - `FEATURE-D37E` dropped `net8.0`. The library is `netstandard2.0;net10.0`, and its suite and stub worker
>   are `net10.0`.
> - `FEATURE-CED6` moved every package to latest: Avalonia 12.1.4 with Enigma.Avalonia.Desktop 1.3.0,
>   WixSharp 2.14.2 and xunit.v3 4.0.2. `Avalonia.Headless.XUnit` cannot follow xunit 4, so it was replaced
>   by `HeadlessAvaloniaFixture`.
> - `FEATURE-5E0B` deleted the splash. `App` assigns the main window directly.
> - `FEATURE-394B` made About Enigma.GitClient's card. `AppInfo` reads the build sha and the assembly
>   copyright, and the URL launcher is gone.
> - `FEATURE-C7BF` writes `Assets/appicon.ico` beside the exe as `app.ico`.
> - `FEATURE-2EEB` added a safety net:
>   - `UnhandledExceptionHooks` catches AppDomain, unobserved-task and dispatcher exceptions;
>   - `UnhandledErrorReporter` logs them and shows them through `UnhandledErrorPolicy`;
>   - `UnhandledErrorDialogService` waits for the window, any other dialog and the build overlay before
>     showing anything.
> - `FEATURE-22F0` added `packaging/linux/install.sh` and `uninstall.sh`.
> - `FEATURE-C19D` added `packaging/windows/publish.{ps1,bat}` and `packaging/linux/publish.sh`
>   (ReadyToRun). `docs/RELEASE.md` §2 publishes with `publish.ps1`.
>
> `FEATURE-AB6B` released it. The app declares `<Version>1.7.0`, and
> `msiProfiles/Enigma.Msi.Desktop.1.7.0.msipkg.json` is committed with a fresh `productId` and the
> `upgradeCode` verbatim. Verification on Windows, which **also closes the debt 1.6.0 left**:
> - a warning-free build;
> - all **417** tests, the worker suite and its drift guards included;
> - the **dogfood MSI built**: `artifacts\Enigma.Msi.Desktop.msi`, 27.73 MB (larger than 1.5.0's 17.29 MB
>   because of ReadyToRun). It was built with WiX 7.0.0, and its Property, Upgrade, Shortcut and File tables
>   were read back, `app.ico` and the six `.wixsharp` files included.
>
> The library is still at 1.0.0. The run tagged and pushed nothing.
>
> **The app-only 1.8.0 is prepared and verified on Windows: a new icon and a one-command installer.** It
> was the `/vibe` run `feature/2026-11-03-icons-msi-release`, three items:
> - `FEATURE-62E1` replaced the artwork with `Branding/Apps/final2/msi`: the same taped cube without the
>   dark tile. `Assets/appicon.ico`, `Assets/logo.png` and the eight Linux PNGs were overwritten under
>   their old names.
> - `FEATURE-3E44` is Enigma.GitClient's installer build, adapted:
>   - `packaging/windows/Enigma.Msi.Worker/` vendors the **1.7.0 worker** (`a7a1bfb`). It is the same
>     binaries every Enigma app carries, and it is never installed.
>   - `packaging/windows/buildmsi.{ps1,bat}` runs `git clean -dxf`, then `publish.ps1`, then writes
>     `artifacts\Enigma.Msi.X.Y.Z.msi` with its `.msipkg.json`. The product is **"Enigma Msi"**, in
>     `%ProgramFiles%\Enigma Msi`, with `compression` `None`. The version is the csproj's `<Version>`.
>   - **The upgrade code is `49589519-f722-4733-af70-81e027756344`**, read from the installed 1.7.0's MSI.
>     It is not the `3405046f-…` of the committed profiles, which no installed product carries.
>     `WindowsInstallerIdentityTests` pins it.
>   - The profile clone rule is retired, and `msiProfiles/` is history.
> - `FEATURE-5897` released it: `<Version>1.8.0`, with no committed profile.
>
> Verification on Windows:
> - a warning-free build;
> - all **421** tests;
> - the MSI built by `buildmsi.bat` in a scratch clone: `Enigma.Msi.1.8.0.msi`, 74.31 MB uncompressed,
>   WiX 7.0.0. Its Property, Upgrade, Directory, Shortcut and File tables were read back, `app.ico` and
>   the six `.wixsharp` files included.
>
> The library is still at 1.0.0. The run tagged and pushed nothing.
>
> **The app-only 1.9.0 is prepared and verified on Windows: the icon fills its frame.** It was the `/vibe`
> run `feature/2026-11-04-final3-icons-release`, two items:
> - `FEATURE-1AC4` replaced the artwork with `Branding/Apps/final3/msi`, overwriting the same ten files
>   under their old names. It is `final2`'s cube scaled ×1.2727 to span 16 to 240 of 256, with its small
>   frames drawn on the pixel grid.
> - `FEATURE-F30B` released it as `<Version>1.9.0`. **`buildmsi.ps1` was not edited.** It has no version
>   literal: it reads the csproj's `<Version>`, so the bump is the whole of a release's installer change.
>   The vendored worker stays the 1.7.0 copy, because the worker has not changed since.
>
> Verification on Windows:
> - a warning-free build;
> - all **421** tests;
> - the MSI built by `buildmsi.bat` in a scratch clone: `Enigma.Msi.1.9.0.msi`, 74.34 MB uncompressed,
>   WiX 7.0.0. Its Property, Upgrade, Directory, Shortcut and File tables were read back. Its `app.ico`
>   is the `final3` icon, and the six `.wixsharp` files are included.
>
> The library is still at 1.0.0. The run tagged and pushed nothing.
>
> **The app-only 1.10.0: the fixes of a full code review.** It was prepared on Linux and ships two `/vibe` runs:
> - `review/2026-12-29-review-findings-fixes` closed the 28 findings of `docs/review/2026-12-29-solution.md`,
>   one `CODE-REVIEW` item each, and `BUG-FF66` (System.Text.Json 10.0.16, two CVEs). What changed most:
>   - `App` builds, starts and stops the host. `Program.Main` keeps the exception hooks.
>   - `MainWindowViewModel` (`PackagePageViewModel` since 1.12.0) is split: `ProfileStore` reads and writes profiles, `BuildCoordinator` runs a build,
>     and `MainWindowDialogs` holds the dialogs and the notification bar.
>   - The ViewModels use no source generator: explicit `field` properties and get-only commands.
>   - The log is in `%LOCALAPPDATA%\Enigma.Msi\logs` (`~/.local/share/Enigma.Msi/logs` on Linux).
>   - `MsiFileNameRules` is the one place for the MSI file-name rules.
>   - The library suite passes on Linux. Only the worker suite still needs Windows.
> - `feature/2026-12-30-release-1-10-0` released it: `FEATURE-CEED`, `<Version>1.10.0`.
>
> Verified on Linux: a warning-free build, the library suite (140 passed, one Windows-only test skipped), the
> desktop suite (304/304), a `win-x64` publish stamped 1.10.0 with the six `.wixsharp` files, and
> `install.sh` / `uninstall.sh`.
>
> The run tagged nothing; the maintainer tagged `1.10.0` on `main` later. **The repository records no Windows
> verification of it**, neither the suite nor the MSI, so 1.11.0's list below covers it.
>
> **The app-only 1.11.0: every package at its latest.** It was prepared on Linux, in the `/vibe` run
> `feature/2026-12-31-latest-packages-release`, two items:
> - `FEATURE-9BDE` moved the packages: Avalonia 12.2.2 with Enigma.Avalonia.Desktop 1.4.0 and
>   Enigma.Icons.Avalonia 1.1.1, Microsoft.Extensions.Hosting and System.Text.Json 11.0.1, and WixSharp 2.15.1.
>   - The dialogs now take the keyboard focus, so Enter and Escape work in them.
>   - The app carries System.Text.Json 11 itself, instead of using the .NET 10 runtime's.
> - `FEATURE-6B11` released it as `<Version>1.11.0`.
>
> Verified on Linux: a warning-free build, the library suite (140 passed, one Windows-only test skipped), the
> desktop suite (309/309), the worker suite on .NET 10 from a scratch copy (93/93), the same WiX source from
> WixSharp 2.14.2 and 2.15.1, a `win-x64` publish stamped 1.11.0 with the six `.wixsharp` files, and
> `install.sh` / `uninstall.sh`.
>
> The run tagged nothing; the maintainer tagged `1.11.0` on `main` later. **The repository records no Windows
> verification of it either**, so 1.12.0's list below covers it.
>
> **The app-only 1.12.0 is prepared on Linux, and its Windows verification is still owed: a new window and a
> settings page.** It was the `/vibe` run `feature/2027-01-02-enigma-shell-window`, two items:
> - `FEATURE-8891` moved Enigma.Avalonia.Desktop to 1.6.0 and put the app in its shell:
>   - `MainWindow` is a `ShellWindow`: the title bar with the theme, *About* and settings buttons, the navigation
>     bar, the status bar, and the shell's own hosts for the dialogs, the overlay and the notifications.
>   - The form is `PackagePage` with `PackagePageViewModel`. `MainWindowViewModel` is only the window's.
>     `SettingsPage` is the other page, and `PageNavigator` has the two entries.
>   - The settings are in `%APPDATA%\Enigma.Msi\settings.json` (`~/.config/Enigma.Msi` on Linux).
>     `CurrentSettings` holds them, and `AppSettingsStore` never throws: a damaged file gives the defaults.
>   - **The shell's right panel is not used, by request.** The *Problems* and *Build log* panes belong to the page.
> - `FEATURE-0DFA` released it as `<Version>1.12.0`.
>
> Verified on Linux: a warning-free build, the library suite (140 passed, one Windows-only test skipped), the
> desktop suite (385/385), a `win-x64` publish stamped 1.12.0 with the six `.wixsharp` files, `install.sh` /
> `uninstall.sh`, and the published app on a real X server. The library and the worker have no changed line.
>
> Still owed on Windows, **before the tag**: **the window itself**, because the shell has never run there; the
> whole suite, with the `net472` worker suite and its drift guards; the MSI built by `buildmsi`; and **one MSI
> built from the installed app**. That last one is the only check that runs WixSharp 2.15.1, because `buildmsi`
> uses the vendored worker.
>
> **Still owed from 1.11.0:** the vendored worker is the 1.7.0 copy, and the worker has changed since. Refresh it
> from the `1.11.0` tag or a later one, as `packaging/windows/Enigma.Msi.Worker/README.md` says.
>
> The library is still at 1.0.0. The run tagged and pushed nothing.
>
> **Three traps of the shell window:**
> - `AddNavigationBar` sets `NavigationBarPlacement` itself, so bind the placement after the call.
> - On Linux the window manager counts the shadow, 40 a side, in `MinWidth` and `MinHeight`. `Width` and `Height`
>   leave it out.
> - The corner radius shows only where the app draws the frame, which is Linux.
>
> **Two traps the shared `ContentDialog` sets**, both worked around and worth knowing before adding a
> third dialog: `IContentDialogService` owns **one** host whose reset *assigns* `IsPrimaryButtonEnabled`
> instead of clearing it — so a binding onto the host must be disposed when the dialog closes, or it goes
> on gating the next dialog's button — and `ShowAsync` does **not** reset the six `Dialog*` size
> properties, so every dialog states its own size rather than inheriting the last one's. The host also
> does not expose its `Title` to UI Automation: assert on the content or a button name instead.
>
> **A dialog focuses its main button when it opens** (`ContentDialog.FocusMainButton`, since
> `Enigma.Avalonia.Desktop` 1.4.0): the one `DefaultButton` names, or else the first one that can be pressed. A
> dialog whose content takes the focus itself turns that off, as the quick start does, or the focus passes
> through *Cancel* first.

## Architecture

**One declarative model, three consumers.** `MsiPackage` is *the* input everywhere: the worker
consumes it, the saved `.msipkg.json` profile is its serialization, and the desktop app binds to it.
There is deliberately **no** mirror DTO layer and no fluent builder chain — a single representation
is the load-bearing design decision of this repo (its predecessor kept three hand-synced ones).

**The net472 split is not optional.** WixSharp (`WixSharp_wix4`) is .NET Framework-only, so the
process that touches WixSharp must be `net472`. Everything else is modern .NET, and the two halves
talk over a small out-of-process protocol:

```
Enigma.Msi (library)                       Enigma.Msi.Worker (net472 exe)
  IMsiBuildService.BuildAsync(package)
      writes  request.json  ───────────►  --request <req> --result <res>
      streams stdout/stderr ◄───────────  WixSharp ManagedProject → BuildMsi()
      reads   result.json   ◄───────────  writes MsiBuildResult
```

The worker is referenced by nothing at runtime — it is **discovered on disk** (options override,
else `AppContext.BaseDirectory/worker/Enigma.Msi.Worker.exe`) and shipped beside its host:
`build/CopyWorkerOutput.targets` copies the worker project's own build output into each host's
`$(OutDir)worker/` and `$(PublishDir)worker/`.

The worker also has a headless CLI mode (`Enigma.Msi.Worker.exe build <file.msipkg.json>`) so CI can
build an MSI without the library. Exit codes are a contract: `0` success, `1` the operation failed on
well-formed input (validation or MSI build), `2` bad arguments / unparseable input / unexpected error.

**Invariants worth protecting:**

- **WixSharp never leaks onto the public surface.** The library's enums (`InstallScope`,
  `CompressionLevel`, `Wui`, `Dialog`) are WixSharp-free mirrors, mapped inside the worker and
  guarded by reflection **drift tests** against WixSharp's real member sets — a WixSharp upgrade that
  renames or adds a member must fail loudly, not silently mis-map.
- **Validation aggregates.** `IMsiPackageValidator` returns *every* violation as `{ Path, Message }`,
  never a first-error bool. In-memory rules are separated from environment (disk) rules so the UI can
  validate as-you-type.
- **Cancellation kills the process tree.** A cancelled build must not leave orphaned `wix` processes.
- **The build log is append-only.** Never rebuild the whole log by string concatenation per line.

## Project layout

```
Enigma.Msi.slnx                      Solution (SLNX format)
Directory.Build.props                Shared build defaults (Authors, Copyright, LangVersion 14, Nullable, TreatWarningsAsErrors)
Directory.Packages.props             Central Package Management (all package versions pinned here)
.editorconfig                        Code style + analyzer severities
global.json                          SDK 10.0.100 (latestFeature); test runner = Microsoft.Testing.Platform
build/CopyWorkerOutput.targets       Copies the net472 worker into a host's $(OutDir)worker/ (imported by every worker host)
src/Enigma.Msi/                      The library — the only public one (model, validation, JSON, build client); not packable
src/Enigma.Msi.Worker/               net472 console exe — WixSharp translation + the actual MSI build
src/Enigma.Msi.Desktop/              Avalonia desktop app — the UI over the same MsiPackage (WinExe, hosts the worker)
tests/Enigma.Msi.UnitTests/          xUnit v3 suite for the library
tests/Enigma.Msi.StubWorker/         Test asset, not a suite: a console exe speaking the worker protocol, spawned by the tests
tests/Enigma.Msi.Worker.UnitTests/   net472 suite: mapping + WixSharp drift guards (enums, .wixsharp seed)
tests/Enigma.Msi.Desktop.UnitTests/  ViewModel + headless-Avalonia suite (the only one using NSubstitute or a UI platform)
packaging/windows/                   publish.{ps1,bat}, and buildmsi.{ps1,bat}: git clean, publish, build artifacts\Enigma.Msi.X.Y.Z.msi
packaging/windows/Enigma.Msi.Worker/ The released 1.7.0 worker CLI, vendored: what buildmsi.ps1 builds the MSI with (never installed)
packaging/linux/                     publish.sh, install.sh / uninstall.sh (per-user XDG install), the launcher entry and icons
msiProfiles/                         History: the profiles of the 1.0.0–1.7.0 dogfood MSIs (buildmsi.ps1 generates the profile now)
docs/                                Roadmap, plan and completion records (the dev-workflow tracking artifacts)
docs/RELEASE.md                      The app release runbook: pre-flight, MSI build, merge, tag, verification
docs/guides/                         Per-category guides + index (repo-only — never packed, so relative links are fine)
```

A project that hosts the worker imports `build/CopyWorkerOutput.targets` **and** declares its own
build-order `ProjectReference` to `src/Enigma.Msi.Worker` with all three of
`ReferenceOutputAssembly="false"`, `SkipGetTargetFrameworkProperties="true"` and
`UndefineProperties="TargetFramework"` — the last one is not optional, without it the host's TFM flows
down as a global property and the build fails with NETSDK1005. The targets file documents the contract.

**`bin/$(Configuration)/net472/` is the other half of that contract**, and the worker guarantees it with
`<AppendRuntimeIdentifierToOutputPath>false</…>`: `CopyWorkerOutput.targets` globs that exact path, and a
host that publishes RID-specifically (`dotnet publish -r win-x64`, which is how the desktop app's release
payload is produced) flows its `RuntimeIdentifier` down here. Without the property the worker lands in a
RID-suffixed folder and the glob comes up empty — or worse, copies a stale worker. Do **not** "fix" this
by adding `RuntimeIdentifier` to `UndefineProperties`: NuGet's restore graph walk ignores
`UndefineProperties`, so restore resolves the host's RID while the build falls back to the worker's own
inferred `win-x86`, and it fails with NETSDK1047.

**That output also carries a seeded `.wixsharp/` folder, and it has to.** WixSharp packages the managed
UI's custom action from `.wixsharp` beside its client assembly — the worker exe — and creates and fills it
on the first MSI build, which an app installed under Program Files has no right to do: every build failed
with `UnauthorizedAccessException` until `BUG-7325`. The worker's `SeedWixSharpBuildDir` target now writes
it at build time with exactly what WixSharp would — the exe and its `.pdb`, `WixSharp.dll`,
`WixSharp.UI.dll`, `WixToolset.Dtf.WindowsInstaller.dll`, `WixToolset.Mba.Core.dll` — and WixSharp then
writes nothing, because it skips a copy with its original's length and a last-write time no older than
the original's. `CopyWorkerOutput.targets`' **recursive** glob carries the folder into every host's
`worker/` and from a publish into the MSI. Keep the glob recursive and the copy a `Copy` (it preserves
timestamps); when a WixSharp upgrade trips the target's `<Error>` or the worker suite's
`WixSharpBuildDirTests`, re-run a real MSI build from a fresh worker output and re-pin the set from what
it writes.

**`src/Enigma.Msi` itself is not a worker host, and cannot become one.** The worker references the
library, so a `ProjectReference` back to the worker — even build-order-only — closes a cycle and fails
restore with MSB4006, and `ReferenceOutputAssembly="false"` does not break it. The library therefore never
copies a worker anywhere: it only *discovers* one at run time, and putting it there is the hosting
project's job. Until `FEATURE-2D02` `PHASE03` the library worked around that cycle for packaging purposes
with a `PackEnigmaMsiWorkerPayload` target that built the worker through the `MSBuild` task to harvest a
`tools/worker/` payload; packaging is gone, and so is the workaround.

## Target frameworks & dependencies

- **`src/Enigma.Msi`** multi-targets **`netstandard2.0;net10.0`**. `netstandard2.0` is not
  legacy caution — it is what lets the `net472` worker consume the *same* model assembly as modern
  consumers. `net10.0` is the current LTS release; `net8.0` was dropped ahead of its end of support
  (`FEATURE-D37E`), and its test suite and stub worker went with it.
- **`src/Enigma.Msi.Worker`** is **`net472`**, forced by WixSharp being .NET Framework-only; its test
  project mirrors that TFM. This is a documented deviation from the house `net10.0` app default.
- **`src/Enigma.Msi.Desktop`** is `net10.0` `WinExe` (Avalonia; plain TFM, no `-windows` suffix — the
  app's Windows-only nature comes from what it drives, not from its TFM). Its UI stack is a **coupled
  set** pinned together: Avalonia **12.2.2** (+ `.Desktop`, `.Themes.Fluent`, `.Fonts.Inter`, and the
  test-side `.Headless`), `Enigma.Avalonia.Desktop` **1.6.0** and `Enigma.Icons.Avalonia` **1.1.1** —
  the latter two are built on Avalonia 12.1.x and need at least 12.1.4, and the library's 1.4.0 notes say that its
  suite passes on 12.2.2. Bump the whole set or none of it. The headless package is pinned in the *same* `ItemGroup` as the rest for that reason,
  though only the desktop test suite consumes it. `Avalonia.Headless.XUnit` is deliberately **not** used:
  its 12.2.x build is still compiled against xunit.v3 3.x and fails test discovery under 4.x. `AvaloniaUI.DiagnosticsSupport` is
  Debug-only via a conditional `IncludeAssets`/`PrivateAssets`. Beware two API details:
  `Enigma.Avalonia.Desktop`'s editors derive from `TextBox`, whose `Watermark` Avalonia 12 obsoletes —
  use `PlaceholderText`, or the XAML compiler's `AVLN5001` fails the zero-warnings build; and its picker
  services' path-returning overloads are C# 14 `extension` members, so they cannot be substituted in a
  test (which is why the app puts its own `IPathPickerService` in front of them).
- `System.Buffers` and **PolySharp** (compile-only, `PrivateAssets=all`) are referenced on
  **netstandard2.0 only** — they are framework-provided or unnecessary on net10.0, and an
  unconditional reference raises NU1510 and fails the zero-warnings build.
- Reference **`WixSharp_wix4`** only — never `WixSharp_wix4.bin`, which is already a dependency of it.
- All versions live in `Directory.Packages.props` (do not put `Version=` on a `<PackageReference>`).

**Building an actual MSI additionally requires Windows and the WiX CLI:**

```bash
dotnet tool install --global wix
```

The library's preflight API reports its absence with that exact hint. End-to-end MSI generation is a
**manual** acceptance step, not an automated test.

## Build & test

Zero-warning builds are enforced (`TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`), so
warnings fail the build.

```bash
# Build the whole solution (Release)
dotnet build Enigma.Msi.slnx -c Release

# Run the full test suite (Microsoft.Testing.Platform runner, per global.json)
dotnet test --solution Enigma.Msi.slnx -c Release
```

There is **no pack step**: `src/Enigma.Msi` sets `IsPackable=false` and is consumed in-repo by
`ProjectReference`. The only artifact this repository produces is the desktop app's MSI — see
`docs/RELEASE.md`.

On the .NET 10 SDK in MTP mode, `dotnet test <solution>` is **rejected** — the solution must be
passed through the explicit `--solution` flag, as above.

Tests are **MTP-native**: `xunit.v3` + `Microsoft.Testing.Extensions.CodeCoverage`, with **no**
`Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio` or `coverlet.collector` — VSTest parts, which MTP v2
does not host. Collect coverage per project; the report lands in its `TestResults/`:

```bash
dotnet test --project tests/Enigma.Msi.UnitTests -c Release -- --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

`tests/Enigma.Msi.Desktop.UnitTests` is the one suite with a UI dependency: `Avalonia.Headless` gives
it a windowing platform with no screen behind it, so a test can load real markup. `HeadlessAvaloniaFixture`
sets the app's real `App` up once on a dedicated UI thread, and a view test joins
`[Collection(HeadlessCollection.Name)]`, takes the fixture and runs its body through `headless.Run(...)` —
the plain `[Fact]` ViewModel tests are unaffected. It is Enigma.GitClient's fixture, and it replaces
`Avalonia.Headless.XUnit` (see above). Keep the UI dependency in that suite alone.

## Conventions

- **Language/style.** C# 14, `Nullable=enable`, `ImplicitUsings=disable` (declare `using`s
  explicitly). File-scoped namespaces, namespace == folder, one type per file. Follow
  `.editorconfig`; do not introduce warnings.
- **Documentation.** Public APIs carry XML doc comments (`GenerateDocumentationFile=true`).
- **Cancellation.** Every async seam takes a trailing `CancellationToken cancellationToken = default`, with
  one exception in the app: the dialog seams (`IMainWindowDialogs`, `IAboutDialogService`,
  `IQuickStartDialogService`, `IUnhandledErrorDialogService`) and `IBuildProgressService.HideAsync` take
  none. The control library accepts no token, a dialog ends by the user's action, and hiding the modal
  build card is the clean-up a cancelled build still needs.
- **Profiles.** Saved packages are `<name>.msipkg.json` and carry a `schemaVersion`. The legacy
  `<App>.msiprofile.<version>.json` format is a deliberate clean break — **there is no importer**.
- **`.gitignore` gotcha.** The `*.msi` rule is paired with a `!*.msi/` negation: gitignore patterns
  match directories as well as files, and `src/Enigma.Msi` would otherwise be ignored wholesale.
  Do not drop the negation.
- **Line endings.** `.gitattributes` enforces `* text=auto eol=lf`. Never "fix" line endings as part
  of unrelated work.

## Dev workflow (tracked work)

This repo plans and tracks work through a house workflow:

- `docs/roadmap.md` — the single registry of every work item (`FEATURE-HHHH`, `BUG-HHHH`,
  `CODE-REVIEW-HHHH`; large items are split into `-PHASENN` phases).
- `docs/plan/<ID>.md` — the full plan for each item (the contract a build implements).
- `docs/done/<ID>.md` — a completion record per finished item/phase.

Each unit of work gets its own branch (`feature/…`, `bugfix/…`, `review/…`), cut from the current
`HEAD`. A unit is **done** only when the build is warning-free, the whole test suite passes, the
plan's acceptance criteria are met, the roadmap/plan statuses are updated, and the completion doc is
written. Commits are left to the maintainer.

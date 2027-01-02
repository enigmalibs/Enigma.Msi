# Roadmap

Single registry of all tracked work items. Details live in `docs/plan/<ID>.md`; completion records in `docs/done/<ID>.md`. Row order is the work order (append new items last).

| ID               | Title                                                       | Status      | Plan                          |
|------------------|-------------------------------------------------------------|-------------|-------------------------------|
| FEATURE-43A9     | MSI builder library, worker & Avalonia app                  | DONE        | docs/plan/FEATURE-43A9.md     |
| - PHASE01        | Repository & solution bootstrap                             | DONE        | (in FEATURE-43A9.md)          |
| - PHASE02        | MsiPackage model, validation & serialization                | DONE        | (in FEATURE-43A9.md)          |
| - PHASE03        | net472 worker: WixSharp translation & CLI                   | DONE        | (in FEATURE-43A9.md)          |
| - PHASE04        | Build client, interop & packaging plumbing                  | DONE        | (in FEATURE-43A9.md)          |
| - PHASE05        | Avalonia desktop app                                        | DONE        | (in FEATURE-43A9.md)          |
| FEATURE-5F00     | First release: Enigma.Msi 1.0.0 (NuGet) & Desktop app (MSI) | DONE        | docs/plan/FEATURE-5F00.md     |
| - PHASE01        | Package metadata, packaging layout & license audit          | DONE        | (in FEATURE-5F00.md)          |
| - PHASE02        | Guides & index                                              | DONE        | (in FEATURE-5F00.md)          |
| - PHASE03        | README, release notes & community files                     | DONE        | (in FEATURE-5F00.md)          |
| - PHASE04        | Desktop app release prep (MSI profile & dogfood build)      | DONE        | (in FEATURE-5F00.md)          |
| - PHASE05        | Release runbook, pre-flight & pack-verify                   | DONE        | (in FEATURE-5F00.md)          |
| FEATURE-6C35     | Desktop app 1.1.0: UI polish & release                      | DONE        | docs/plan/FEATURE-6C35.md     |
| - PHASE01        | UI improvements (hints, overlay, shortcuts, icons, warning) | DONE        | (in FEATURE-6C35.md)          |
| - PHASE02        | Release prep: desktop app 1.1.0                             | DONE        | (in FEATURE-6C35.md)          |
| FEATURE-74C4     | Desktop app 1.2.0: identity & quick start                   | DONE        | docs/plan/FEATURE-74C4.md     |
| - PHASE01        | Splash screen & About dialog                                | DONE        | (in FEATURE-74C4.md)          |
| - PHASE02        | Quick-start dialog & Control Panel default                  | DONE        | (in FEATURE-74C4.md)          |
| - PHASE03        | Release prep: desktop app 1.2.0                             | DONE        | (in FEATURE-74C4.md)          |
| FEATURE-2D02     | Desktop app 1.3.0 & de-NuGet                                | DONE        | docs/plan/FEATURE-2D02.md     |
| - PHASE01        | Quick start: output folder field                            | DONE        | (in FEATURE-2D02.md)          |
| - PHASE02        | Splash screen restyle & headless tests                      | DONE        | (in FEATURE-2D02.md)          |
| - PHASE03        | Drop NuGet packaging & publication                          | DONE        | (in FEATURE-2D02.md)          |
| - PHASE04        | Release prep: desktop app 1.3.0                             | DONE        | (in FEATURE-2D02.md)          |
| FEATURE-1DEF     | Desktop app 1.4.0: quick-start MSI name                     | DONE        | docs/plan/FEATURE-1DEF.md     |
| - PHASE01        | Quick start: derived MSI file name                          | DONE        | (in FEATURE-1DEF.md)          |
| - PHASE02        | Release prep: desktop app 1.4.0                             | DONE        | (in FEATURE-1DEF.md)          |
| BUG-7325         | Seed the worker's .wixsharp dir at build                    | DONE        | docs/plan/BUG-7325.md         |
| FEATURE-1399     | Default compression to None                                 | DONE        | docs/plan/FEATURE-1399.md     |
| FEATURE-1E7D     | Desktop app 1.5.0 release                                   | DONE        | docs/plan/FEATURE-1E7D.md     |
| FEATURE-25EF     | Desktop app 1.6.0: new icons                                | DONE        | docs/plan/FEATURE-25EF.md     |
| - PHASE01        | Replace the app icon and logo                               | DONE        | (in FEATURE-25EF.md)          |
| - PHASE02        | Release prep: desktop app 1.6.0                             | DONE        | (in FEATURE-25EF.md)          |
| FEATURE-D37E     | Drop the net8.0 targets                                     | DONE        | docs/plan/FEATURE-D37E.md     |
| FEATURE-CED6     | Update NuGet packages to latest                             | DONE        | docs/plan/FEATURE-CED6.md     |
| FEATURE-5E0B     | Remove the splash screen                                    | DONE        | docs/plan/FEATURE-5E0B.md     |
| FEATURE-394B     | Uniform About dialog                                        | DONE        | docs/plan/FEATURE-394B.md     |
| FEATURE-C7BF     | App icon in the output directory                            | DONE        | docs/plan/FEATURE-C7BF.md     |
| FEATURE-2EEB     | Catch unhandled exceptions                                  | DONE        | docs/plan/FEATURE-2EEB.md     |
| - PHASE01        | Hooks, policy and logging                                   | DONE        | (in FEATURE-2EEB.md)          |
| - PHASE02        | The error dialog                                            | DONE        | (in FEATURE-2EEB.md)          |
| FEATURE-22F0     | Linux install and uninstall scripts                         | DONE        | docs/plan/FEATURE-22F0.md     |
| FEATURE-C19D     | Publish scripts for Windows and Linux                       | DONE        | docs/plan/FEATURE-C19D.md     |
| FEATURE-AB6B     | Desktop app 1.7.0 release                                   | DONE        | docs/plan/FEATURE-AB6B.md     |
| FEATURE-62E1     | New icon set without the tile                               | DONE        | docs/plan/FEATURE-62E1.md     |
| FEATURE-3E44     | Windows MSI build script                                    | DONE        | docs/plan/FEATURE-3E44.md     |
| - PHASE01        | Vendor the Enigma.Msi worker CLI                            | DONE        | (in FEATURE-3E44.md)          |
| - PHASE02        | The buildmsi script                                         | DONE        | (in FEATURE-3E44.md)          |
| FEATURE-5897     | Desktop app 1.8.0 release                                   | DONE        | docs/plan/FEATURE-5897.md     |
| FEATURE-1AC4     | Frame-filling icon set (final3)                             | DONE        | docs/plan/FEATURE-1AC4.md     |
| FEATURE-F30B     | Desktop app 1.9.0 release                                   | DONE        | docs/plan/FEATURE-F30B.md     |
| CODE-REVIEW-3407 | [High] Log to a per-user folder                             | DONE        | docs/plan/CODE-REVIEW-3407.md |
| CODE-REVIEW-0371 | [High] Open rejects a null section                          | DONE        | docs/plan/CODE-REVIEW-0371.md |
| CODE-REVIEW-5C00 | [High] Commands do not await the InfoBar                    | DONE        | docs/plan/CODE-REVIEW-5C00.md |
| CODE-REVIEW-FDE1 | [Medium] Split MainWindowViewModel                          | DONE        | docs/plan/CODE-REVIEW-FDE1.md |
| CODE-REVIEW-5405 | [Medium] One MSI file-name rule                             | DONE        | docs/plan/CODE-REVIEW-5405.md |
| CODE-REVIEW-EF02 | [Medium] Build I/O failures are results                     | DONE        | docs/plan/CODE-REVIEW-EF02.md |
| CODE-REVIEW-A400 | [Medium] Library suite runs off Windows                     | DONE        | docs/plan/CODE-REVIEW-A400.md |
| CODE-REVIEW-20AF | [Medium] Test failure paths and dialogs                     | DONE        | docs/plan/CODE-REVIEW-20AF.md |
| CODE-REVIEW-9875 | [Medium] Coverage package for MTP v2                        | DONE        | docs/plan/CODE-REVIEW-9875.md |
| CODE-REVIEW-EC9A | [Medium] Host built in App, no static                       | DONE        | docs/plan/CODE-REVIEW-EC9A.md |
| CODE-REVIEW-DC81 | [Medium] Async profile file I/O                             | DONE        | docs/plan/CODE-REVIEW-DC81.md |
| CODE-REVIEW-E011 | [Medium] Virtualised build log                              | DONE        | docs/plan/CODE-REVIEW-E011.md |
| CODE-REVIEW-F941 | [Medium] Bound the safety net's memory                      | DONE        | docs/plan/CODE-REVIEW-F941.md |
| CODE-REVIEW-9E6E | [Low] Share the file-access filter                          | DONE        | docs/plan/CODE-REVIEW-9E6E.md |
| CODE-REVIEW-AF19 | [Low] Share repeated XAML styles                            | DONE        | docs/plan/CODE-REVIEW-AF19.md |
| CODE-REVIEW-8612 | [Low] Theme the error dialog icon                           | DONE        | docs/plan/CODE-REVIEW-8612.md |
| CODE-REVIEW-221E | [Low] Log fatal errors as Critical                          | DONE        | docs/plan/CODE-REVIEW-221E.md |
| CODE-REVIEW-1468 | [Low] Log completed operations                              | DONE        | docs/plan/CODE-REVIEW-1468.md |
| CODE-REVIEW-B614 | [Low] Worker defects exit with 2                            | DONE        | docs/plan/CODE-REVIEW-B614.md |
| CODE-REVIEW-13D2 | [Low] ThrowIfNull guard clauses                             | DONE        | docs/plan/CODE-REVIEW-13D2.md |
| CODE-REVIEW-17BF | [Low] Readable file-failure messages                        | DONE        | docs/plan/CODE-REVIEW-17BF.md |
| CODE-REVIEW-1A40 | [Low] Drop ConfigureAwait(true)                             | DONE        | docs/plan/CODE-REVIEW-1A40.md |
| CODE-REVIEW-3845 | [Low] CancellationToken on async seams                      | DONE        | docs/plan/CODE-REVIEW-3845.md |
| CODE-REVIEW-1675 | [Low] Observe the abandoned tasks                           | DONE        | docs/plan/CODE-REVIEW-1675.md |
| CODE-REVIEW-384A | [Low] Explicit MVVM properties                              | DONE        | docs/plan/CODE-REVIEW-384A.md |
| CODE-REVIEW-C893 | [Low] Await process exit in tests                           | DONE        | docs/plan/CODE-REVIEW-C893.md |
| CODE-REVIEW-D477 | [Low] Refresh stale packaging text                          | DONE        | docs/plan/CODE-REVIEW-D477.md |
| CODE-REVIEW-3185 | [Low] Cache the package validity                            | DONE        | docs/plan/CODE-REVIEW-3185.md |
| BUG-FF66         | System.Text.Json security patch                             | DONE        | docs/plan/BUG-FF66.md         |
| FEATURE-CEED     | Desktop app 1.10.0 release                                  | DONE        | docs/plan/FEATURE-CEED.md     |
| FEATURE-9BDE     | Every NuGet package at its latest                           | DONE        | docs/plan/FEATURE-9BDE.md     |
| - PHASE01        | Avalonia 12.2.2 and the Enigma UI set                       | DONE        | (in FEATURE-9BDE.md)          |
| - PHASE02        | Microsoft packages 11.0.1                                   | DONE        | (in FEATURE-9BDE.md)          |
| - PHASE03        | WixSharp 2.15.1                                             | DONE        | (in FEATURE-9BDE.md)          |
| FEATURE-6B11     | Desktop app 1.11.0 release                                  | DONE        | docs/plan/FEATURE-6B11.md     |
| FEATURE-8891     | Enigma shell window                                         | IN PROGRESS | docs/plan/FEATURE-8891.md     |
| - PHASE01        | Enigma.Avalonia.Desktop 1.6.0                               | DONE        | (in FEATURE-8891.md)          |
| - PHASE02        | The form becomes a page                                     | DONE        | (in FEATURE-8891.md)          |
| - PHASE03        | Shell window and status bar                                 | DONE        | (in FEATURE-8891.md)          |
| - PHASE04        | Navigation bar and settings page                            | DONE        | (in FEATURE-8891.md)          |
| - PHASE05        | Title bar buttons                                           | DONE        | (in FEATURE-8891.md)          |
| - PHASE06        | Shell settings section                                      | TODO        | (in FEATURE-8891.md)          |
| FEATURE-0DFA     | Desktop app 1.12.0 release                                  | TODO        | docs/plan/FEATURE-0DFA.md     |

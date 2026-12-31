# FEATURE-9BDE-PHASE03 — WixSharp 2.15.1

## Summary

`WixSharp_wix4` 2.14.2 → **2.15.1**. No code changed. With it, `dotnet list package --outdated` reports nothing
in any project.

**No MSI has been built with it: this run is on Linux.** What was checked instead is that WixSharp writes the
same WiX source from the same package, and that everything the worker relies on is unchanged.

## Files/modules touched

- Modified:
  - `Directory.Packages.props`, `README.md`
  - `src/Enigma.Msi.Worker/Enigma.Msi.Worker.csproj` (comment)
  - `tests/Enigma.Msi.Worker.UnitTests/{WixSharpBuildDirTests,Translation/WixSharpDriftTests}.cs` (comments)
  - `docs/roadmap.md`, `docs/plan/FEATURE-9BDE.md`
- Created: `docs/done/FEATURE-9BDE-PHASE03.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Owed on Windows, before a release that carries this:**
  - the whole suite, with the `net472` worker suite and its drift guards on real .NET Framework;
  - a real MSI build, and that it writes nothing into the seeded `.wixsharp`;
  - installing that MSI, which runs its dialogs.
- **An upstream slip, harmless here.** `WixSharp.MsiEventHost.exe` of 2.15.1 was built against WixSharp 2.15.0.0,
  so the worker's `.exe.config` now has a binding redirect for `WixSharp`. WixSharp only packs that program
  for event handlers in an external elevated process, and the worker declares none. An MSI that did would
  have to be tested: the redirect does not travel with it.
- **The vendored worker** in `packaging/windows/Enigma.Msi.Worker/` is still the 1.7.0 copy, with WixSharp 2.14.2.
  `buildmsi` builds the app's installer with that copy, so building the app's own MSI does not run
  WixSharp 2.15.1. Building one from the new app or with the new worker does.
- **Documentation sweep:** the version in `README.md`.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How far to check without Windows | Generate the WiX source with both versions and compare it | It covers WixSharp's part of a build up to the packing of the custom action and `wix.exe` |

## Build/test evidence

Baseline: see `FEATURE-9BDE-PHASE01.md`.

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**. The seed target passes and
  writes the same six files, in the worker's output and in the app's `worker/`.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: 309, 0 failed. **Worker suite on .NET 10, from a scratch
  copy: 93, 0 failed**, the drift guards for the enums, the dialogs and `.wixsharp` included.
- **WiX source, eight packages, 2.14.2 against 2.15.1:** identical once the assembly version in the dialogs' type
  names is set aside. The packages cover every `Wui` value, both scopes, the five compression levels, all the
  dialogs, and with and without Control Panel information and shortcuts. WixSharp ran on .NET 10 in scratch
  copies where six things were replaced, the same way in both: the registry lookup, the native packing of the
  custom action, the localization folder, the two dialog pictures and the check for .NET Framework.
- **Code read in both versions:** `Utils.WixsharpBuildDir`, `IsolateAsm` and the list of packed assemblies do not
  differ.
- **Assembly versions:** the four assemblies in the seed agree with each other on 2.15.1.0, and all 33 references
  inside the worker's folder resolve after the redirects.
- `dotnet list package --outdated` and `--vulnerable --include-transitive`: nothing reported.

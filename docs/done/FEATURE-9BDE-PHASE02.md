# FEATURE-9BDE-PHASE02 — Microsoft packages 11.0.1

## Summary

Microsoft.Extensions.Hosting and System.Text.Json 10.0.16 → **11.0.1**. No code changed.

**The app now carries its own System.Text.Json.** On `net10.0`, 1.10.0 used the one of the .NET 10 runtime.
Hosting 11 brings 11.0.1 along, so the app and the worker now run the same version. The app also gains
System.IO.Pipelines, System.Text.Encodings.Web and System.Diagnostics.DiagnosticSource 11.0.1.

## Files/modules touched

- Modified: `Directory.Packages.props`, `docs/roadmap.md`, `docs/plan/FEATURE-9BDE.md`
- Created: `docs/done/FEATURE-9BDE-PHASE02.md`

## Deviations & follow-ups

- **No deviation from the plan.**
- **Owed on Windows:** the worker on real .NET Framework with System.Text.Json 11, which the worker suite and an
  MSI build both run.
- **Documentation sweep:** only the comment in `Directory.Packages.props`, which now says why the two packages
  move together. The guides name no version.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| A test for the profile text across versions | None added; compared by hand | One build only ever contains one version. The library's own tests pin the format |

## Build/test evidence

Baseline: see `FEATURE-9BDE-PHASE01.md`.

- `dotnet build Enigma.Msi.slnx -c Release --no-incremental`: **0 warnings, 0 errors**.
- Library suite: 141, 0 failed, 1 skipped. Desktop suite: 309, 0 failed. Worker suite on .NET 10, from a scratch
  copy: 93, 0 failed.
- **Profiles, 18 files** (the eight committed ones, and ten made for this: non-ASCII, escapes, unknown and
  duplicate members, empty, malformed). The library was run once on 10.0 and once on 11.0.1:
  - the text it writes is byte-identical, and so are the error messages;
  - each version reads what the other wrote and writes it back unchanged.
- **The worker, on the same 18 files**, with the 10.0.16 and the 11.0.1 package: same result file, same output,
  same exit code. It ran on .NET 10.
- **Binding redirects:** the worker's folder holds 33 strong-named references to assemblies beside it. After the
  redirects of `Enigma.Msi.Worker.exe.config`, every one names the exact version on disk.
- **The app's real host and window** on Hosting 11, rendered headless: the same pixels as after PHASE01, but for
  the random GUIDs and the commit in About.
- `dotnet list package --vulnerable --include-transitive` and `--deprecated`: nothing reported.

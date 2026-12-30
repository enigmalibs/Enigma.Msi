# CODE-REVIEW-EC9A — [Medium] Host built in App, no static

## Summary

Finding `STYLE-01`. `App` is the one composition root: under the desktop lifetime it builds the host with
`Host.CreateApplicationBuilder` and the executable's folder as content root, starts it, and stops and
disposes it on `Exit`. `Program.AppHost` and the designer's second registration block are gone.
`Program.Main` keeps the exception hooks and the fatal log line.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-EC9A.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/App.axaml.cs`
  - `src/Enigma.Msi.Desktop/Program.cs`
- Created:
  - `docs/done/CODE-REVIEW-EC9A.md`
  - `tests/Enigma.Msi.Desktop.UnitTests/AppHostTests.cs`

## Deviations & follow-ups

- Without a desktop lifetime — the XAML designer, the headless tests — no service is created at all. Nothing
  in the markup asked for one.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Blocking on `StopAsync` | on a pool thread | `Exit` is raised on the UI thread with its dispatcher still installed; a continuation posted there would deadlock | clearing the thread's synchronization context, as `Main` did after the lifetime had ended |
| `CreateHost` is public | yes | the test builds the real composition, and the project has no `InternalsVisibleTo` | duplicating the registrations in the test |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 264/264 (3 new), the others unchanged.
A scratch program ran the real `App` under the classic desktop lifetime on the headless platform: the window
opened with its ViewModel and the quick start, closing it raised `Exit`, and the process ended with code 0;
the log shows the content root beside the executable and the host's shutdown.

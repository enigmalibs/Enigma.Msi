# CODE-REVIEW-EC9A — [Medium] Host built in App, no static

**Status:** DONE
**Type:** CODE-REVIEW (single-phase, finding STYLE-01, severity Medium)
**Branch:** `review/code-review-ec9a-host-in-app` — cut from the run-branch tip.
**Run:** review/2026-12-29-review-findings-fixes

## Objective

One composition, built where it is consumed, with the content root beside the executable.

## Context & constraints

Finding `STYLE-01` of [`docs/review/2026-12-29-solution.md`](../review/2026-12-29-solution.md), which holds its locations, consequence, recommended fix and rule.

## Design

`App.OnFrameworkInitializationCompleted` builds the host with `Host.CreateApplicationBuilder` and `ContentRootPath = AppContext.BaseDirectory`, only under the desktop lifetime; it starts it, and stops and disposes it on `Exit`. `Program.AppHost` and `BuildDesignerServices` go. `Program.Main` keeps the exception hooks and the fatal log line.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The designer and the headless tests | get no services | neither has a desktop lifetime, and nothing in the markup resolves one | keeping a second provider |
| Shutdown order | hooks detached, host stopped, host disposed, on `Exit` | a late report must not log through a disposed logger | leaving it in `Main` |

## Steps

1. Move the composition, delete the static and the designer copy.
2. Test that the host resolves the window's whole graph and that its content root is the base directory.

## Acceptance criteria

- [ ] `Host.CreateDefaultBuilder`, `Program.AppHost` and `BuildDesignerServices` no longer exist.
- [ ] The app starts, shows its window and exits cleanly.
- [ ] The build is warning-free and no test fails that the run's baseline did not already fail.

## Out of scope

Options or configuration files.

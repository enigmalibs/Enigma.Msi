# CODE-REVIEW-E011 — [Medium] Virtualised build log

## Summary

Finding `PERF-02`. The log pane draws only the lines in view and scrolls to the end once per burst of lines,
not once per line. A line wider than the pane now scrolls sideways; it was cut off before.

## Files/modules touched

- Modified:
  - `RELEASENOTES.md`
  - `docs/plan/CODE-REVIEW-E011.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/Views/MainWindow.axaml`
  - `src/Enigma.Msi.Desktop/Views/MainWindow.axaml.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/MainWindowTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-E011.md`

## Deviations & follow-ups

- **The control is still an `ItemsControl`**, over a `VirtualizingStackPanel`, where the plan had a
  `ListBox`: it virtualises the same way and brings no selection, hover or focus to style off.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Priority of the scroll | `Background` | each line is posted at the default priority, so the scroll runs once the queued lines are in | `Loaded`, which runs before them and would scroll per line again |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 270/270 (3 new), the others unchanged.
With a plain `StackPanel` the 5,000-line test fails; with the scroll made immediate the burst test fails.

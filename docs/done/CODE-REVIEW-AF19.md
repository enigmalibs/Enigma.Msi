# CODE-REVIEW-AF19 — [Low] Share repeated XAML styles

## Summary

Finding `XAML-01`. `App.axaml` holds the `hint`, `secondary`, `compact` and `compact wide` styles and the
`MonospaceFont` resource; the views use them and carry no copy.

## Files/modules touched

- Modified:
  - `docs/plan/CODE-REVIEW-AF19.md`
  - `docs/roadmap.md`
  - `src/Enigma.Msi.Desktop/App.axaml`
  - `src/Enigma.Msi.Desktop/Views/MainWindow.axaml`
  - `src/Enigma.Msi.Desktop/Views/QuickStartCard.axaml`
  - `src/Enigma.Msi.Desktop/Views/UnhandledErrorCard.axaml`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/MainWindowTests.cs`
  - `tests/Enigma.Msi.Desktop.UnitTests/Views/QuickStartCardTests.cs`
- Created:
  - `docs/done/CODE-REVIEW-AF19.md`

## Deviations & follow-ups

- The three dimmed texts change colour slightly: they take the theme's secondary foreground instead of 70%
  of the normal one.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Name of the wider button | `compact wide`, two classes | one style builds on the other | a second unrelated class |

## Build/test evidence

Baseline: `docs/done/CODE-REVIEW-3407.md`. 0 warnings; desktop suite 274/274 (2 new, which read the styled
values in the window and in the quick start card), the others unchanged. The first run had one failure, a
wrong expectation in the new test (one fix cycle).

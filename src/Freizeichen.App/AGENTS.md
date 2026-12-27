# Agent instructions for the app

Read the root `AGENTS.md` first; this adds the rules for the Avalonia views.

## Avalonia

Avalonia 12. Use the `avalonia-docs` MCP before reaching for an API from memory.

- Every `.axaml` declares `x:DataType`; compiled bindings stay on.
- App types are `internal` (CA1515): a view sets `x:ClassModifier="internal"` to match.
- Code-behind is view-only: focus and forwarding events to commands.
- Every text-less control gets an `AutomationProperties.Name`.
- Colours, type sizes, radii, fonts and icons come from
  [CodeForFire/brand](https://github.com/CodeForFire/brand), pinned in `brand.json`. Never edit a
  copy here, CI fails on it: change the brand repo, then `version` and `commit` in `brand.json`,
  and run `make brand-sync`. `Theme/Tokens.axaml` adds only the font families and `ControlHeight`.
- Use the tokens and classes (`display`, `overline`, `secondary`, `metric`, `status`,
  `Button.signal`), never a hard-coded colour, size or font in a view.
- Button labels are upper case (`SPEICHERN`), with the normal spelling as
  `AutomationProperties.Name`, because some screen readers spell out capitals. Field labels are not
  buttons and stay in normal case.
- Every new top-level `Window` calls `WindowsTitleBar.ApplyDarkMode` in `OnOpened`. Windows 10
  gets no dark title bar otherwise.

# Attribute Based Priority

An Oxygen Not Included mod that automatically adjusts duplicant work priorities based on their skill attributes.

## Features

- **Attribute-driven priorities** — each chore group's personal priority is set based on the duplicant's relevant skill level (e.g. high Construction skill → higher Build priority)
- **Auto-update** — optionally recalculates priorities every 4 seconds as skills change
- **Force-update button** — one-click manual recalculation from the Jobs screen
- **Distribute Duplicants** — spreads duplicants across schedules to balance skill coverage
- **Per-category ignore list** — skip specific chore groups (e.g. Art, Research) so their priorities remain untouched

## Priority Mapping

| Skill value | Priority set |
|---|---|
| ≥ 10 | Very High |
| ≥ 5 | High |
| ≥ -2 | Normal (uses "New Duplicants" default) |
| -3 | Low |
| -4 | Very Low |
| ≤ -5 | Disabled |

## Building

1. Clone this repository.
2. Adjust `GameFolder` in `AttributeBasedPriority.csproj` to point to your ONI `Managed` folder.
3. Build with Visual Studio or `dotnet build`.
4. The compiled DLL and `mod_info.yaml` are copied to the output directory automatically.

## Requirements

- Oxygen Not Included (base game or Spaced Out)
- [PLib](https://github.com/peterhaneve/ONIMods/tree/main/PLib) (bundled via NuGet)

## License

MIT

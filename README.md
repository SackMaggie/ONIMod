# ONIMod

A collection of mods for [Oxygen Not Included](https://www.klei.com/games/oxygen-not-included) by SackMaggie.

## Mods

| Mod | Description |
|---|---|
| [AttributeBasedPriority](AttributeBasedPriority/README.md) | Automatically adjusts duplicant work priorities based on skill attributes |

## Building

Each mod is a standalone C# project targeting `.NET 4.8`.

1. Clone this repository.
2. Open `Oxygen not included.slnx` in Visual Studio.
3. Set the `GameFolder` property in each mod's `.csproj` to your local ONI `Managed` folder.
4. Build — the compiled DLL is placed in the project's `bin/` output.

## Requirements

- Oxygen Not Included (base game or Spaced Out)
- Visual Studio 2022+ or the .NET SDK

## License

MIT

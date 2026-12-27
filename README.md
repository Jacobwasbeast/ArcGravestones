# ArcGravestones

A mod for Consoles Forever. When you die, a headstone keeps everything you carried and your experience.

- Use or break the headstone to take it all back. Every item returns to the slot it was in, including
  armor, the offhand and slots added by other mods, such as ArcCurios.
- If something else is in that slot, it moves to a free one. Items that don't fit stay in the grave.
- Nothing drops on the ground. Graves never expire, and explosions and bosses can't break them.
- If you fall into the void, the grave is at the last solid ground you stood on.
- A chat message gives the place after you respawn.

No grave appears with Keep Inventory on or in minigames.

## Options

Open them from **Options** on the mod's card in Mods/Packs, or from **Help & Options > Mod Options** in a world. Each
player can turn off the name and cause of death shown over a grave, the chat message, and the faces on headstones.

The host and moderators also get **World Options**. They are game rules, saved with the world:

| Rule | Default | |
| --- | --- | --- |
| `gravesEnabled` | `true` | Whether graves appear. When off, items drop as usual. |
| `gravesKeepExperience` | `true` | Whether graves hold your experience. When off, it drops as usual. |
| `gravesOpenToAll` | `false` | Whether everyone can open a grave, or only its owner. |

## Building

Needs ArcLoader 0.14 and Arc API 0.69 or later, in `../../ArcLoader` and `../../ArcLoaderAPI`.

```sh
dotnet build -c Release
```

Copy `bin/Release/net10.0` into the game's Mods folder as `ArcGravestones`.

## License

GPL 3.0 or later. See [LICENSE](LICENSE).

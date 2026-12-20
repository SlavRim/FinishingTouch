# Finishing Touches By The Best Builder

A RimWorld mod that leaves the finishing touch on quality buildings to your best builder.

## Description

The part of this section between the `DESCRIPTION` markers is the mod's description.
`rim-mod-tool sync` writes it to `Assets/About/About.xml` for the in-game mod list, and
`rim-mod-tool publish` uploads it to the Steam Workshop as BBCode. Edit it here, not in `About.xml`.

<!-- DESCRIPTION:START -->
Anyone can haul materials and do the bulk of the construction work, but only your **best builders**
may put the finishing touch on a building that has quality. That last step decides the building's
quality, so your masterwork statues and beds no longer depend on whoever happened to be nearby.

Supports RimWorld **1.3, 1.4, 1.5, 1.6 and 1.7**.

### How it works

- On each map, the colonist with the highest **Construction** skill is picked as the best builder.
  Only player-controlled colonists with Construction work enabled at a high enough priority count;
  ties go to the higher work priority.
- Other colonists build the frame up to the last moment and then leave it for the best builder.
- Buildings without quality (walls, floors, conduits…) are not affected.
- **Orders always win**: a colonist you order to build a frame (right-click, or prioritized work)
  may finish it, even if they are not the best builder.
- The best builder list is refreshed every in-game hour, and whenever work priorities or inspirations change.

### Settings

Click the **Finishing Touch** icon (a stack of bricks) in the bottom-right corner of the screen to open
the settings window. Settings are saved with each save file.

- **On/off switch** for the whole mod.
- **Best builder**: the current pick, their skill and priority, and a button to refresh the list now.
- **Priority**: only colonists with Construction at this priority or better are considered.
- **Several builders**: allow more than one colonist to finish buildings, by either
  - **Static**: everyone with a Construction skill of at least N, or
  - **Relative**: everyone within N levels of the best builder.
- **Skill corrections** used to rank builders:
  - **Inspired creativity**: add a bonus to the skill (default +4), or exclude inspired colonists instead.
  - **Production specialist** (Ideology): add a bonus to the skill (default +2).

### Compatibility

- Safe to add to or remove from an existing save.
- **Replace Stuff**: replace frames are handled like normal frames.
- **Incompatible with QualityBuilder**: the two mods don't cause errors, but together they can stop
  construction from ever finishing.
- With Dev Mode on, every allowed or refused finishing touch is logged with the reason.

### Languages

English, Japanese, Chinese (Simplified and Traditional), German, Russian, Spanish and Spanish (Latin America).

### Credits

- Original mod by **miyamiya**.
- Chinese translation by **塔洛斯**.
- Ported to RimWorld 1.5–1.7 by **Sl4vP0weR**.
<!-- DESCRIPTION:END -->

## Requirements

- [Harmony](https://github.com/pardeike/HarmonyRimWorld/releases/latest)

## Development

The mod is built with the [SlavRim Mod SDK](https://github.com/SlavRim/ModSdk). Requires the
.NET 10 SDK.

```powershell
dotnet tool restore
dotnet tool run rim-mod-tool setup     # find the game, write LocalPaths.props
dotnet tool run rim-mod-tool build     # build and deploy every supported version
dotnet tool run rim-mod-tool verify    # build all versions (Release) and validate the output
```

See [AGENTS.md](AGENTS.md) for the full command list, version-specific code, and translation rules.

## Supported versions

<!-- VERSIONS:START -->
| Configuration | Game | Target framework | Reference package |
|---|---|---|---|
| `1.3` / `1.3_DEBUG` | 1.3 | `net48` | `Krafs.Rimworld.Ref 1.3.3389` |
| `1.4` / `1.4_DEBUG` | 1.4 | `net48` | `Krafs.Rimworld.Ref 1.4.3901` |
| `1.5` / `1.5_DEBUG` | 1.5 | `net48` | `Krafs.Rimworld.Ref 1.5.4409` |
| `1.6` / `1.6_DEBUG` | 1.6 | `net48` | `Krafs.Rimworld.Ref 1.6.4871` |
| `1.7` / `1.7_DEBUG` | 1.7 | `net10.0` | `Krafs.Rimworld.Ref 1.7.5028` |
<!-- VERSIONS:END -->

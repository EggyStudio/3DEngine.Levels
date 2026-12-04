# TrenchBroom

The game config and the entity classes that let TrenchBroom draw a level of the Valve 220 map format
the module reads. An engine copies this folder into TrenchBroom's games folder, which its
preferences name, under the engine's own name, adds a file of its own classes beside `Levels.fgd`
and names it in `GameConfig.cfg`'s `definitions`, and gives TrenchBroom a game path holding a
`textures` folder, the engine's pictures of its materials.

A new face takes a scale of a sixteenth, so a picture of 512 pixels spans 32 units, a meter at the
units a meter a level takes when its `worldspawn` names none (`_units_per_meter`), and the brush
tool's 8, 16 and 32 unit grid ends on a meter's quarters.

The folder holds two games, which an engine copies side by side. The Valve one, `GameConfig.cfg`
and `Levels.fgd` in this folder, saves a level in the Valve map format and is the one for a level
of brushes alone. The Quake 3 one, `Quake3/GameConfig.cfg` and `Quake3/Levels.fgd`, saves a level in
TrenchBroom's `Quake3 (Valve)` format, which keeps the Valve texture axes of a brush face and takes
the patches TrenchBroom edits only under a Quake 3 format, so it is the one for a level that carries
patches. The two differ in the game's name and its format alone, and the tests hold the classes, the
tags and the fgd of the second to the first. A level names its format in the second comment of its
file, `// Format: Valve` or `// Format: Quake3 (Valve)`, which TrenchBroom writes and which
`Level.Format` reads and `Level.Write` writes back, so a level the module writes opens in the game
it was made for. `Level.Check` names a patch in a level whose format is Valve.

`Levels.fgd` names the classes the module reads, `worldspawn`, `info_player_start`, the movers
`func_door`, `func_button` and `func_rotating`, `trigger_once`, the lights and `tree`, a tree of a
species' name and a seed that an engine grows through the species it has registered. Every class
but `worldspawn` takes a `targetname` through the base class `Named`, which an output's target
names, and a door, a button and a trigger declare the events the module's tests send, `OnOpen`,
`OnClose`, `OnPressed` and `OnTrigger`, each a keyvalue of the target name, the input, its
parameter, the delay and the times, split by commas. A `light` is a point light, a `light_spot` a spot and a `light_environment` the sun,
their `_color` in sRGB from 0 to 255 a channel, their `intensity` in lumens for a point or a spot
and in lux for the sun, and a spot's `_inner_cone` and `_cone` in degrees from its axis. A spot and
the sun face along the arrow TrenchBroom draws for their `angles`.

`GameConfig.cfg` tags the four tool materials, `tools/clip`, `tools/nodraw`, `tools/skip` and
`tools/trigger`, as faces and the brushes of a `trigger` class as brushes, each drawn partly
transparent, so the editor's view filter shows or hides them and its tag toggles pick them. The
tests hold the faces' patterns to the tools `LevelTools` names and the brush tag to the classes the
fgd names.

`examples/room.map` is a room of every class `Levels.fgd` names, written by the module's tests,
which hold the file to what they write.

A brush entity holds Bezier patches beside its brushes, each written inside a brace of its own as

```
{
patchDef2
{
proto/stairs
( 3 3 0 0 0 )
(
( ( -128 -16 0 0 0 ) ( -80 -16 192 0 1 ) ( -32 -16 0 0 2 ) )
( ( -128 0 0 1 0 ) ( -80 0 192 1 1 ) ( -32 0 0 1 2 ) )
( ( -128 16 0 2 0 ) ( -80 16 192 2 1 ) ( -32 16 0 2 2 ) )
)
}
}
```

a material, the grid's columns and rows, then each column's points as the file's x, y and z and the
point's u and v in picture repeats. Each side is an odd number from three, and one patch holds one
3 by 3 part for each two columns and two rows, so a long pipe is one patch. The module reads
`patchDef2` and takes a `patchDef3`, whose grid carries its own subdivision, as a fault. It cuts a
patch into triangles at a detail the host asks for, `LevelGeometry.Tessellate`, and the front of a
patch is the side its column direction crossed with its row direction points to. The grammar is
the Quake 3 map format's, as TrenchBroom's parser reads it and its tests write it, the first number
of the size line the count of lines and the second the points on each. That grammar is taken from
the editor's source and not from a level the editor wrote, and the front of a patch is the module's
own rule and not one read off the editor's view, since the editor was not run for either.

`examples/patches.map` is a floor with an arch and a pipe, each a patch, in the `Quake3 (Valve)`
format and written by the module's tests, which hold the file to what they write. It is opened
under the Quake 3 game.

An `info_spawn` is a point where a player or an item is put, its `kind` `player`, which is the
default, or `item`, its `item` the name of what is put there, left blank for the host to choose,
and its `angle` the way it faces, so `info_player_start` is a spawn point of a player and takes no
kind. The module names no item, so the host reads the name as it does a tree's species. A
`sound_volume` is a brush entity of the volume a listener stands in, its `room` the name of the
room whose acoustics apply there and its `ambience` the name of the sound heard there, either
blank, and a volume of neither is a fault `Level.Check` names. The host binds both names to the
volume's `targetname`, and `LevelGeometry.InsideVolume` says whether a point is in it. Its brushes
are best given the `tools/trigger` material, which is neither drawn nor collided with.

`examples/spawns.map` is a hall and a yard, each a sound volume, with a player's start, a spawn
point of a player and two of an item, written by the module's tests, which hold the file to what
they write.

The classes Levels.fgd names are these, each with its keys and their defaults and the reader that
reads it, the table written from the fgd by the tests.

<!-- written by FgdTests from Levels.fgd -->

| Class | Keys, with their defaults | Read by |
|---|---|---|
| `worldspawn` | `_units_per_meter` 32, `_sky`, `_ambient` 255 255 255, `_ambient_lux` 0 | `Level.UnitsPerMeter`, `LevelEntity.Ambient` |
| `info_player_start` | `targetname`, `angle` 0 | `LevelEntity.Placement`, `LevelEntity.Spawn` |
| `info_spawn` | `targetname`, `kind` player, `item`, `angle` 0 | `LevelEntity.Spawn` |
| `light` | `targetname`, `_color` 255 255 255, `intensity` 800, `range` 10, `style` 0, `pattern` | `LevelEntity.Light` |
| `light_spot` | `targetname`, `angles` 0 0 0, `_color` 255 255 255, `intensity` 800, `range` 10, `_inner_cone` 25, `_cone` 30, `style` 0, `pattern` | `LevelEntity.Light` |
| `light_environment` | `targetname`, `angles` 0 0 0, `_color` 255 255 255, `intensity` 100000, `style` 0, `pattern` | `LevelEntity.Light` |
| `tree` | `targetname`, `species`, `seed` 0 | `LevelEntity.Tree` |
| `func_door` | `targetname`, `angle` 0, `lip` 8, `speed` 100, `wait` 3, `OnOpen`, `OnClose` | `LevelEntity.Travel`, `LevelEntity.Timing`, `LevelEntity.Outputs` |
| `func_button` | `targetname`, `angle` 0, `lip` 4, `speed` 40, `wait` 1, `OnPressed` | `LevelEntity.Travel`, `LevelEntity.Timing`, `LevelEntity.Outputs` |
| `func_rotating` | `targetname`, `speed` 100, `spawnflags` 0 | `LevelEntity.Spin` |
| `trigger_once` | `targetname`, `OnTrigger` | `LevelGeometry.Volume`, `LevelEntity.Outputs` |
| `sound_volume` | `targetname`, `room`, `ambience` | `LevelEntity.Sound`, `LevelGeometry.Volume` |

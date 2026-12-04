[Devlog](https://github.com/EggyStudio/3DEngine.Levels/blob/main/DEVLOG.md) [Cheatsheet](https://github.com/EggyStudio/3DEngine.Levels/blob/main/CHEATSHEET.md)

# Levels

![](.github/assets/readings/2026-11-22-room-meshes.webp)

The example room's brushes as the meshes the module makes from them, seen from the south-east.

Levels is a library an engine takes as a git submodule, for the reader of the Valve 220 map format,
the meshes and collision shapes made from its brushes, and the TrenchBroom configuration and FGD
file those maps are edited with. It references no engine, and an engine implements the interfaces it
declares where it binds the module.

## Taking it into an engine

An engine adds the repository as a git submodule under `modules/` and references its project, here
from a project one folder below the engine's root.

```bash
git submodule add https://github.com/EggyStudio/3DEngine.Levels.git modules/Levels
```

```xml
<ProjectReference Include="..\modules\Levels\Levels\Levels.csproj" />
```

A clone of the engine fetches the module with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it, and a workflow checks it out with
`submodules: true` on `actions/checkout`. A change the engine uses is committed and pushed here
before the engine's commit that moves its pointer, so the engine's history never names a commit
this repository does not have.

## Binding it in your engine

The module reads a level and gives out its data, and an engine makes its own meshes, bodies, lights
and entities of it. Its assembly is `3DEngine.Levels`, and its types stand in the namespace
`Levels`. The module opens no window and no graphics device, reads no file but through an
interface, and declares two interfaces for what it needs of an engine.

| Interface | What the engine answers |
|---|---|
| `ILevelFiles` | Whether a file stands at a relative path with forward slashes, and its bytes, which a level and its pictures are read through |
| `ILevelMaterials` | How many texels a material's picture spans each way, or nothing where it has none |

`LevelPictures` is an `ILevelMaterials` over an `ILevelFiles`. It finds a material's picture as a
PNG or a JPEG of its name under `textures/`, and gives a name under `proto/` a prototype's picture
of 512 texels, which the engine draws by the slot of the rest of the name. An engine that names its
pictures another way implements `ILevelMaterials` itself.

The types a binding reads, each in the namespace `Levels`, are these.

| Type | What it is |
|---|---|
| `Level` | A level file, read by `Level.Parse`, or by `Level.Load` from a path or through an `ILevelFiles`, and written by `Level.Write` or `Level.Save`, in the `Level.Format` it was read with, `Level.ValveFormat` or `Level.Quake3ValveFormat`, with its entities, handed to the engine one by one by `Level.ReadEntities` with a fault naming the entity, and `Level.UnitsPerMeter`, `Level.Check`, every problem of the level at once, `Level.Targeted`, the entities a target name names, `Level.Flattened`, the view a binding reads in which TrenchBroom's layers and groups are the world and a layer omitted from export is left out, and `Level.Doorway`, a wall's brushes around a rounded opening |
| `LevelEntity` | An entity, its keyvalues in order, its brushes and its Bezier patches, read by `Placement`, `Light`, `Tree`, `Spawn`, `Sound`, `Number`, `WholeNumber`, `Point`, `KeysText`, `Outputs`, `Travel`, `Timing`, `Spin` and `Ambient`, written back by `Place`, `SetLight` and `SetTree`, each writing only what differs so a level saved unedited is the same text, and called by `Name` |
| `LevelBrush` | A brush, a convex solid of its faces' planes, its polygons from `Polygons` and its shapes from `Box`, `Wedge`, `Prism` of any convex outline, `Slab` of a ground outline, `Arch`, `Wall` and `Ramp` between two points, `Along`, `Turned` and `Moved`, and how far a ray meets it from `Hit` |
| `LevelPatch` | A quadratic Bezier patch, a grid of control points of an odd number of columns and rows from three, and a material, which `LevelGeometry.Tessellate` cuts into triangles |
| `LevelPatchPoint` | One control point of a patch, its position and its texture coordinates in picture repeats |
| `LevelFace` | A face, its plane through three points, its material and its mapping of two axes, offsets, a rotation and two scales |
| `LevelPoint` | A point or a way in the file's units with Z up, turned into meters by `Meters`, with `Dot`, `Cross` and `Length` |
| `LevelPlacement` | Where an entity stands in meters and how it is turned, a `Vector3` and a `Quaternion` |
| `LevelGeometry` | The brushes as meshes (`Meshes`), as convex hulls (`Hulls`), as their colliding faces (`Collision`), as a trigger's volume (`Volume`, `InsideVolume`) and as one shape of triangles (`Triangles`), a patch as a mesh at a detail the host asks for (`Tessellate`), how far a ray first meets any of a set of brushes (`Hit`), whether a point lies inside a brush (`Inside`), the cells of a grid a brush or an entity fills (`Cells`) boxes that fill cells given (`Brushes`), the faces open cells share (`Portals`), the open cells one cell sees (`Visible`), and a picture's size from its header (`PictureSize`) |
| `LevelMesh` | One material's triangles, their positions, normals, texture coordinates and indices |
| `LevelHull` | One brush's corners in meters, a convex hull for a body |
| `LevelTriangles` | An entity's triangles as one shape for a static body |
| `LevelPicture` | A material's picture as `LevelPictures` finds it, its path and its size in texels |
| `LevelLight` | A light in physical units, its kind, place, way, color, strength, range and cones |
| `LevelLightKind` | A light's kind, `Point`, `Spot` or `Directional` |
| `LevelTree` | A tree, the name of its species and its seed |
| `LevelSpawnKind` | What a spawn point is for, a player or an item |
| `LevelSpawn` | A spawn point, its kind, the name of the item it holds, its place and the way it faces |
| `LevelSound` | A sound volume, its name, the room and the ambience the host binds to it by that name |
| `LevelOutput` | An output, an event an entity fires and the input, parameter, delay and times it sends the entities its target names |
| `LevelProblem` | A problem `Level.Check` names, the entity it stands in, its key or its brush, and a sentence |
| `LevelTools` | The tool materials' names and whether a face of a material is drawn and collides |
| `LevelSpin` | How a rotating part turns, its axis in meters and its degrees a second |
| `LevelAmbient` | The world's sky name and its ambient light's color and lux |
| `LevelTiming` | A door's or a button's speed in meters a second and its wait in seconds |
| `LevelCell` | A cell of a grid a level's brushes fill, its index along each axis and its material |
| `LevelCellIndex` | The place of a cell of that grid, its index along each axis |
| `LevelPortal` | The face two open cells share, the cell of the lesser index and the one beyond it |

What the module gives out stands on these conventions.

| Quantity | Convention |
|---|---|
| Length | Meters, the file's units over `Level.UnitsPerMeter`, 32 where `worldspawn` names none |
| Axes | Y up and right-handed, the file's (x, y, z) at (x, z, -y), an entity facing minus Z |
| Triangles | Counterclockwise seen from outside, each face's corners its own |
| Texture coordinates | A texel over the picture's size, its top left at (0, 0) and V growing down it, as TrenchBroom draws a material; an engine that samples from the bottom left takes 1 minus V; a scale of a thousandth or less either way, nothing among them, counts as one, as TrenchBroom counts it |
| Angles | Degrees, a pitch above zero looking down |
| Color | Linear sRGB from 0 to 1, decoded from the file's sRGB of 0 to 255 |
| Light | Lumens for a point over the whole sphere and for a spot over its outer cone, lux for the sun, a range in meters within which the light falls as the inverse square of the distance times glTF's KHR_lights_punctual window, 1 minus (d over the range) to the fourth, nothing at the range and past it (`LevelLight.IlluminanceAt`), an engine with another window giving more or less light near the range, a spot's cones in degrees from its axis, full inside the inner and between the two the square of a ramp in the angle's cosine, as glTF's KHR_lights_punctual gives a spot's falloff; an engine whose spot takes the lumens of a point light of the same candelas gives it the lumens times 2 over 1 minus the outer cone's cosine |
| Materials | A name under `proto/` is a prototype's slot over a picture of 512 texels, and any other a PNG or a JPEG of its name under `textures/`, the layout `LevelPictures` reads; an engine that lays its pictures out otherwise implements `ILevelMaterials` |
| Patches | A `patchDef2` of a brush entity is a quadratic Bezier patch, its grid of control points listed column by column, each 3 by 3 part cut into `detail` steps a side by `LevelGeometry.Tessellate` (8 where none is given, up to 64) with the parts' shared edges one row of vertices, its texture coordinates the grid's in picture repeats and its front the side the column direction crossed with the row direction points to, in the file's right-handed axes; the meshes and the collision of an entity take its patches beside its brushes at the `patchDetail` they are given, and the cells and so the sight a level has take the cells the tessellated triangles touch, each with the patch's material; a `patchDef3` is a fault, and a level that carries patches is `Level.Quake3ValveFormat`, edited in the Quake 3 game of `TrenchBroom/Quake3`, which `Level.Check` holds it to |
| Spawns and sounds | An `info_spawn` or an `info_player_start` is a `LevelSpawn` of a `LevelSpawnKind`, a player or an item, the item's name where it has one, its place in meters and the way its angle faces, by `LevelEntity.Spawn`; a `sound_volume` is a `LevelSound` of a name, a room and an ambience, which the host binds by that name, and its brushes are the volume `LevelGeometry.InsideVolume` tests; the module names no item, room or ambience, and `Level.Check` names a volume of neither room nor ambience |
| Collision | An entity's brushes and patches as one shape of triangles for a static body (`LevelGeometry.Collision`), or as a convex hull a brush (`LevelGeometry.Hulls`) |
| Sky and ambient | The world's `_sky` is a name for the engine to resolve, and its `_ambient`, sRGB from 0 to 255, and `_ambient_lux` the light every surface takes where no light reaches, white and 0 where none is given (`LevelEntity.Ambient`) |
| Light styles | A light's brightness follows its `pattern`, letters a to z ten a second and around again, a none, m its strength and z 25 over 12 of it, or the one of the map format's twelve conventional patterns its `style` numbers, 0 steady (`LevelLight.StyleAt`) |
| Volumes | A trigger's volume is a convex hull a brush whatever its material (`LevelGeometry.Volume`), and a place in meters stands in it where it stands in any brush by the half-open rule of Cells (`LevelGeometry.InsideVolume`) |
| Tool materials | A face of `tools/clip` or `tools/nodraw` collides and is not drawn, one of `tools/trigger` is neither, its brush a volume its entity reads, and one of `tools/skip` is left out of every mesh and shape (`LevelTools`) |
| Names | An entity is called by its `targetname`, else its class, else `entity` and its index (`LevelEntity.Name`) |
| Cells | A grid of cells of a given size in meters from the level's origin, Y up, a cell filled where its middle lies inside a brush, a point on a face inside where the face looks toward lesser X, else lesser Y, else lesser Z in the file's axes, so two touching brushes never fill one cell; a cell's material the one most of its outer sides are covered by, each side by the face whose way out is nearest its own, a tie to the side met first among up, down, plus X, minus X, plus Z and minus Z, a cell with no outer side its top's, and a cell two brushes fill the first brush's (`LevelGeometry.Cells`); cells made back into boxes (`LevelGeometry.Brushes`) taken in order of material, then up, then Z, then X, each box grown along X, then Z by whole rows, then up by whole layers, so the boxes give the cells back |
| Visibility | A cell is open where it lies within two corners given, inclusive, and no filled cell holds its index; a portal is the face two open cells share, a cell differing by one along one axis, listed by the lesser cell along X, then Y, then Z and by axis (`LevelGeometry.Portals`); a cell sees an open cell when the straight line from its middle to the other's passes open cells alone, the walk stepping into the cell whose side the line crosses next and, where it crosses two or three at once, touching every cell that shares that edge or corner and stopped by any of them filled, in whole numbers so sight is mutual (`LevelGeometry.Visible`), its cost for every cell the open cells squared times the longest line, fit for a few thousand cells, and a door's cells left out of the filled ones give an open door |
| Outputs | The entity I/O form a level editor writes, a keyvalue whose key is the event and whose value is the target name, the input, its parameter, the delay in seconds and the times it fires, -1 for every time, five fields split by commas or by U+001B; a value of other than five fields is no output, and a target name beginning with `!` is the engine's to resolve |
| Movers' timing | A door or a button moves at its `speed`, units a second, and waits its `wait`, seconds, before it returns, below 0 to stay, 100 and 3 for a door and 40 and 1 for a button where none is given (`LevelEntity.Timing`) |
| Rotating parts | A `func_rotating` turns at its `speed`, 100 degrees a second where none is given, about an axis through its place, the file's X where its `spawnflags` hold 4, its Y where they hold 8, else the vertical, the other way where they hold 2 (`LevelEntity.Spin`) |
| Doors | A `func_door` or a `func_button` moves the way its `angle` gives, in degrees about the vertical, -1 up and -2 down, by the size of the box round its brushes that way less its `lip`, 8 units for a door and 4 for a button where none is given, the keys Levels.fgd names (`LevelEntity.Travel`) |
| Faults | A key or a brush the reading cannot take is a `FormatException` naming the entity's index and name, through `Level.ReadEntities` |

An engine with Z up or left-handed axes turns the positions, normals and turns it is given, and an
engine that takes clockwise triangles as their front takes each triangle's corners in the other
order.

The smallest binding reads a level from a folder through its files, draws each brush entity's meshes
and makes them one static body, makes each light, and hands every other entity to the engine by its
class. `IWorld` stands for the engine's own calls.

```csharp
using System.Numerics;
using Levels;

// What an engine makes of a level, each method one of the engine's own calls.
public interface IWorld
{
    // A mesh drawn with its material, by the picture found for it or the slot of its name, its
    // positions about a place in meters.
    void Draw(LevelMesh mesh, string slot, LevelPicture? picture, Vector3 at);

    // A static body of the triangles, about a place in meters.
    void Collide(LevelTriangles triangles, Vector3 at);

    // A light in physical units.
    void Light(LevelLight light);

    // An entity placed, for the engine to make what its class is, a player's start or a tree.
    void Spawn(LevelEntity entity, LevelPlacement placement);
}

// The files a level's pictures are read from, a folder on the disk.
public sealed class FolderFiles(string root) : ILevelFiles
{
    public bool Exists(string path) => File.Exists(Path.Combine(root, path));

    public byte[] ReadAllBytes(string path) => File.ReadAllBytes(Path.Combine(root, path));
}

public static class LevelBinding
{
    // Reads a level from a folder of the engine's files and makes it in the world.
    public static void Load(string root, string path, IWorld world)
    {
        var files = new FolderFiles(root);
        var level = Level.Load(files, path).Flattened();
        var units = level.UnitsPerMeter;
        var pictures = new LevelPictures(files);
        level.ReadEntities((index, entity) =>
        {
            var placed = entity.Placement(units);
            if (entity.Brushes.Count > 0)
            {
                var meshes = LevelGeometry.Meshes(entity, units, placed.Position, pictures);
                foreach (var mesh in meshes)
                {
                    var picture = pictures.Find(mesh.Material);
                    world.Draw(mesh, LevelPictures.Slot(mesh.Material), picture, placed.Position);
                }

                world.Collide(LevelGeometry.Collision(entity, units, placed.Position), placed.Position);
            }

            if (entity.Light(units) is { } light) world.Light(light);
            else world.Spawn(entity, placed);
        });
    }
}
```

`TrenchBroom/examples/room.map` is a level of every class the module reads, a room with a door, a
ramp, the three lights, the player's start and a tree, to open in TrenchBroom and load first; the
tests load it through this binding. The tests' host, `Levels.Tests/Host/LevelBinding.cs`, is this
code, and the tests run it against a level and a folder of pictures with no engine, so the build and
the suite hold the binding to the module.

![](.github/assets/readings/2026-12-03-item-10-patches-tessellated.webp)

`TrenchBroom/examples/patches.map` is a floor with an arch and a pipe, each a patch, in the
`Quake3 (Valve)` format, to open under the Quake 3 game, and the picture above is the two cut into
triangles at a detail of 1, 2 and 8, the arch a flat strip at 1 because a curve passes through its
feet alone and the pipe a round of eight sides at 2. The picture is made from the module alone by
`build/sheet/patches.sh`.

![](.github/assets/readings/2026-12-03-item-11-spawns-and-sound-volumes.webp)

`TrenchBroom/examples/spawns.map` is a hall and a yard, each a sound volume, with a player's start, a
spawn point of a player and two of an item, and the picture above is the level from above as the
module reads it, each spawn point's way marked and each volume labeled with the room and the
ambience it names. The picture is made from the module alone by `build/sheet/spawns.sh`.

## Building and testing

The tests take the checks every module keeps from the Tools module, a git submodule under
`modules/Tools`, so a clone fetches it with `git clone --recurse-submodules`, or with
`git submodule update --init` in a clone made without it. With the .NET 10 SDK:

```bash
dotnet build Levels.slnx
dotnet test Levels.Tests
```

## License

The Mozilla Public License 2.0, in [LICENSE](LICENSE).

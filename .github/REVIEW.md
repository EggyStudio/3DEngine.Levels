# Review

Reviewed up to `3ca2ac0`, item 2, pushed at 12:31 on 2026-10-31 with `751c272`, item 1, after the
repository's first commit, its run green at 12:35 on the three systems in about three minutes, the first
of this repository. After it `6b10049`, item 3's first part, pushed at 14:13, its run green at
14:15, the format and the geometry moved as they were under the namespace Levels, LevelPoint's
conversions on System.Numerics.Vector3, Level.Load and Save on plain file paths through the BCL with
an engine handing its own asset's text to Level.Parse (N 2.1), two cross-references to the engine's
spawner made plain words, InternalsVisibleTo for the tests; 17 of 17 tests, the strict build clean,
no engine named. After it `01c44b0`, the second part, pushed at 14:15, its run green at 14:18,
LevelGeometry.Meshes giving a LevelMesh a material in first-named order with Vector3 positions and
normals, Vector2 texture coordinates and uint indices in meters with Y up, a face's corners fanned
counterclockwise from outside, LevelGeometry.Hulls a LevelHull a solid brush, Texel and PictureSize
public, ILevelMaterials.PictureSize the engine's answer (N 2.1) and the level's units a meter
without one; 21 of 21 tests, the strict build clean. After it `a01b2df`, the third part, pushed at
14:18, its run green at 14:21, TrenchBroom's GameConfig.cfg with the Valve format alone and a scale
of a sixteenth, Levels.fgd with worldspawn's units a meter and info_player_start, a README saying an
engine copies the folder under its own name and lists its own fgd beside, TrenchBroomTests on the
config's format and scale and the fgd's key, AGENTS.md's TrenchBroom row; 23 of 23 tests, the strict
build clean. Item 3 is done in its three parts. Both commits keep the form, the three-mark subject,
one sentence, the repository's identity as author and committer, no trailer (N 7.2 and N 7.6 kept at the
first commit); the library references no engine (N 2.1). The documents are the engines' with the
engine's name replaced and the engine-only lines dropped, COMMITS.md the game's with N 7.1's pointer
rule in place of the legacy branch line, .gitignore with the dump folder, .claude and .ref;
AGENTS.md's devlog row carries no link until DEVLOG.md exists and its table of areas gains the rows
item 2 adds. The skeleton sets ImportDirectoryBuildTargets false, since a submodule under modules/
would inherit an engine's Directory.Build.targets, makes a missing summary an error, loads the
assembly by name in its one test, and build/version.sh prints 0.1.0; the strict build 0 warnings and
0 errors, the test passing. After it `a93b2b8`, the norm alone, the seven repositories named, pushed
at 14:51 on 2026-11-03, with no run since the build passes over the review's files; it keeps the
form. Before it `b40fa1d`, the repository's first commit alone.

## Now

The order set on 2026-10-31 for the six modules, this one holding the Valve 220 map
format's reader, the brushes to meshes and collision, and the TrenchBroom config and fgd. The
documents first, then the rest as the other projects have it, then the engines taking the module.
Items 1 and 2 are the game's session's, being free while the game waits on the engine's package;
item 3 is the session's that owns the code today; item 4 is each engine's session's. Among the six
this module comes third, after Modeling, on Modeling.

1. **The documents, one commit.** AGENTS.md on the game's shape (one paragraph saying what the
    module is and that no engine is referenced, N 2.1; the documents table with STYLE, COMMITS,
    REVIEW, NORM and DEVLOG; building and testing; Where things are with a row a folder; the
    conventions, the commit form among them), README.md (what the module is, how an engine takes it
    as a submodule, `dotnet build` and `dotnet test`), `.github/STYLE.md`, `COMMITS.md` and
    `CODE_OF_CONDUCT.md` as the engines' with the engine's name replaced, `.gitignore` of the
    engines' shape with `/.github/dump/` in it, `.gitattributes`. The game's AGENTS.md and the
    engines' documents are the models; nothing is written that the module does not have yet. This
    commit is the first test of the commit form here, N 7.2 and N 7.6, read by the reviewing session
    before it is pushed. Done at `751c272`.

2. **The skeleton, one commit after item 1.** `Levels.slnx`, `Levels/Levels.csproj` as a class
    library on net10.0 with `Nullable` and `ImplicitUsings` in `Directory.Build.props`,
    `Levels.Tests/` on xunit with one test that the library loads, `build/version.txt` at `0.1` and
    `build/version.sh` as the engines', and `.github/workflows/build.yml` on a push, `test (os)` on
    ubuntu-24.04, windows-latest and macos-15 with `dotnet build Levels.slnx -warnaserror` and
    `dotnet test Levels.Tests --no-build`, a time limit on every job with its reason, `permissions`
    read and the engines' concurrency group. Green on the three systems before item 3. Done at
    `3ca2ac0`.

3. **The code's move.** The source is BevyCSharp's Levels, moved as it is, each engine binding the
    meshes and the collision to its own world; 3DEngine reads the format through this module for the
    first time. One commit a part, the tests coming with the code, the strict build and the suite
    green, a Shared line in the engines' REVIEW.md when a part lands. Items written by the reviewing
    session when item 2 is green and the owning session is free. The parts, proposed by BevyCSharp's
    session on 2026-10-31 at 14:10 and taken, one commit each with the tests beside the code, the
    namespace `Levels`. First the format and the geometry as they are, Level with its reading,
    writing and shapes, LevelEntity, LevelFace, LevelBrush and its shapes, LevelPoint, the two Vec3
    conversions becoming System.Numerics.Vector3, with LevelTests' parse, round trip, refusals,
    corners and meters and LevelShapesTests. Second the meshes and the collision as data without the
    edit mesh, so this module waits on nothing of Modeling's, Level.Meshes giving a LevelMesh a
    material with Vector3 positions and normals, Vector2 texture coordinates and uint indices in
    meters with Y up, the texel arithmetic and the PNG and JPEG size reader moving with it, the
    brushes giving a LevelHull a solid brush with its corners and planes in meters, convex, and a
    material's picture size coming through an interface the engine implements (N 2.1), with tests of
    the texels, the normals and the hull counts. Third TrenchBroom's GameConfig.cfg and a base fgd
    with worldspawn and info_player_start, an engine's own classes staying in its own fgd; the
    prototype pictures stay in BevyCSharp until Modeling's move, since the modeling paints them.
    Done at `a01b2df`, the parts at `6b10049`, `01c44b0` and `a01b2df`.

4. **The engines take the module.** Each engine adds this repository as a git submodule under
    `modules/` and references its project, its workflows checking submodules out, its own folder for
    this code becoming the binding of the module's interfaces (N 2.1) and the rest deleted; a change
    used by an engine is committed here first and pushed before the engine's commit that moves the
    pointer. One commit an engine, after item 3's first part. For BevyCSharp, its item 85, the
    binding keeps Levels.Load and Spawn renamed LevelSpawner (Decision 6), the entities, transforms,
    LevelKeys, the class registry, the materials by name, Render.CreateMesh from a LevelMesh and
    Bepu bodies from a LevelHull, a convex hull a brush in place of one mesh collider,
    WritePrototypePictures, the console commands, FeatureTestLevelTests and docs/levels.md pointing
    here. BevyCSharp took it at `f4e99658` on 2026-10-31, its item 85; 3DEngine's binding is open.

5. **The middle dot out.** Since 2026-11-08 the middle dot is used nowhere;
    `Levels/LevelFace.cs`'s doc comment says the texel's coordinates with the word dot or in words
    in place of `p · UAxis` and `p · VAxis`, and STYLE.md's Punctuation gains the sentence that the
    middle dot is not used, a row of links separated by a space, a list by commas and a product said
    in words. With the next batch here. Done. The tree holds the mark only in STYLE.md's sentence
    saying it is not used and in this file's quotation of it, read on 2026-11-30; archived the tick
    after.

6. **The FGD declares what the code reads.** Chosen on 2026-12-02 from the session's read of the
    tree against the README. No class declares targetname, target or the output keys, and there is
    no trigger class though the tools and the geometry read tools/trigger; the FGD gains them, and a
    test holds that every key an accessor reads is declared by the class that reads it, beside the
    FGD tests. One commit.

7. **TrenchBroom's tags filled.** Chosen on 2026-12-02 from the session's read of the tree against
    the README. The game configuration's brush and face tags are empty, so clip, nodraw, trigger and
    skip cannot be picked or hidden in the editor; the tags are written from the tools' list and
    read against it by the TrenchBroom tests. One commit.

8. **The cells' visibility.** Chosen on 2026-12-02 from the session's read of the tree against the
    README. No cell says which others it sees; a portal list from the filled cells, each portal the
    open face between two cells, and the cells a cell sees through them, with a test on the example
    room's door. One commit.

9. **Texture alignment against TrenchBroom's texels, and the round trip.** Chosen on 2026-12-02 from
    the session's read of the tree against the README. The texel tests hold the arithmetic and the
    two axes but no face rotated or scaled against TrenchBroom's own texels, and whether an edited,
    saved and reloaded level holds to the bit is read in the writing tests first; the gaps found
    become the tests, read against TrenchBroom's texel placement for a rotated and a scaled face.
    One commit. Curved surfaces beyond brushes and the entity classes a level needs beyond lights,
    movers and triggers are questions put above this review before any item.

10. **Bezier patches.** Chosen on 2026-12-03 from three ways put as a selection. The level format
    carries quadratic Bezier patches beside its brushes, the smallest curved surface a brush format
    can hold, for arches, pipes and terrain edges; the format gives a patch its control grid and its
    material, the library tessellates it to a mesh at a level of detail the host asks for, and the
    sight and the corner rule take the tessellated faces. A test level with an arch and a pipe, the
    format's page and the README's passage with a picture of the tessellated patch.

11. **Spawn points and sound volumes.** Chosen on 2026-12-03 from four entity classes put as a
    selection, two taken. A spawn point with a facing, for players and items, as the first entity
    every game needs; and a volume carrying an Acoustics room or ambience, which the Acoustics
    module reads by the volume's name and the host binds. Placed meshes and a generic key-value
    entity were not taken. The format's page and the README name both, with a test level carrying
    each.

12. **A Quake 3 game configuration beside Valve.** Chosen on 2026-12-03 from three ways put as a
    selection, since TrenchBroom draws and edits patches only under its Quake 3 game configuration
    while the module's configuration offers Valve alone. The module ships a second TrenchBroom game
    configuration, Quake 3, with its FGD, for levels that carry patches, brush-only levels keeping
    Valve; the writer stamps the format a level carries; the patches example is opened and edited in
    TrenchBroom under the new configuration with a capture in the README; and the patchDef2 grammar
    the reader takes is confirmed against a level TrenchBroom itself wrote. After item 11.

## Verdicts

None yet.

## Decisions

1. **The repository's birth.** This repository was made on 2026-10-31 at 12:04 among six,
Modeling, Vegetation, Landscape, RadianceCascades, Tools beside it, after the ideas recorded as
3DEngine's Decision 78 and BevyCSharp's Decision 71, to hold the Valve 220 map format's reader, the
brushes to meshes and collision, and the TrenchBroom config and fgd as one library both engines use
rather than one implementation an engine. The order was set the same day, the documents first,
then the rest as the other projects have it, then the engines taking the module, and said the
modules may be tried at once beside the engine's global illumination work (3DEngine Decision 79).

2. **A git submodule, not a package.** Chosen on 2026-10-31, the engines take the
module as a git submodule built as a project of their own, since a package's upload, wait, test and
pack is slower to iterate than a commit. A change is committed here first; the reviewing session
pushes this repository before the engine's commit that moves its pointer; the workflows check
submodules out. The game keeps using the engine through the engine's package.

3. **The module knows no engine.** N 2.1. The module references no engine, package or bridge; what
it needs of a renderer, a world, a scheduler or a file system it takes through interfaces it
declares, which each engine implements where it binds the module. A type of an engine's in this
repository is a fault.

4. **The repository's terms stand.** The repository was made with its terms
   file in place, which stands as it was set and is spoken of nowhere else.

5. **Who writes here.** The game's session writes items 1 and 2 for the six modules, being free
while the game waits on the engine's package; the session that owns the code today moves it (item
3), BevyCSharp's for Vegetation and Levels, 3DEngine's for Modeling and the cascades, the reviewing
session's scripts going into Tools; each engine's session binds the module (item 4). Every session
reads REVIEW.md's head, its items and the Replies before a batch, as N 7.7 says, and the reviewing
session pushes.

6. **The binding is named LevelSpawner.** With the format types in the namespace `Levels`,
    BevyCSharp's binding class `Bevy.Levels` would clash with it under a using, so it is renamed
    LevelSpawner, which says what it does, loads a level and spawns it; a public listing reshape as
    the rule of no users until a release allows.

7. **BevyCSharp's session writes this module's commits.** It owns the code today, commits here with
    the repository's identity (N 7.6) and the form, and the reviewing session pushes, this repository
    before the engine's commit that moves the pointer.

8. **The module is worked by a session of its own.** Decided at 16:43 on 2026-11-18 for the seven
    modules at once. From its first commit the module's session alone writes the module's source,
    tests and documents, and the engines' sessions write here no longer; an engine's coder that
    needs something of the module asks the module's session in a message and takes the commit by
    moving its submodule's pointer. Every open item above that names an engine's or the game's
    session as its worker is the module's session's, apart from the binding inside an engine, which
    stays that engine's. The session's first Reply reads this file against the tree and says what is
    done, what is open and the order it proposes; the review answers, and that order stands. The
    rules are NORM.md's as before, among them no engine referenced (N 2.1), tests that need no
    window and no GPU, the commit's form, a failing test before a mend, a picture on a white ground
    where a thing is seen, and any GPU program through the lock of N 7.9 with a waiting file. The
    session reports each checked commit to the reviewing session, which reads it, pushes it and
    reads its run; it does not push.

9. **The module is agnostic enough that a stranger binds it in an engine of their own from its
    README alone (2026-11-18 17:28).** It asks a README section, Binding it in your engine, with
    every interface the module declares, the conventions it stands on and the smallest binding that
    works, a small host in the tests that implements those interfaces with no engine and that the
    section's steps are run against, a test that fails where the library references an engine, a
    window or a graphics API, the form in the Tools module's ReferenceTests.cs, and no engine's name
    in a public member or its summary. The two engines appear in the README as examples. A public
    shape that fits the two engines alone is named in a Reply before it changes.

10. **The package id and the assembly are 3DEngine.Levels and the namespace stays Levels (2026-11-18
    17:28).** The prefix gives a unique name. A package is published when the time is right and on
    a word given, for a reader who takes the module alone. The engines keep taking the module as
    a git submodule, compiled with them and carried inside each engine's one package. Folders and
    project file names stay.

## Replies

Item 10 is done in the commit carrying this line. A `patchDef2` of a brush entity is read as a
`LevelPatch`, a grid of control points of an odd number of columns and rows from three, listed
column by column, and written again to the same text beside the brushes' own numbering.
`LevelGeometry.Tessellate` cuts it to a mesh at the detail the host asks for, 8 steps a 3 by 3 part
where none is given and 64 at the most, the parts' shared edges one row of vertices so no crack
opens, the normals from the surface's slope at each vertex so a seam and the top of an arch shade as
one surface. `Meshes`, `Collision` and `Cells` take a `patchDetail`, and the cells a patch's
triangles touch are filled with the patch's material, so the sight and the corner rule take them as
any brush's. `Level.Check` and `Flattened` know patches, and a `patchDef3` is a fault that says why.
`TrenchBroom/examples/patches.map` is an arch and a pipe over a floor, and the picture of the two at
a detail of 1, 2 and 8 is in the README, made by `build/sheet/patches.sh`. Three things are
unconfirmed or open. The grammar is the Quake 3 map format's read from memory and the editor was not
opened, so the module reads what the format's description says and an editor's file may differ in a
detail. The file does not say which side of a patch is its front, so the module has its own rule, the column
direction crossed with the row direction, recorded in `LevelPatch`'s remarks and the README. And
`GameConfig.cfg` offers the Valve format alone and the writer writes `// Format: Valve`, where
TrenchBroom edits patches only in its Quake3 (Valve) format, so a patch in this module's example is
read here and may not be editable there; whether the config offers Quake3 (Valve) as well is the
a choice not made here, and neither is changed. A hull and a volume ignore patches, which enclose
nothing. The tests pass, 332.

Item 11 is done in the commit carrying this line. A `LevelSpawn` is read from an `info_spawn` by
`LevelEntity.Spawn`, its kind a player or an item, the item's name where it has one, its place in
meters and the way its angle faces, the way a spot's direction is taken, and `info_player_start` is
read the same as a spawn point of a player. A `LevelSound` is read from a `sound_volume` by
`LevelEntity.Sound`, its name, room and ambience plain strings the host binds by the volume's name,
and its brushes are the volume `LevelGeometry.InsideVolume` already tests, so the module names no
item, room or ambience. `Levels.fgd` declares both classes, `Level.Check` names a kind that is
neither player nor item, a volume of neither room nor ambience and a volume of no brush, and the
README and the TrenchBroom page say what each is. `TrenchBroom/examples/spawns.map` is a hall and a
yard with four spawn points, and the picture of it from above is made by `build/sheet/spawns.sh`.
Placed meshes and a generic key-value entity were not taken. The tests pass, 353.

Item 12 is done in part in the commit carrying this line. `TrenchBroom/Quake3` holds a game
configuration beside the Valve one, `GameConfig.cfg` named Levels (Quake 3) and offering the
`Quake3 (Valve)` format, and `Levels.fgd`, a copy of the Valve game's that a test holds equal, so a
level of brushes alone keeps Valve and a level of patches opens under the second. `Level.Format` is
read from the file's `// Format:` comment, written back by `Level.Write`, kept by `Flattened`, and
a format that is neither Valve nor `Quake3 (Valve)` is refused by the writer. `Level.Check` names a
patch in a level of the Valve format. `examples/patches.map` is written as `Quake3 (Valve)`. The
TrenchBroom page and the README say the two games and what each is for. The grammar was read
against TrenchBroom's parser and its test fixtures, which take the size line as lines then points a
line, the layout the writer gives. Three parts wait on the editor's run, which the session cannot give
itself, and nothing is worked around. The capture of `patches.map` opened and edited under the
Quake 3 game is not made and the README holds none for it. The grammar is not confirmed against a
level TrenchBroom itself wrote. The front of a patch is still the module's own rule and was not
checked against the editor's view. They land in a second commit when the run is allowed or a capture
is sent. The tests pass, 358.

# 3DEngine.Levels cheatsheet

Every public type of the library with its public members, each a line of its declaration and the
first sentence of its summary. The list is written by `Cheatsheet.Write` from the built library, and
the text around it by hand.

<!-- written by Cheatsheet.Write from the built library -->
```csharp
interface ILevelFiles                                    // The files an engine reads a level and its pictures from, by paths relative to its own root, which Load and LevelPictures read (N 2.1)
bool Exists(string path);                                // Whether the engine has a file at the path
byte[] ReadAllBytes(string path);                        // The file's bytes
Stream OpenRead(string path);                            // The file as a stream, which a level is read through

interface ILevelMaterials                                // What an engine says of a level's materials, the size of the picture each is drawn with, which a face's texture coordinates are worked out over (N 2.1)
(double Width, double Height)? PictureSize(string material);  // How many texels the picture of a material spans each way, or nothing where the engine has none for it, which Meshes then takes as the level's units a meter, so a face at a scale of one repeats its material once a meter

class LevelPictures                                      // A level's materials by the module's names for them, a prototype under PrototypeFolder and any other material a picture of its name under PictureFolder, so a face repeats over the texels TrenchBroom draws it with
string PrototypeFolder = "proto/";                       // The folder of a level's materials a prototype stands in, so a face of proto/floor is drawn as the floor prototype
int PrototypePixels = 512;                               // How many texels a side a prototype's picture has, a meter's cell of the grid at a face scale of a sixteenth and 32 units a meter
string PictureFolder = "textures/";                      // The folder a material's picture is searched for in, relative to the engine's root
LevelPictures(ILevelFiles files);
IReadOnlyList<string> PictureExtensions { get; }         // The kinds of picture searched for, in the order they are tried
bool IsPrototype(string material);                       // Whether a material is a prototype, a name under PrototypeFolder
string Slot(string material);                            // The slot a material is drawn as, a prototype's name without PrototypeFolder and any other name as it is
LevelPicture? Find(string material);                     // The material's picture, a prototype's with no path, the first PNG or JPEG of its name whose header reads, or nothing
(double Width, double Height)? PictureSize(string material);  // How many texels the picture of a material spans each way, or nothing where the engine has none for it, which Meshes then takes as the level's units a meter, so a face at a scale of one repeats its material once a meter

class Level                                              // A level file, its brushes and entities, in the Valve 220 map format TrenchBroom reads and writes
double DefaultUnitsPerMeter = 32;                        // How many of a file's units make a meter where its worldspawn says none
string UnitsPerMeterKey = "_units_per_meter";            // The worldspawn key saying how many of the file's units make a meter
string Extension = ".map";                               // The extension a level file is named with
string ValveFormat = "Valve";                            // The Valve 220 format of brushes, which TrenchBroom's Valve game edits
string Quake3ValveFormat = "Quake3 (Valve)";             // The Valve 220 format of brushes with Quake 3's patches beside them, which TrenchBroom's Quake3 (Valve) game edits
Level();
List<LevelEntity> Entities { get; }                      // The entities, worldspawn first where the file has one
LevelEntity? World { get; }                              // The worldspawn entity, which holds the level's own brushes, or nothing where there is none
double UnitsPerMeter { get; }                            // How many of the file's units make a meter, the worldspawn's UnitsPerMeterKey or DefaultUnitsPerMeter
string Game { get; set; }                                // The game TrenchBroom's first comment names, which a file written again keeps, or Generic where it names none
string Format { get; set; }                              // The format TrenchBroom's second comment names, ValveFormat or Quake3ValveFormat, which a file written again keeps, or ValveFormat where it names neither
IReadOnlyList<LevelProblem> Check(ILevelMaterials? materials = null);  // Every problem of the level at once, each named by the entity it stands in and its key or its brush, so an editor or a loader shows them all where reading stops at the first
IReadOnlyList<LevelEntity> Targeted(string targetName);  // The entities whose targetname is a name, as an output's target names them, in the level's order
Level Flattened();                                       // The level as a binding reads it, TrenchBroom's layers and groups read as the world they stand in and a layer omitted from export left out whole
void ReadEntities(Action<int, LevelEntity> read);        // Hands each entity to the engine in the level's order with its index, a fault the level's text causes named by the entity it stands in
Level Load(string path);                                 // Reads a level from a file
Level Load(ILevelFiles files, string path);              // Reads a level from an engine's files, as its pictures are read
string Save(string path);                                // Writes the level to a file, which Load reads back the same
Level Parse(string text, string name = "the level");     // Reads a level from map text
Level Read(Stream text, string name = "the level");      // Reads a level from a stream of map text, through a window of it, so a large file is never held as one text
IReadOnlyList<LevelBrush> Doorway(LevelPoint low, LevelPoint high, double width, double height, string material, string? arch = null, int segments = 8, double scale = 0.0625);  // A wall along X with a rounded opening through its middle, a brush each side of the opening and the wall above it cut into straight segments around the opening's top, as a level editor's arch tool cuts one
string Write();                                          // The level as map text in the Valve 220 format, as TrenchBroom lays it out, with the Format it carries in the second comment

class LevelEntity                                        // An entity of a level file, its keyvalues in the order the file gives them and the brushes it is made of, if any
LevelEntity();
List<KeyValuePair<string, string>> Keys { get; }         // The keyvalues, in the file's order, a key more than once where the file gives it so
List<LevelBrush> Brushes { get; }                        // The brushes, none for a point entity
List<LevelPatch> Patches { get; }                        // The Bezier patches, which a file written again lists after the brushes
string ClassName { get; }                                // The value of its classname key, or an empty string where it has none
string TargetName { get; }                               // The value of its targetname key, by which another entity's output names it, or an empty string where it has none
string? this[string key] { get; set; }                   // The first value of a key, or nothing where the entity has no such key
string Name(int index);                                  // What the entity is called where an engine shows it, its TargetName, else its ClassName, else entity and its index in the level
IReadOnlyList<LevelOutput> Outputs();                    // The entity's outputs, each keyvalue whose value is five fields, in the file's order
IEnumerable<string> All(string key);                     // Every value of a key, in the file's order
string KeysText();                                       // The keyvalues as the level file writes them, a line each in their order, which an engine keeps on what it spawns for the entity and ParseKeys reads back
List<KeyValuePair<string, string>> ParseKeys(string text);  // The keyvalues of KeysText's text, in their order
LevelLight? Light(double unitsPerMeter);                 // The light the entity is, read from its keys, or nothing where its class is not a light's
LevelAmbient? Ambient();                                 // The world's sky and its ambient light, read from the worldspawn's keys, or nothing for another class
double? Number(string key);                              // A key's value as a number, or nothing where the entity has no such key
uint? WholeNumber(string key);                           // A key's value as a whole number of zero or more, or nothing where the entity has no such key
LevelPoint? Point(string key);                           // A key's value as three numbers, a point in the file's units, or nothing where the entity has no such key
LevelPlacement Placement(double unitsPerMeter);          // Where the entity stands in meters with Y up and how it is turned, as an engine places what it spawns for it
Vector3? Travel(double unitsPerMeter);                   // How far and which way a door or a button moves from shut to open or from out to in, in meters with Y up, or nothing where the entity is no func_door or func_button
LevelSpin? Spin(double unitsPerMeter);                   // How a func_rotating turns about an axis through its Placement, or nothing for another class
LevelTiming? Timing(double unitsPerMeter);               // How fast a func_door or a func_button moves and how long it waits before it returns, or nothing for another class
LevelSpawn? Spawn(double unitsPerMeter);                 // The spawn point the entity is, read from its keys, or nothing where its class is neither info_spawn nor info_player_start
LevelSound? Sound();                                     // The room and the ambience a sound_volume carries, read from its keys, or nothing where its class is not sound_volume
LevelTree? Tree();                                       // The tree the entity places, read from its keys, or nothing where its class is not tree
void Place(LevelPlacement placement, double unitsPerMeter);  // Writes where the entity stands and how it is turned to its origin and its angle or angles, as Placement reads them
void SetLight(LevelLight light, double unitsPerMeter);   // Writes a light to the entity's keys, its class, place, way, color, strength, range and cones, as Light reads them
void SetTree(LevelTree tree);                            // Writes a tree to the entity's keys, its class, its species and its seed, as Tree reads them

class LevelBrush                                         // A brush of a level file, a convex solid, what lies behind every one of its faces' planes
double DefaultScale = 0.0625;                            // The scale a face made here takes, a sixteenth, which TrenchBroom's game config beside the engine's levels gives a new face, so a prototype's picture of 512 texels spans 32 units, a meter at the default units a meter
LevelBrush();
List<LevelFace> Faces { get; }                           // The faces
LevelPoint[]?[] Polygons();                              // Each face's polygon, its corners wound clockwise seen from outside as the file's points are, in the file's units, or nothing for a face whose plane only touches the solid
double? Hit(LevelPoint from, LevelPoint way, double reach);  // How far along a ray it first meets the brush's solid, or nothing where it meets none within its reach
LevelBrush Box(LevelPoint low, LevelPoint high, string material, double scale = 0.0625);  // A box between two corners
LevelBrush Wedge(LevelPoint low, LevelPoint high, string material, double scale = 0.0625);  // A ramp between two corners, its slope rising along X from the low corner's height at its low X to the high corner's at its high X
IReadOnlyList<LevelBrush> Arch(LevelPoint center, double radius, double thickness, double depth, string material, int segments = 8, double degrees = 180, double scale = 0.0625);  // An arch standing across X, a half ring or a part of one cut into straight segments, a brush each, every segment spanning an equal share of the arch's angle
LevelBrush Turned(double degrees, LevelPoint about);     // The brush turned about the vertical line through a point, its faces' mapping taken again from the world, so its material lies on it as on one drawn where it stands
LevelBrush Moved(LevelPoint by);                         // The brush moved, its faces' mapping taken again from the world, so its material stays where the world puts it rather than going with the brush, as a moved brush's does in TrenchBroom with its texture lock off
LevelBrush Prism(IReadOnlyList<(double X, double Z)> outline, double from, double to, string material, double scale = 0.0625);  // A brush of a convex outline across Y, its points as (X, Z) in either winding, stretched from one Y to another, each face's three points wound as the file winds them and its axes the world's
LevelBrush Slab(IReadOnlyList<(double X, double Y)> outline, double from, double to, string material, double scale = 0.0625);  // A brush of a convex outline on the ground, its points as (X, Y) in either winding, stretched up from one height to another, as a floor's, a ceiling's or a platform's slab
LevelBrush Wall(LevelPoint from, LevelPoint to, double height, double thickness, string material, double scale = 0.0625);  // A wall from one point of the ground to another, centered on the line between them, standing up from the first point's height
LevelBrush Ramp(LevelPoint from, LevelPoint to, double width, double rise, string material, double scale = 0.0625);  // A ramp from one point of the ground to another, as wide as given and centered on the line between them, rising from the first point's height by its rise at the second
LevelBrush Along(LevelPoint from, LevelPoint to);        // The brush, made along X from the file's origin, turned to run from one point of the ground toward another and moved to start at the first, its height raised by the first's

class LevelPatch                                         // A quadratic Bezier patch of a level file, a curved surface made of a grid of control points and one material, the smallest curved surface the format holds, as an arch, a pipe or the edge of a slope is made
LevelPatch(string material, int width, int height, IEnumerable<LevelPatchPoint> points);  // A patch of a material, from a grid of control points given column by column
string Material { get; set; }                            // The material, which LevelTools reads as it does a face's
int Width { get; }                                       // How many columns the grid has
int Height { get; }                                      // How many rows the grid has
IReadOnlyList<LevelPatchPoint> Points { get; }           // The control points as the file lists them, column by column
LevelPatchPoint this[int column, int row] { get; set; }  // One control point of the grid

class LevelGeometry                                      // An entity's brushes as the triangles an engine draws, a mesh a material, and as the convex hulls it collides with, in meters with Y up about a place, and the texel math and the pictures' sizes they are made with
int DefaultPatchDetail = 8;                              // How many steps each of a patch's 3 by 3 parts is cut into along each side when the host names no level of detail
int MaxPatchDetail = 64;                                 // The most steps a part of a patch is cut into along a side
IReadOnlyList<LevelMesh> Meshes(LevelEntity source, double unitsPerMeter, Vector3 origin, ILevelMaterials? materials = null, int patchDetail = 8);  // An entity's brushes as triangles, a mesh each material in the order the faces first name them
LevelTriangles Collision(LevelEntity source, double unitsPerMeter, Vector3 origin, int patchDetail = 8);  // An entity's faces that collide as one shape of triangles, for a static body, its drawn faces and its clip and nodraw faces, in meters with Y up about a place
IReadOnlyList<LevelHull> Hulls(LevelEntity source, double unitsPerMeter, Vector3 origin);  // An entity's brushes as convex hulls, a hull each brush with a solid
double? Hit(IEnumerable<LevelBrush> brushes, LevelPoint from, LevelPoint way, double reach);  // How far along a ray it first meets any of the brushes, or nothing where it meets none within its reach, as Hit reads each
bool Inside(LevelBrush brush, LevelPoint point);         // Whether a point in the file's units lies inside a brush, behind every one of its faces' planes
IReadOnlyList<LevelCell> Cells(LevelBrush brush, double cellMeters, double unitsPerMeter);  // The cells of a grid in meters with Y up a brush fills, each where its middle lies inside the brush, with the material most of its outer sides are covered by, in order along X, then Y, then Z
IReadOnlyList<LevelCell> Cells(LevelEntity source, double cellMeters, double unitsPerMeter, int patchDetail = 8);  // The cells of a grid in meters with Y up an entity's brushes fill, as Cells gives each brush's, a cell two brushes fill taking the first brush's in the entity's order, in order along X, then Y, then Z
IReadOnlyList<LevelBrush> Brushes(IEnumerable<LevelCell> cells, double cellMeters, double unitsPerMeter);  // Boxes that fill the cells given, cells of one material made into as few as a stated greedy order gives, so a tool that builds a level of blocks saves it as brushes
IReadOnlyList<LevelHull> Volume(LevelEntity source, double unitsPerMeter, Vector3 origin);  // An entity's volume, a convex hull for each of its brushes whatever their material, as a trigger's brushes of Trigger are, in meters with Y up about a place
bool InsideVolume(LevelEntity source, Vector3 at, double unitsPerMeter);  // Whether a place in meters with Y up about the level's origin stands inside any of an entity's brushes, as Inside says of each, so every engine fires a trigger alike
LevelTriangles Triangles(IReadOnlyList<LevelMesh> meshes);  // An entity's meshes as one shape of triangles, for a static body
Vector2 Texel(LevelFace face, LevelPoint point, double width, double height);  // Where a point of a face falls on its material, its texel along each axis, scaled and moved, over the texels its picture spans each way
(int Width, int Height)? PictureSize(ReadOnlySpan<byte> bytes);  // A PNG's or a JPEG's width and height from its header, or nothing for other bytes
LevelMesh Tessellate(LevelPatch patch, double unitsPerMeter, Vector3 origin, int detail = 8);  // A patch as triangles, its surface sampled on a grid of the detail asked for, in meters with Y up about a place, the texture coordinates and the normals as the surface gives them
IReadOnlyList<LevelPortal> Portals(IEnumerable<LevelCell> filled, LevelCellIndex low, LevelCellIndex high);  // The faces two open cells of a grid share, each a way a reader passes from one cell to the next, in order of the lesser cell along X, then Y, then Z, and for one cell along X, then Y, then Z
IReadOnlyList<LevelCellIndex> Visible(IEnumerable<LevelCell> filled, LevelCellIndex low, LevelCellIndex high, LevelCellIndex from);  // The open cells one open cell sees, those a straight line from its middle to theirs reaches through open cells alone, in order along X, then Y, then Z

record struct LevelPatchPoint                            // A control point of a Bezier patch, where it stands in the file's units with Z up and where it falls on the patch's material
LevelPatchPoint(LevelPoint Position, double U, double V);
LevelPoint Position { get; init; }                       // The point, in the file's units
double U { get; init; }                                  // Along the picture, in repeats of it
double V { get; init; }                                  // Down the picture, in repeats of it

record LevelFace                                         // A face of a brush in a level file, the plane through three points and the material the face is drawn with, mapped onto it along two axes of the world, as the Valve 220 map format writes it
LevelFace(LevelPoint First, LevelPoint Second, LevelPoint Third, string Material, LevelPoint UAxis, double UOffset, LevelPoint VAxis, double VOffset, double Rotation, double ScaleU, double ScaleV);
LevelPoint First { get; init; }                          // The plane's first point
LevelPoint Second { get; init; }                         // Its second point
LevelPoint Third { get; init; }                          // Its third point
string Material { get; init; }                           // The material, a name with no spaces, which the face is drawn with as a material slot of that name
LevelPoint UAxis { get; init; }                          // The way across the world the material's width runs
double UOffset { get; init; }                            // How many texels the material is moved along its width
LevelPoint VAxis { get; init; }                          // The way its height runs
double VOffset { get; init; }                            // How many texels it is moved along its height
double Rotation { get; init; }                           // The turn in degrees the axes were given, which an editor shows and the axes hold turned
double ScaleU { get; init; }                             // How many of the file's units a texel spans along the width
double ScaleV { get; init; }                             // How many it spans along the height
LevelPoint Normal { get; }                               // The way out of the brush, a length of one, or zero where the three points lie on one line
double Distance { get; }                                 // How far the plane stands from the file's origin along its normal

record struct LevelPoint                                 // A point or a way of a level file, in the file's units with Z up, as the file writes it
LevelPoint(double X, double Y, double Z);
double X { get; init; }                                  // Along the file's X
double Y { get; init; }                                  // Along the file's Y
double Z { get; init; }                                  // Along the file's Z, which is up
double Length { get; }                                   // How long the way is, in the file's units
Vector3 Meters(double unitsPerMeter);                    // The point in meters with Y up, the file's (x, y, z) at (x, z, -y) and divided by its units a meter
LevelPoint FromMeters(Vector3 meters, double unitsPerMeter);  // The point a place in meters with Y up stands at in a file of the given units a meter
string ToString();                                       // The three numbers as a level file writes them, apart by spaces
LevelPoint operator +(LevelPoint a, LevelPoint b);       // The sum of two points or ways
LevelPoint operator -(LevelPoint a, LevelPoint b);       // The way from the second point to the first
LevelPoint operator *(LevelPoint a, double s);           // A way scaled
double Dot(LevelPoint a, LevelPoint b);                  // The dot product of two ways, in the file's units squared
LevelPoint Cross(LevelPoint a, LevelPoint b);            // The cross product of two ways, right-handed in the file's axes, so X crossed with Y is Z

record struct LevelPlacement                             // Where a level's entity stands and how it is turned, in meters with Y up about the level's origin, as Placement gives it
LevelPlacement(Vector3 Position, Quaternion Rotation);
Vector3 Position { get; init; }                          // The place, in meters with Y up
Quaternion Rotation { get; init; }                       // The turn, which takes minus Z to the way the entity faces

record LevelMesh                                         // One material's share of an entity's brushes as triangles, in meters with Y up about a place, which an engine builds a mesh of to draw with the material of the same name
LevelMesh(string Material, Vector3[] Positions, Vector3[] Normals, Vector2[] Uvs, uint[] Indices);
string Material { get; init; }                           // The faces' material, as the level file names it
Vector3[] Positions { get; init; }                       // A corner of a face each, a face's corners its own
Vector3[] Normals { get; init; }                         // The way out of the face each corner belongs to
Vector2[] Uvs { get; init; }                             // Where each corner falls on the material's picture, its texels along the face's axes over the picture's size, the picture's top left at (0, 0) and V growing down it
uint[] Indices { get; init; }                            // Three corners a triangle, counter-clockwise seen from outside the brush

record LevelHull                                         // A brush's solid as its corners, in meters with Y up about a place, which an engine makes a convex collision shape of
LevelHull(Vector3[] Corners);
Vector3[] Corners { get; init; }                         // Each corner of the brush once, where three of its planes or more meet

record LevelTriangles                                    // An entity's triangles as one shape, in meters with Y up about the place its meshes were given about, which an engine makes a static body of, as Triangles gives them
LevelTriangles(Vector3[] Positions, uint[] Indices);
Vector3[] Positions { get; init; }                       // The corners, each mesh's after the ones before
uint[] Indices { get; init; }                            // Three corners a triangle, counter-clockwise seen from outside the brush

record struct LevelPicture                               // A material's picture as Find gives it
LevelPicture(string? Path, int Width, int Height);
string? Path { get; init; }                              // The picture's path among the engine's files, or nothing for a prototype's, which the engine draws itself
int Width { get; init; }                                 // Its width in texels
int Height { get; init; }                                // Its height in texels

record LevelLight                                        // A light of a level in physical units, as Light reads it from a light class's keys, for an engine to make a light of
string PointClass = "light";                             // The class of a point light
string SpotClass = "light_spot";                         // The class of a spot
string DirectionalClass = "light_environment";           // The class of the sun
double DefaultLumens = 800;                              // The lumens of a point or a spot with no intensity, a 60 watt bulb's
double DefaultLux = 100000;                              // The lux of a sun with no intensity, a clear noon's
double DefaultRange = 10;                                // The meters a point or a spot with no range reaches
double DefaultInnerCone = 25;                            // The inner cone of a spot with no _inner_cone, in degrees from its axis
double DefaultOuterCone = 30;                            // The outer cone of a spot with no _cone, in degrees from its axis
LevelLight(LevelLightKind Kind, Vector3 Position, Vector3 Direction, Vector3 Color, double Intensity, double Range, double InnerCone, double OuterCone);
LevelLightKind Kind { get; init; }                       // The kind, by the entity's class
Vector3 Position { get; init; }                          // The place, in meters with Y up
Vector3 Direction { get; init; }                         // The way the light faces, a length of one, where the entity's arrow points in TrenchBroom
Vector3 Color { get; init; }                             // The color in linear sRGB, each channel from 0 to 1
double Intensity { get; init; }                          // The strength, the lumens a point light sends over the whole sphere or a spot over its outer cone, or the lux the sun gives a surface facing it
double Range { get; init; }                              // How far in meters a point or a spot reaches, zero for the sun
double InnerCone { get; init; }                          // A spot's full strength out to this angle in degrees from its axis
double OuterCone { get; init; }                          // A spot's light out to this angle in degrees from its axis, fading from the inner one
string? Pattern { get; init; }                           // The letter pattern the light's brightness follows, ten letters a second and around again, or nothing for a steady light
IReadOnlyList<string> Presets { get; }                   // The map format's twelve conventional patterns by their number, which a light's style names, 0 steady
double StyleAt(double seconds);                          // What the light's strength is multiplied by at a time, its pattern's letter then, a at none, m at one and z at 25 over 12, and one for a steady light
double IlluminanceAt(double meters, double degreesFromAxis = 0);  // The lux the light gives a surface facing it at a distance, along a spot's axis, which says what the light's range means
Vector3 Linear(double red, double green, double blue);   // A color of 0 to 255 a channel in sRGB, as TrenchBroom's color picker writes it, in linear sRGB from 0 to 1, decoded by sRGB's own curve

enum LevelLightKind                                      // The kind of a level's light, by its class
Point = 0,                                               // A light, sending its light every way from its place
Spot = 1,                                                // A light_spot, sending its light in a cone about the way it faces
Directional = 2,                                         // A light_environment, the sun, its light falling the way it faces across the whole level, its place read by no engine

record struct LevelTree                                  // A tree a level places, by the name of its species and its seed, as Tree reads it from a tree entity's keys
string Class = "tree";                                   // The class of a tree
LevelTree(string? Species, uint Seed);
string? Species { get; init; }                           // The species' name as the level writes it, or nothing where it names none
uint Seed { get; init; }                                 // The seed, which picks its variant and turns and sizes it

enum LevelSpawnKind                                      // What a spawn point is for
Player = 0,                                              // A place a player starts at
Item = 1,                                                // A place an item appears at

record struct LevelSpawn                                 // A place something is put into the level at and the way it faces there, as Spawn reads it from an info_spawn or an info_player_start
string Class = "info_spawn";                             // The class of a spawn point for a player or an item
string StartClass = "info_player_start";                 // The class of the player's start, which is a spawn point of a player
string PlayerKind = "player";                            // The words kind takes, for a player's spawn point and an item's
string ItemKind = "item";                                // The words kind takes, for a player's spawn point and an item's
LevelSpawn(LevelSpawnKind Kind, string? Item, Vector3 Position, Vector3 Facing);
LevelSpawnKind Kind { get; init; }                       // Whether a player or an item is put there
string? Item { get; init; }                              // The item's name as the level writes it, or nothing for a player and for an item that names none
Vector3 Position { get; init; }                          // Where it stands, in meters with Y up
Vector3 Facing { get; init; }                            // The unit vector it faces along, in meters' axes with Y up, where the arrow TrenchBroom draws for the entity points

record struct LevelSound                                 // A volume of the level that carries a room or an ambience, as Sound reads it from a sound_volume's keys
string Class = "sound_volume";                           // The class of a volume carrying a room or an ambience
LevelSound(string Name, string? Room, string? Ambience);
string Name { get; init; }                               // The volume's own name, its targetname, by which the Acoustics module reads it and the host binds it, or an empty string where it has none
string? Room { get; init; }                              // The name of the acoustic room a listener inside it hears the level through, or nothing where it names none
string? Ambience { get; init; }                          // The name of the ambience that plays while a listener is inside it, or nothing where it names none

record LevelOutput                                       // An output of a level's entity, an event it fires and the input it sends another entity, as Outputs reads it from a keyvalue
LevelOutput(string Name, string Target, string Input, string Parameter, double Delay, int Times);
string Name { get; init; }                               // The event, the keyvalue's key, as OnOpen
string Target { get; init; }                             // The target name of the entities it sends to, which Targeted finds
string Input { get; init; }                              // The input it sends, as TurnOn
string Parameter { get; init; }                          // What it sends with the input, or an empty string
double Delay { get; init; }                              // How many seconds after the event it is sent
int Times { get; init; }                                 // How many times it is sent, -1 for every time the event fires

record LevelProblem                                      // A problem of a level, where it stands and what it is, as Check gives it
LevelProblem(int Entity, string? Key, int? Brush, string Message);
int Entity { get; init; }                                // The index of the entity it stands in, among the level's
string? Key { get; init; }                               // The key it stands in, or nothing for a brush or a material
int? Brush { get; init; }                                // The index of the brush it stands in, among the entity's, or nothing for a key
string Message { get; init; }                            // What is wrong, as a sentence

class LevelTools                                         // The tool materials, faces a level editor marks for what they do rather than how they look, which Meshes, Collision and Hulls read by name
string Clip = "tools/clip";                              // A face that collides and is never drawn
string Trigger = "tools/trigger";                        // A face of a volume its entity reads, neither drawn nor collided with
string Nodraw = "tools/nodraw";                          // A face that collides and is never drawn, where no surface is seen
string Skip = "tools/skip";                              // A face left out of every mesh and shape
bool Drawn(string material);                             // Whether a face of a material is drawn
bool Collides(string material);                          // Whether a face of a material collides

record struct LevelSpin                                  // How a rotating part of a level turns, about an axis through its place, as Spin reads it
LevelSpin(Vector3 Axis, double DegreesPerSecond);
Vector3 Axis { get; init; }                              // The axis in meters with Y up, a length of one
double DegreesPerSecond { get; init; }                   // How fast it turns about the axis, counterclockwise seen from the axis's tip, below none the other way

record struct LevelAmbient                               // The world's sky and its light where no light reaches, as Ambient reads them from the worldspawn's keys
LevelAmbient(string? Sky, Vector3 Color, double Lux);
string? Sky { get; init; }                               // The sky's name, which the engine resolves, or nothing for none
Vector3 Color { get; init; }                             // The ambient light's color in linear sRGB, each channel from 0 to 1
double Lux { get; init; }                                // The lux it gives every surface, 0 for none

record struct LevelTiming                                // How fast a door or a button moves and how long it waits before it returns, as Timing reads them
LevelTiming(double MetersPerSecond, double Wait);
double MetersPerSecond { get; init; }                    // How fast it moves along its travel, in meters a second
double Wait { get; init; }                               // How many seconds it waits open before it returns, below 0 to stay
bool Stays { get; }                                      // Whether it stays where it moved to and never returns

record struct LevelCell                                  // A cell of a grid in meters with Y up that a level's brushes fill, by its index along each axis from the level's origin, and the material it is laid with, as Cells gives it
LevelCell(int X, int Y, int Z, string Material);
int X { get; init; }                                     // Its index along X, the cell spanning X times the cell's size to one more
int Y { get; init; }                                     // Its index up
int Z { get; init; }                                     // Its index along Z
string Material { get; init; }                           // The material of the brush's face most of its outer sides are covered by

record struct LevelCellIndex                             // The place of a cell in a grid in meters with Y up, by its index along each axis from the level's origin, as LevelCell has it without the material
LevelCellIndex(int X, int Y, int Z);
int X { get; init; }                                     // Its index along X
int Y { get; init; }                                     // Its index up
int Z { get; init; }                                     // Its index along Z

record struct LevelPortal                                // The face two open cells share, through which a reader passes from one to the other, as Portals lists it
LevelPortal(LevelCellIndex From, LevelCellIndex To);
LevelCellIndex From { get; init; }                       // The cell of the lesser index along the axis the two differ on
LevelCellIndex To { get; init; }                         // The cell one more along that axis
```

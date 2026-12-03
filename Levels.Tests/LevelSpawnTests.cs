using System.Numerics;
using Xunit;

namespace Levels.Tests;

/// <summary>
/// The spawn points and the sound volumes of a level file, read from the keys Levels.fgd declares,
/// a spawn point's place and facing and a volume's room and ambience, held on a level of a hall,
/// a yard and four spawn points whose every number is known.
/// </summary>
public sealed class LevelSpawnTests
{
    private const string Example = "TrenchBroom/examples/spawns.map";

    private static LevelEntity Point(string className, params (string Key, string Value)[] keys)
    {
        var entity = new LevelEntity();
        entity["classname"] = className;
        foreach (var (key, value) in keys) entity.Keys.Add(new(key, value));
        return entity;
    }

    // A hall in the west half and a yard in the east of a floor 8 by 8 meters at 32 units a meter,
    // the volumes of tools/trigger, a player's start in the hall facing east, a spawn point of a
    // player in the yard facing north, a health pack in the hall facing west and an item of no
    // name.
    internal static Level Generate()
    {
        var level = new Level { Game = "Levels" };
        var world = new LevelEntity();
        world["mapversion"] = "220";
        world["classname"] = "worldspawn";
        world.Brushes.Add(LevelBrush.Box(new LevelPoint(-128, -128, -16), new LevelPoint(128, 128, 0), "proto/floor"));
        world.Brushes.Add(LevelBrush.Wall(new LevelPoint(0, -128, 0), new LevelPoint(0, 128, 0), 96, 8, "proto/wall"));
        level.Entities.Add(world);

        var hall = Point(LevelSound.Class, ("targetname", "hall"), ("room", "stone-hall"), ("ambience", "wind"));
        hall.Brushes.Add(LevelBrush.Box(new LevelPoint(-128, -128, 0), new LevelPoint(-4, 128, 96), LevelTools.Trigger));
        level.Entities.Add(hall);
        var yard = Point(LevelSound.Class, ("targetname", "yard"), ("ambience", "birds"));
        yard.Brushes.Add(LevelBrush.Box(new LevelPoint(4, -128, 0), new LevelPoint(128, 128, 96), LevelTools.Trigger));
        level.Entities.Add(yard);

        level.Entities.Add(Point(LevelSpawn.StartClass, ("origin", "-96 0 0"), ("angle", "0")));
        level.Entities.Add(Point(LevelSpawn.Class, ("targetname", "yard-start"), ("origin", "64 -64 0"), ("angle", "90")));
        level.Entities.Add(Point(LevelSpawn.Class, ("kind", "item"), ("item", "health-pack"), ("origin", "-64 64 0"), ("angle", "180")));
        level.Entities.Add(Point(LevelSpawn.Class, ("kind", "item"), ("origin", "64 64 0")));
        return level;
    }

    private static bool Near(Vector3 one, Vector3 other) => Vector3.Distance(one, other) < 1e-5f;

    [Fact]
    public void ThePlayersStartIsASpawnPointOfAPlayerFacingWhereItsAngleSays()
    {
        var spawn = Generate().Entities[3].Spawn(32)!.Value;

        Assert.Equal((LevelSpawnKind.Player, (string?)null), (spawn.Kind, spawn.Item));
        Assert.True(Near(new Vector3(-3, 0, 0), spawn.Position));
        Assert.True(Near(Vector3.UnitX, spawn.Facing));
    }

    [Fact]
    public void AnAngleOf90FacesNorthWhichIsMinusZWithYUp()
    {
        var spawn = Generate().Entities[4].Spawn(32)!.Value;

        Assert.True(Near(new Vector3(2, 0, 2), spawn.Position));
        Assert.True(Near(-Vector3.UnitZ, spawn.Facing));
    }

    [Fact]
    public void ASpawnPointOfNoKindIsAPlayersAndTakesNoItem()
    {
        var spawn = Point(LevelSpawn.Class, ("item", "health-pack")).Spawn(32)!.Value;

        Assert.Equal((LevelSpawnKind.Player, (string?)null), (spawn.Kind, spawn.Item));
        Assert.Equal(spawn, Point(LevelSpawn.Class, ("kind", "")).Spawn(32));
        Assert.Equal(spawn, Point(LevelSpawn.Class, ("kind", "player")).Spawn(32));
    }

    [Fact]
    public void AnItemSpawnPointCarriesItsNameFacingWhereItsAngleSays()
    {
        var spawn = Generate().Entities[5].Spawn(32)!.Value;

        Assert.Equal((LevelSpawnKind.Item, "health-pack"), (spawn.Kind, spawn.Item));
        Assert.True(Near(new Vector3(-2, 0, -2), spawn.Position));
        Assert.True(Near(-Vector3.UnitX, spawn.Facing));
    }

    [Fact]
    public void AnItemOfNoNameOrAnEmptyOneNamesNothing()
    {
        Assert.Null(Generate().Entities[6].Spawn(32)!.Value.Item);
        Assert.Null(Point(LevelSpawn.Class, ("kind", "item"), ("item", "")).Spawn(32)!.Value.Item);
    }

    [Fact]
    public void AnEntityOfAnotherClassIsNoSpawnPoint()
    {
        Assert.Null(Point("light").Spawn(32));
        Assert.Null(Point("tree").Spawn(32));
        Assert.Null(Point("").Spawn(32));
    }

    [Fact]
    public void AKindThatIsNeitherPlayerNorItemIsRefused()
    {
        var fault = Assert.Throws<FormatException>(() => Point(LevelSpawn.Class, ("kind", "monster")).Spawn(32));

        Assert.Equal("The info_spawn has the kind monster, where player or item is meant.", fault.Message);
    }

    [Fact]
    public void TheKindOfAPlayersStartIsNotRead()
    {
        var spawn = Point(LevelSpawn.StartClass, ("kind", "item"), ("item", "health-pack")).Spawn(32)!.Value;

        Assert.Equal((LevelSpawnKind.Player, (string?)null), (spawn.Kind, spawn.Item));
    }

    [Fact]
    public void ASpawnPointIsPlacedAsAnyPointEntityIs()
    {
        var entity = Generate().Entities[4];

        var spawn = entity.Spawn(32)!.Value;
        var placed = entity.Placement(32);

        Assert.Equal(placed.Position, spawn.Position);
        Assert.True(Near(Vector3.Transform(-Vector3.UnitZ, placed.Rotation), spawn.Facing));
    }

    [Fact]
    public void ASoundVolumeCarriesItsNameItsRoomAndItsAmbience()
    {
        var level = Generate();

        Assert.Equal(new LevelSound("hall", "stone-hall", "wind"), level.Entities[1].Sound());
        Assert.Equal(new LevelSound("yard", null, "birds"), level.Entities[2].Sound());
    }

    [Fact]
    public void AnEmptyRoomOrAmbienceOrNameNamesNothing()
    {
        var sound = Point(LevelSound.Class, ("room", ""), ("ambience", "")).Sound()!.Value;

        Assert.Equal(new LevelSound("", null, null), sound);
    }

    [Fact]
    public void AnEntityOfAnotherClassCarriesNoSound()
    {
        Assert.Null(Point("trigger_once", ("room", "stone-hall")).Sound());
        Assert.Null(Generate().Entities[0].Sound());
    }

    [Fact]
    public void AListenerInsideTheHallStandsInItsVolumeAndOneInTheYardDoesNot()
    {
        var level = Generate();
        var (hall, yard) = (level.Entities[1], level.Entities[2]);

        Assert.True(LevelGeometry.InsideVolume(hall, new Vector3(-2, 1, 0), 32));
        Assert.False(LevelGeometry.InsideVolume(hall, new Vector3(2, 1, 0), 32));
        Assert.True(LevelGeometry.InsideVolume(yard, new Vector3(2, 1, 0), 32));
        Assert.Single(LevelGeometry.Volume(hall, 32, Vector3.Zero));
    }

    [Fact]
    public void ASoundVolumeIsNeitherDrawnNorCollidedWithAsItsBrushesAreTools()
    {
        var hall = Generate().Entities[1];

        Assert.Empty(LevelGeometry.Meshes(hall, 32, Vector3.Zero));
        Assert.Empty(LevelGeometry.Hulls(hall, 32, Vector3.Zero));
    }

    [Fact]
    public void ASpawnPointAndASoundVolumeAreKeptByAFileWrittenAndReadAgain()
    {
        var read = Level.Parse(Generate().Write());

        Assert.Equal(new LevelSound("hall", "stone-hall", "wind"), read.Entities[1].Sound());
        Assert.Equal(LevelSpawnKind.Item, read.Entities[5].Spawn(32)!.Value.Kind);
        Assert.Equal("health-pack", read.Entities[5].Spawn(32)!.Value.Item);
        Assert.Equal(Generate().Write(), read.Write());
    }

    [Fact]
    public void ALevelOfTheExampleHasNoProblem()
    {
        Assert.Empty(Generate().Check());
    }

    [Fact]
    public void ASoundVolumeOfNeitherRoomNorAmbienceAndOneOfNoBrushAreEachNamed()
    {
        var level = new Level();
        var bare = Point(LevelSound.Class, ("targetname", "bare"));
        bare.Brushes.Add(LevelBrush.Box(new LevelPoint(0, 0, 0), new LevelPoint(32, 32, 32), LevelTools.Trigger));
        level.Entities.Add(bare);
        level.Entities.Add(Point(LevelSound.Class, ("room", "stone-hall")));

        var problems = level.Check();

        Assert.Equal(
            [(0, "The sound_volume carries neither a room nor an ambience."), (1, "The sound_volume has no brush, so it holds no point.")],
            problems.Select(problem => (problem.Entity, problem.Message)));
        Assert.All(problems, problem => Assert.Equal((null, null), (problem.Key, problem.Brush)));
    }

    [Fact]
    public void ASpawnPointOfAKindThatDoesNotReadIsNamedByItsKey()
    {
        var level = new Level();
        level.Entities.Add(Point(LevelSpawn.Class, ("kind", "monster"), ("angle", "north")));

        var problems = level.Check();

        Assert.Equal(["angle", "kind"], problems.Select(problem => problem.Key).Order());
    }

    [Fact]
    public void TheSpawnsExampleIsTheFileItsGeneratorWrites()
    {
        var file = System.IO.Path.Combine(ExampleLevelTests.Root, Example);
        var written = Generate().Write();
        if (Environment.GetEnvironmentVariable("LEVELS_EXAMPLE_WRITE") == "1") File.WriteAllText(file, written);

        Assert.True(File.Exists(file) && File.ReadAllText(file).ReplaceLineEndings("\n") == written,
            $"{Example} is not what its generator writes. Run the tests with LEVELS_EXAMPLE_WRITE=1 to write it again.");
    }
}

using System.Numerics;
using Xunit;

namespace Levels.Tests;

/// <summary>
/// The patches of a level file, a quadratic Bezier surface of a grid of control points each,
/// read and written as Quake 3's format lays them out, tessellated to a mesh at the detail the
/// host asks for, and stopping sight where they stand as a brush does, held on a flat patch whose
/// every number is known, an arch and a pipe.
/// </summary>
public sealed class LevelPatchTests
{
    private const string Flat = """
        // Game: Levels
        // Format: Quake3 (Valve)
        // entity 0
        {
        "classname" "worldspawn"
        // brush 0
        {
        patchDef2
        {
        proto/wall
        ( 3 3 0 0 0 )
        (
        ( ( 0 0 0 0 0 ) ( 0 32 0 0 1 ) ( 0 64 0 0 2 ) )
        ( ( 32 0 0 1 0 ) ( 32 32 0 1 1 ) ( 32 64 0 1 2 ) )
        ( ( 64 0 0 2 0 ) ( 64 32 0 2 1 ) ( 64 64 0 2 2 ) )
        )
        }
        }
        }
        """;

    // The arch and the pipe, in one level over a floor, at 32 units a meter.
    internal static Level Generate()
    {
        var level = new Level { Game = "Levels", Format = Level.Quake3ValveFormat };
        var world = new LevelEntity();
        world["mapversion"] = "220";
        world["classname"] = "worldspawn";
        world.Brushes.Add(LevelBrush.Box(new LevelPoint(-160, -160, -16), new LevelPoint(288, 160, 0), "proto/floor"));

        // The arch spans X from the left foot to the right, three columns of depth in Y, and rises
        // to half its middle control point's height.
        var arch = new List<LevelPatchPoint>();
        for (var depth = -1; depth <= 1; depth++)
        {
            arch.Add(new LevelPatchPoint(new LevelPoint(-128, depth * 16, 0), depth + 1, 0));
            arch.Add(new LevelPatchPoint(new LevelPoint(-80, depth * 16, 192), depth + 1, 1));
            arch.Add(new LevelPatchPoint(new LevelPoint(-32, depth * 16, 0), depth + 1, 2));
        }

        world.Patches.Add(new LevelPatch("proto/stairs", 3, 3, arch));

        // The pipe lies along X at a radius of a meter, its rows running around it as four quarters
        // whose corner controls are the square's, so its front is the inside.
        var around = new (double Y, double Z)[] { (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1), (1, 0) };
        var pipe = new List<LevelPatchPoint>();
        for (var along = 0; along < 3; along++)
            for (var round = 0; round < around.Length; round++)
                pipe.Add(new LevelPatchPoint(new LevelPoint(32 + along * 96, 96 + around[round].Y * 32, 48 + around[round].Z * 32), along, round / 2.0));
        world.Patches.Add(new LevelPatch("proto/wall", 3, around.Length, pipe));
        level.Entities.Add(world);
        return level;
    }

    private static LevelPatch Patch(string text = Flat) => Level.Parse(text).Entities[0].Patches[0];

    [Fact]
    public void AMapWithAPatchReadsItsMaterialItsGridAndEveryPointWithItsTexture()
    {
        var entity = Level.Parse(Flat).Entities[0];

        Assert.Empty(entity.Brushes);
        var patch = Assert.Single(entity.Patches);
        Assert.Equal(("proto/wall", 3, 3), (patch.Material, patch.Width, patch.Height));
        Assert.Equal(9, patch.Points.Count);
        Assert.Equal(new LevelPatchPoint(new LevelPoint(32, 64, 0), 1, 2), patch[1, 2]);
        Assert.Equal(new LevelPatchPoint(new LevelPoint(0, 32, 0), 0, 1), patch[0, 1]);
    }

    [Fact]
    public void APatchWrittenAndReadAgainIsTheSamePatchAndTheSameText()
    {
        var level = Generate();

        var text = level.Write();
        var read = Level.Parse(text);

        Assert.Equal(text, read.Write());
        Assert.Equal(2, read.Entities[0].Patches.Count);
        Assert.Equal(level.Entities[0].Patches[1].Points, read.Entities[0].Patches[1].Points);
        Assert.Contains("// brush 2\n{\npatchDef2\n{\nproto/wall\n( 3 9 0 0 0 )", text);
    }

    [Fact]
    public void ABrushesAndPatchesFileReadsBackWithTheBrushesFirstAndKeepsBoth()
    {
        var read = Level.Parse(Generate().Write());

        Assert.Single(read.Entities[0].Brushes);
        Assert.Equal(2, read.Entities[0].Patches.Count);
    }

    [Theory]
    [InlineData("( 3 3 0 0 0 )", "( 4 3 0 0 0 )")]
    [InlineData("( 3 3 0 0 0 )", "( 3 1 0 0 0 )")]
    [InlineData("( 3 3 0 0 0 )", "( 3.5 3 0 0 0 )")]
    [InlineData("( 3 3 0 0 0 )", "( -3 3 0 0 0 )")]
    [InlineData("patchDef2", "patchDef3")]
    [InlineData("( 0 0 0 0 0 ) ( 0 32 0 0 1 ) ( 0 64 0 0 2 )", "( 0 0 0 0 0 ) ( 0 32 0 0 1 )")]
    [InlineData("( 64 0 0 2 0 )", "( 64 0 0 2 )")]
    [InlineData("( 64 64 0 2 2 )", "( 64 64 0 2 nan )")]
    public void APatchThatIsNotOneTheModuleReadsIsRefusedWithTheLineItIsOn(string was, string becomes)
    {
        var fault = Assert.Throws<FormatException>(() => Level.Parse(Flat.Replace(was, becomes, StringComparison.Ordinal)));

        Assert.Matches(@"line \d+", fault.Message);
    }

    [Fact]
    public void AFileThatEndsInAPatchIsRefusedAndNeverReadPastItsEnd()
    {
        var cut = Flat[..Flat.IndexOf("( ( 32 0", StringComparison.Ordinal)];

        Assert.Throws<FormatException>(() => Level.Parse(cut));
    }

    [Fact]
    public void ASizeThatIsOddAndThreeOrMoreIsTheOnlyOneAPatchIsMadeWith()
    {
        LevelPatchPoint[] Points(int count) => [.. Enumerable.Repeat(new LevelPatchPoint(new LevelPoint(0, 0, 0), 0, 0), count)];

        Assert.Throws<ArgumentException>(() => new LevelPatch("m", 2, 3, Points(6)));
        Assert.Throws<ArgumentException>(() => new LevelPatch("m", 3, 1, Points(3)));
        Assert.Throws<ArgumentException>(() => new LevelPatch("m", 3, 3, Points(8)));
        Assert.Equal(15, new LevelPatch("m", 5, 3, Points(15)).Points.Count);
    }

    [Fact]
    public void ATessellationHasAVertexForEachStepOfEachPartAndTwoTrianglesForEachQuad()
    {
        var patch = Patch();

        var mesh = LevelGeometry.Tessellate(patch, 32, Vector3.Zero, 4);

        Assert.Equal(5 * 5, mesh.Positions.Length);
        Assert.Equal(mesh.Positions.Length, mesh.Normals.Length);
        Assert.Equal(mesh.Positions.Length, mesh.Uvs.Length);
        Assert.Equal(4 * 4 * 2 * 3, mesh.Indices.Length);
        Assert.Equal("proto/wall", mesh.Material);
    }

    [Fact]
    public void AGridOfSeveralPartsJoinsThemAtOneVertexAlongTheirSeam()
    {
        var level = Generate();
        var pipe = level.Entities[0].Patches[1];

        var mesh = LevelGeometry.Tessellate(pipe, 32, Vector3.Zero, 2);

        // Three columns are one part along and nine rows are four parts around.
        Assert.Equal((1 * 2 + 1) * (4 * 2 + 1), mesh.Positions.Length);
    }

    [Fact]
    public void ADetailOfOneIsTheControlGridsCornersAndTheMostIsAsWideAsItGoes()
    {
        var patch = Patch();

        var coarse = LevelGeometry.Tessellate(patch, 32, Vector3.Zero, 1);
        var fine = LevelGeometry.Tessellate(patch, 32, Vector3.Zero, LevelGeometry.MaxPatchDetail);

        Assert.Equal(4, coarse.Positions.Length);
        Assert.Equal(6, coarse.Indices.Length);
        Assert.Equal(65 * 65, fine.Positions.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => LevelGeometry.Tessellate(patch, 32, Vector3.Zero, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => LevelGeometry.Tessellate(patch, 32, Vector3.Zero, LevelGeometry.MaxPatchDetail + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LevelGeometry.Tessellate(patch, 0, Vector3.Zero));
    }

    [Fact]
    public void ASurfacePassesThroughItsCornersAndIsPulledOnlyHalfwayToAControlBetweenThem()
    {
        // The middle control of the arch's curve is 192 up, and a Bezier curve reaches half of it.
        var arch = Generate().Entities[0].Patches[0];

        var mesh = LevelGeometry.Tessellate(arch, 32, Vector3.Zero, 4);

        Assert.Contains(mesh.Positions, p => Near(p, new Vector3(-128 / 32f, 0, 16 / 32f)));
        Assert.Equal(96 / 32f, mesh.Positions.Max(p => p.Y), 4);
        Assert.Contains(mesh.Positions, p => Near(p, new Vector3(-80 / 32f, 96 / 32f, 0)));
    }

    [Fact]
    public void ATexturePassesThroughTheSameWeightsAsThePositions()
    {
        var mesh = LevelGeometry.Tessellate(Patch(), 32, Vector3.Zero, 2);

        // A flat patch whose u is its column and v its row, so each vertex's u is its X over 32.
        for (var i = 0; i < mesh.Positions.Length; i++)
        {
            Assert.Equal(mesh.Positions[i].X, mesh.Uvs[i].X, 4);
            Assert.Equal(-mesh.Positions[i].Z, mesh.Uvs[i].Y, 4);
        }
    }

    [Fact]
    public void AMeshIsGivenAboutThePlaceItIsAskedFor()
    {
        var at = new Vector3(5, 6, 7);

        var one = LevelGeometry.Tessellate(Patch(), 32, Vector3.Zero, 2);
        var two = LevelGeometry.Tessellate(Patch(), 32, at, 2);

        for (var i = 0; i < one.Positions.Length; i++) Assert.True(Near(one.Positions[i] - at, two.Positions[i]));
    }

    [Fact]
    public void AFlatPatchOfColumnsAlongXAndRowsAlongYFacesUpwardsInTheFileAndInTheMeters()
    {
        var mesh = LevelGeometry.Tessellate(Patch(), 32, Vector3.Zero, 3);

        Assert.All(mesh.Normals, normal => Assert.True(Near(normal, Vector3.UnitY)));
        for (var i = 0; i < mesh.Indices.Length; i += 3)
        {
            var (a, b, c) = (mesh.Positions[mesh.Indices[i]], mesh.Positions[mesh.Indices[i + 1]], mesh.Positions[mesh.Indices[i + 2]]);
            Assert.True(Vector3.Cross(b - a, c - a).Y > 0, "A triangle is wound clockwise from the front.");
        }
    }

    [Fact]
    public void TurningTheRowsAroundTurnsTheFrontAround()
    {
        var patch = Patch();
        var turned = new LevelPatch("m", 3, 3, [.. Enumerable.Range(0, 3).SelectMany(column => Enumerable.Range(0, 3).Select(row => patch[column, 2 - row]))]);

        var mesh = LevelGeometry.Tessellate(turned, 32, Vector3.Zero, 2);

        Assert.All(mesh.Normals, normal => Assert.True(Near(normal, -Vector3.UnitY)));
    }

    [Fact]
    public void AnArchsTrianglesAreWoundBackwardsOnTheInsideOfItsCurve()
    {
        var mesh = LevelGeometry.Tessellate(Generate().Entities[0].Patches[0], 32, Vector3.Zero, 4);

        // The front is the column direction, along Y in the file, crossed with the row direction,
        // along X at the top, which is down in the file and so down in the meters.
        var top = Enumerable.Range(0, mesh.Positions.Length).MaxBy(i => mesh.Positions[i].Y);
        Assert.True(mesh.Normals[top].Y < -0.99f, $"{mesh.Positions[top]} {mesh.Normals[top]}");
    }

    [Fact]
    public void ThePipeIsRoundWithinTheErrorAQuadraticQuarterHasAndFacesInward()
    {
        var mesh = LevelGeometry.Tessellate(Generate().Entities[0].Patches[1], 32, Vector3.Zero, 8);

        // A quarter whose control is the square's corner lies as far as 1.0607 of the radius at
        // its middle.
        var axis = new Vector3(0, 48 / 32f, -96 / 32f);
        foreach (var (position, normal) in mesh.Positions.Zip(mesh.Normals))
        {
            var out_ = new Vector3(0, position.Y - axis.Y, position.Z - axis.Z);
            Assert.InRange(out_.Length(), 0.99f, 1.0608f);
            Assert.True(Vector3.Dot(normal, out_) < 0, "A normal of the pipe points out of its hollow.");
        }
    }

    [Fact]
    public void AnEntityMeshesItsPatchesAfterItsBrushesIntoTheMeshOfTheirMaterial()
    {
        var world = Generate().Entities[0];

        var meshes = LevelGeometry.Meshes(world, 32, Vector3.Zero, patchDetail: 2);

        Assert.Equal(["proto/floor", "proto/stairs", "proto/wall"], meshes.Select(mesh => mesh.Material));
        // The arch is one part by one at a detail of two, three vertices a side.
        Assert.Equal(3 * 3, meshes[1].Positions.Length);
        Assert.All(meshes, mesh => Assert.All(mesh.Indices, index => Assert.True(index < mesh.Positions.Length)));
    }

    [Fact]
    public void APatchOfAMaterialABrushIsDrawnWithJoinsTheBrushesMesh()
    {
        var world = Generate().Entities[0];
        world.Patches[0].Material = "proto/floor";

        var meshes = LevelGeometry.Meshes(world, 32, Vector3.Zero, patchDetail: 2);

        var floor = meshes.Single(mesh => mesh.Material == "proto/floor");
        Assert.Equal(24 + 3 * 3, floor.Positions.Length);
        Assert.Equal(2, meshes.Count);
        Assert.All(floor.Indices, index => Assert.True(index < floor.Positions.Length));
    }

    [Fact]
    public void ACollisionShapeIncludesAPatchUnlessItsMaterialIsOneNothingCollidesWith()
    {
        var world = Generate().Entities[0];
        var solid = LevelGeometry.Collision(world, 32, Vector3.Zero, 2);
        world.Patches[0].Material = LevelTools.Skip;
        world.Patches[1].Material = LevelTools.Trigger;

        var without = LevelGeometry.Collision(world, 32, Vector3.Zero, 2);

        Assert.True(solid.Indices.Length > without.Indices.Length);
        Assert.Equal(36, without.Indices.Length);
    }

    [Fact]
    public void AFlatteningKeepsTheGroupsAndTheLayersPatchesInTheWorld()
    {
        var level = Level.Parse(Flat);
        var group = new LevelEntity();
        group["classname"] = "func_group";
        group["_tb_type"] = "_tb_group";
        group.Patches.Add(level.Entities[0].Patches[0]);
        level.Entities.Add(group);

        var flat = level.Flattened();

        Assert.Equal(2, flat.Entities[0].Patches.Count);
        Assert.Single(flat.Entities);
    }

    [Fact]
    public void ALevelWithOnlyAPatchInAGroupGetsAWorldToHoldIt()
    {
        var group = new LevelEntity();
        group["classname"] = "func_group";
        group["_tb_type"] = "_tb_group";
        group["_tb_id"] = "1";
        group.Patches.Add(Patch());
        var level = new Level { Game = "Levels", Format = Level.Quake3ValveFormat };
        level.Entities.Add(group);

        var flat = level.Flattened();

        Assert.Equal("worldspawn", flat.Entities[0]["classname"]);
        Assert.Single(flat.Entities[0].Patches);
    }

    [Fact]
    public void ABrushEntityOfPatchesStandsUnturnedAndRefusesAPlacementAsABrushEntityDoes()
    {
        var entity = new LevelEntity();
        entity["classname"] = "func_door";
        entity.Patches.Add(Patch());

        Assert.Throws<ArgumentException>(() =>
            entity.Place(new LevelPlacement(Vector3.Zero, Quaternion.CreateFromAxisAngle(Vector3.UnitY, 1)), 32));
    }

    [Fact]
    public void ABrushEntityOfPatchesMakesItsPlaceTheMiddleOfItsControlPointsWhereItNamesNone()
    {
        var entity = new LevelEntity();
        entity["classname"] = "func_door";
        entity.Patches.Add(Patch());

        var placed = entity.Placement(32);

        Assert.Equal(Quaternion.Identity, placed.Rotation);
        Assert.True(Near(placed.Position, new Vector3(1, 0, -1)));
    }

    [Fact]
    public void AWrittenLevelRefusesAPatchWhoseMaterialIsNotOneWordOrWhosePointIsNotANumber()
    {
        var level = Level.Parse(Flat);
        level.Entities[0].Patches[0].Material = "two words";
        Assert.Throws<InvalidOperationException>(level.Write);

        level.Entities[0].Patches[0].Material = "proto/wall";
        level.Entities[0].Patches[0][1, 1] = new LevelPatchPoint(new LevelPoint(double.NaN, 0, 0), 0, 0);
        Assert.Throws<InvalidOperationException>(level.Write);
        var problem = Assert.Single(level.Check());
        Assert.Equal((0, 0), (problem.Entity, problem.Brush));
    }

    // The cells of the arch and pipe at a quarter meter, the floor's included.
    private static List<LevelCell> Cells() => [.. LevelGeometry.Cells(Generate().Entities[0], 0.25, 32)];

    [Fact]
    public void TheArchFillsItsFeetAndItsTopAndLeavesTheOpeningUnderItEmpty()
    {
        var cells = Cells().Where(cell => cell.Material == "proto/stairs").ToList();

        // Its left foot at x = -128 is -4 meters, the cell index -16, and its top is 3 meters up,
        // the cell 12, where its depth of 32 units spans a meter along Z.
        Assert.Contains(cells, cell => cell.X == -16 && cell.Y == 0);
        Assert.Contains(cells, cell => cell.X == -10 && cell.Y == 11);
        Assert.DoesNotContain(cells, cell => cell.X == -10 && cell.Y is >= 1 and <= 8);
    }

    [Fact]
    public void ThePipesHollowSeesAlongItsLengthAndNeverThroughItsWall()
    {
        var cells = Cells();
        var (low, high) = (new LevelCellIndex(-24, -4, -16), new LevelCellIndex(40, 24, 8));
        // The pipe's axis at 4 meters along X, 1.5 up and 3 back.
        var inside = new LevelCellIndex(16, 6, -12);

        var sees = LevelGeometry.Visible(cells, low, high, inside);

        Assert.Contains(new LevelCellIndex(26, 6, -12), sees);
        foreach (var cell in sees.Where(cell => cell.X is >= 6 and <= 26))
        {
            var (dy, dz) = ((cell.Y + 0.5) * 0.25 - 1.5, (cell.Z + 0.5) * 0.25 + 3);
            Assert.True(Math.Sqrt(dy * dy + dz * dz) <= 1.1, $"{cell} sees through the pipe's wall.");
        }
    }

    [Fact]
    public void TheSameCellSeesOutOfAnOpenPipeEndsAndWasNotShutByTheTest()
    {
        var bare = new Level { Game = "Levels", Format = Level.Quake3ValveFormat };
        var world = new LevelEntity();
        world["classname"] = "worldspawn";
        world.Brushes.Add(LevelBrush.Box(new LevelPoint(-160, -160, -16), new LevelPoint(288, 160, 0), "proto/floor"));
        bare.Entities.Add(world);
        var cells = LevelGeometry.Cells(world, 0.25, 32);

        var sees = LevelGeometry.Visible(cells, new LevelCellIndex(-24, -4, -16), new LevelCellIndex(40, 24, 8), new LevelCellIndex(16, 6, -12));

        Assert.Contains(new LevelCellIndex(16, 6, -4), sees);
    }

    [Fact]
    public void ACellOfAFlatPatchTouchesItsLayerOfCellsAndTheGridsCoarsePatchStillSealsAWall()
    {
        var wall = Level.Parse(Flat).Entities[0];

        var fine = LevelGeometry.Cells(wall, 0.5, 32);
        var coarse = LevelGeometry.Cells(wall, 0.5, 32, patchDetail: 1);

        // 64 units square is 2 meters, 4 by 4 cells, in the plane at Z 0 that the cells at the
        // plane's two sides both touch, and the coarse one of two triangles fills the same.
        Assert.Equal(coarse.Select(cell => (cell.X, cell.Y, cell.Z)), fine.Select(cell => (cell.X, cell.Y, cell.Z)));
        Assert.All(fine, cell => Assert.Equal("proto/wall", cell.Material));
        Assert.InRange(fine.Count, 16, 32);
    }

    [Fact]
    public void ThePatchesExampleIsTheFileItsGeneratorWrites()
    {
        var file = System.IO.Path.Combine(ExampleLevelTests.Root, "TrenchBroom/examples/patches.map");
        var written = Generate().Write();
        if (Environment.GetEnvironmentVariable("LEVELS_EXAMPLE_WRITE") == "1") File.WriteAllText(file, written);

        Assert.True(File.Exists(file) && File.ReadAllText(file).ReplaceLineEndings("\n") == written,
            "TrenchBroom/examples/patches.map is not what its generator writes. Run the tests with LEVELS_EXAMPLE_WRITE=1 to write it again.");
    }

    private static bool Near(Vector3 one, Vector3 other) => Vector3.Distance(one, other) < 1e-3f;
}

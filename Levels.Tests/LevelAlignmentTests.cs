using Xunit;

namespace Levels.Tests;

/// <summary>
/// Where a face's texture falls once its axes are turned, its scales are not one and its offsets
/// are not nothing, held to the texels TrenchBroom places there, and a level edited that way,
/// written and read again holding every number it was given to the last bit.
/// </summary>
/// <remarks>
/// The reference is TrenchBroom's own, from its source and not from the editor, which was not
/// opened for these tests. A texel is the point's dot with the axis over the scale, the offset
/// added and the sum over the material's size, and a scale of nothing or all but nothing counts
/// as one.
/// </remarks>
public sealed class LevelAlignmentTests
{
    private static readonly double Cos = Math.Sqrt(3) / 2;

    // The top of a floor turned thirty degrees about its normal, counterclockwise seen from above,
    // as the axes a Valve 220 file holds carry the rotation.
    private static LevelFace Turned(double scaleU, double scaleV, double uOffset, double vOffset) => new(
        new LevelPoint(0, 0, 32), new LevelPoint(64, 0, 32), new LevelPoint(0, -64, 32), "floor",
        new LevelPoint(Cos, 0.5, 0), uOffset, new LevelPoint(0.5, -Cos, 0), vOffset, 30, scaleU, scaleV);

    // TrenchBroom's texel, step for step.
    private static (float U, float V) Reference(LevelFace face, LevelPoint point, double width, double height)
    {
        static double Safe(double scale) => Math.Abs(scale) <= 0.001 ? 1 : scale;
        var u = (float)LevelPoint.Dot(point, face.UAxis * (1 / Safe(face.ScaleU)));
        var v = (float)LevelPoint.Dot(point, face.VAxis * (1 / Safe(face.ScaleV)));
        return ((u + (float)face.UOffset) / (float)width, (v + (float)face.VOffset) / (float)height);
    }

    [Fact]
    public void AFaceTurnedScaledAndMovedFallsWhereTrenchBroomPutsIt()
    {
        var face = Turned(2, 0.5, 8, -4);

        var texel = LevelGeometry.Texel(face, new LevelPoint(64, 32, 32), 32, 32);

        // By hand, U is (64 cos 30 + 32 / 2) / 2 + 8 over 32, and V is
        // (64 / 2 - 32 cos 30) / 0.5 - 4 over 32.
        Assert.Equal(1.3660254, texel.X, 5);
        Assert.Equal(0.1429492, texel.Y, 5);
    }

    [Fact]
    public void ATurnedFaceAgreesWithTheReferenceAcrossItsScalesOffsetsAndSizes()
    {
        var random = new Random(9);
        for (var i = 0; i < 2000; i++)
        {
            var face = Turned(Between(random, -4, 4), Between(random, -4, 4), Between(random, -512, 512), Between(random, -512, 512));
            var point = new LevelPoint(Between(random, -1024, 1024), Between(random, -1024, 1024), 32);
            var (width, height) = (random.Next(1, 9) * 16.0, random.Next(1, 9) * 16.0);

            var texel = LevelGeometry.Texel(face, point, width, height);
            var (u, v) = Reference(face, point, width, height);

            Assert.True(Close(u, texel.X), $"U {texel.X} against {u} for {face} at {point}");
            Assert.True(Close(v, texel.Y), $"V {texel.Y} against {v} for {face} at {point}");
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.0005)]
    [InlineData(-0.0009)]
    [InlineData(-0.0)]
    public void AScaleOfNothingOrAllButCountsAsOne(double scale)
    {
        var point = new LevelPoint(40, 24, 32);

        var texel = LevelGeometry.Texel(Turned(scale, scale, 3, 5), point, 32, 32);
        var one = LevelGeometry.Texel(Turned(1, 1, 3, 5), point, 32, 32);

        Assert.True(float.IsFinite(texel.X) && float.IsFinite(texel.Y));
        Assert.Equal(one, texel);
    }

    [Fact]
    public void AScaleJustOverAllButNothingScalesAsItSays()
    {
        var point = new LevelPoint(40, 24, 32);

        var texel = LevelGeometry.Texel(Turned(0.002, -0.002, 0, 0), point, 32, 32);
        var one = LevelGeometry.Texel(Turned(1, 1, 0, 0), point, 32, 32);

        Assert.Equal(one.X / 0.002f, texel.X, 0.01 * Math.Abs(one.X / 0.002f));
        Assert.Equal(-one.Y / 0.002f, texel.Y, 0.01 * Math.Abs(one.Y / 0.002f));
    }

    [Fact]
    public void ANegativeScaleTurnsTheDirectionTheTextureRunsAndTheOffsetStillMovesItTheSameWay()
    {
        var origin = new LevelPoint(0, 0, 32);
        var along = new LevelPoint(Cos * 32, 16, 32);

        var plain = LevelGeometry.Texel(Turned(1, 1, 8, 0), along, 32, 32);
        var flipped = LevelGeometry.Texel(Turned(-1, 1, 8, 0), along, 32, 32);

        Assert.Equal(8f / 32, LevelGeometry.Texel(Turned(-1, 1, 8, 0), origin, 32, 32).X, 5);
        Assert.Equal(plain.X - 8f / 32, -(flipped.X - 8f / 32), 5);
    }

    private static double Between(Random random, double low, double high) => low + random.NextDouble() * (high - low);

    private static bool Close(float expected, float actual) => Math.Abs(expected - actual) <= 1e-4 * Math.Max(1, Math.Abs(expected));

    // The bits of a number, the sign of a zero left out, which the file does not keep.
    private static long Bits(double value) => value == 0 ? 0 : BitConverter.DoubleToInt64Bits(value);

    private static IEnumerable<long> Numbers(LevelFace face) => new[]
    {
        face.First.X, face.First.Y, face.First.Z, face.Second.X, face.Second.Y, face.Second.Z, face.Third.X, face.Third.Y, face.Third.Z,
        face.UAxis.X, face.UAxis.Y, face.UAxis.Z, face.UOffset, face.VAxis.X, face.VAxis.Y, face.VAxis.Z, face.VOffset,
        face.Rotation, face.ScaleU, face.ScaleV,
    }.Select(Bits);

    // A number as an editor leaves one, long, small, large or round.
    private static double Awkward(Random random) => random.Next(5) switch
    {
        0 => random.NextDouble() * 2 - 1,
        1 => (random.NextDouble() - 0.5) * 1e-9,
        2 => (random.NextDouble() - 0.5) * 1e12,
        3 => Math.Round((random.NextDouble() - 0.5) * 256) / 8,
        _ => (random.NextDouble() - 0.5) * Math.Pow(10, random.Next(-30, 30)),
    };

    [Fact]
    public void ALevelEditedWrittenAndReadAgainHoldsEveryNumberToTheLastBit()
    {
        var random = new Random(220);
        var level = Level.Parse(LevelTests.Room);
        foreach (var entity in level.Entities)
            foreach (var brush in entity.Brushes)
                for (var i = 0; i < brush.Faces.Count; i++)
                {
                    var face = brush.Faces[i];
                    brush.Faces[i] = face with
                    {
                        First = new LevelPoint(Awkward(random), Awkward(random), Awkward(random)),
                        UAxis = new LevelPoint(Awkward(random), Awkward(random), Awkward(random)),
                        VAxis = new LevelPoint(Awkward(random), Awkward(random), Awkward(random)),
                        UOffset = Awkward(random),
                        VOffset = Awkward(random),
                        Rotation = Awkward(random),
                        ScaleU = Awkward(random),
                        ScaleV = Awkward(random),
                    };
                }

        var read = Level.Parse(level.Write());

        Assert.Equal(level.Entities.Count, read.Entities.Count);
        for (var e = 0; e < level.Entities.Count; e++)
        {
            Assert.Equal(level.Entities[e].Brushes.Count, read.Entities[e].Brushes.Count);
            for (var b = 0; b < level.Entities[e].Brushes.Count; b++)
            {
                var (was, is_) = (level.Entities[e].Brushes[b].Faces, read.Entities[e].Brushes[b].Faces);
                Assert.Equal(was.Count, is_.Count);
                for (var f = 0; f < was.Count; f++)
                {
                    Assert.Equal(was[f].Material, is_[f].Material);
                    Assert.Equal(Numbers(was[f]), Numbers(is_[f]));
                }
            }
        }

        Assert.Equal(level.Write(), read.Write());
    }

    [Fact]
    public void ALevelEditedAndSavedPlacesItsTextureWhereItDidBeforeItWasSaved()
    {
        var level = Level.Parse(LevelTests.Room);
        var brush = level.Entities[0].Brushes[0];
        brush.Faces[0] = brush.Faces[0] with { UAxis = new LevelPoint(Cos, 0.5, 0), VAxis = new LevelPoint(0.5, -Cos, 0), Rotation = 30, ScaleU = 2, ScaleV = 0.5, UOffset = 8.125, VOffset = -4.0625 };

        var read = Level.Parse(level.Write());

        var (was, is_) = (brush.Faces[0], read.Entities[0].Brushes[0].Faces[0]);
        foreach (var point in new[] { was.First, was.Second, was.Third, new LevelPoint(1e3, -7e2, 5) })
            Assert.Equal(LevelGeometry.Texel(was, point, 64, 32), LevelGeometry.Texel(is_, point, 64, 32));
    }

    [Fact]
    public void TheSignOfAZeroIsTheOneThingAFileDoesNotKeepAndNoTexelShowsIt()
    {
        var level = Level.Parse(LevelTests.Room);
        var brush = level.Entities[0].Brushes[0];
        brush.Faces[0] = brush.Faces[0] with { UOffset = -0.0, VOffset = -0.0 };

        var read = Level.Parse(level.Write()).Entities[0].Brushes[0].Faces[0];

        Assert.Equal(0.0, read.UOffset);
        Assert.False(double.IsNegative(read.UOffset));
        Assert.Equal(
            LevelGeometry.Texel(brush.Faces[0], brush.Faces[0].First, 32, 32),
            LevelGeometry.Texel(read, brush.Faces[0].First, 32, 32));
    }
}

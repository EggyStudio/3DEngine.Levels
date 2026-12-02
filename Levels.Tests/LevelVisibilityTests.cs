using Xunit;

namespace Levels.Tests;

/// <summary>
/// What the filled cells of a grid say of the open ones between them, the faces a reader passes
/// through from one open cell to the next and the cells one open cell sees from its middle, held
/// on a row of cells, a corner and the example room's door.
/// </summary>
public sealed class LevelVisibilityTests
{
    // The example room at half meters, so its walls, 16 units thick, fill a cell across.
    private const double Cell = 0.5;
    private const double Units = 32;

    private static readonly LevelCellIndex RoomLow = new(-10, 0, -10);
    private static readonly LevelCellIndex RoomHigh = new(12, 7, 10);

    private static LevelCell Stone(int x, int y, int z) => new(x, y, z, "stone");

    private static IReadOnlyList<LevelCell> Room(bool doorShut)
    {
        var level = ExampleLevelTests.Generate();
        var cells = new List<LevelCell>();
        foreach (var entity in level.Entities)
            if (entity.Brushes.Count > 0 && (doorShut || entity["classname"] == "worldspawn"))
                cells.AddRange(LevelGeometry.Cells(entity, Cell, Units));
        return cells;
    }

    [Fact]
    public void ARowOfThreeOpenCellsHasAPortalBetweenEachNeighbor()
    {
        var portals = LevelGeometry.Portals([], new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 0));

        Assert.Equal(
            [
                new LevelPortal(new LevelCellIndex(0, 0, 0), new LevelCellIndex(1, 0, 0)),
                new LevelPortal(new LevelCellIndex(1, 0, 0), new LevelCellIndex(2, 0, 0)),
            ],
            portals);
    }

    [Fact]
    public void AFilledCellHasNoPortalAndTheCellsBesideItAreNotJoinedThroughIt()
    {
        var portals = LevelGeometry.Portals([Stone(1, 0, 0)], new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 0));

        Assert.Empty(portals);
    }

    [Fact]
    public void ABoxOfCellsHasAPortalOnEveryFaceTwoOfItsCellsShare()
    {
        // Two by three by four cells: a face a cell shares with its neighbor along each axis.
        var portals = LevelGeometry.Portals([], new LevelCellIndex(0, 0, 0), new LevelCellIndex(1, 2, 3));

        Assert.Equal(1 * 3 * 4 + 2 * 2 * 4 + 2 * 3 * 3, portals.Count);
        Assert.All(portals, portal => Assert.True(Compare(portal.From, portal.To) < 0));
        Assert.Equal(portals.OrderBy(portal => portal.From.X).ThenBy(portal => portal.From.Y)
            .ThenBy(portal => portal.From.Z).ThenBy(portal => Axis(portal)), portals);
    }

    private static int Compare(LevelCellIndex one, LevelCellIndex other) =>
        (one.X, one.Y, one.Z).CompareTo((other.X, other.Y, other.Z));

    private static int Axis(LevelPortal portal) => portal.To.X != portal.From.X ? 0 : portal.To.Y != portal.From.Y ? 1 : 2;

    [Fact]
    public void ACellSeesTheOpenCellsOfItsRowUpToTheFilledOne()
    {
        var sees = LevelGeometry.Visible([Stone(3, 0, 0)], new LevelCellIndex(0, 0, 0), new LevelCellIndex(5, 0, 0), new LevelCellIndex(1, 0, 0));

        Assert.Equal([new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 0)], sees);
    }

    [Fact]
    public void ACellSeesNoCellOfItsOwnWhenItIsFilled()
    {
        var sees = LevelGeometry.Visible([Stone(1, 0, 0)], new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 0), new LevelCellIndex(1, 0, 0));

        Assert.Empty(sees);
    }

    [Fact]
    public void ACellOutsideTheBoxSeesNothing()
    {
        var sees = LevelGeometry.Visible([], new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 0), new LevelCellIndex(3, 0, 0));

        Assert.Empty(sees);
    }

    [Fact]
    public void ALineThroughTheCornerOfFilledCellsIsStoppedWhetherOneIsFilledOrBoth()
    {
        // From the middle of one cell to the middle of the one diagonal to it the line crosses the
        // two cells' shared corner, touching the two cells beside, and either filled stops it.
        var from = new LevelCellIndex(0, 0, 0);
        var to = new LevelCellIndex(1, 0, 1);

        Assert.DoesNotContain(to, LevelGeometry.Visible([Stone(1, 0, 0), Stone(0, 0, 1)], from, to, from));
        Assert.DoesNotContain(to, LevelGeometry.Visible([Stone(1, 0, 0)], new LevelCellIndex(0, 0, 0), to, from));
        Assert.DoesNotContain(to, LevelGeometry.Visible([Stone(0, 0, 1)], new LevelCellIndex(0, 0, 0), to, from));
        Assert.Contains(to, LevelGeometry.Visible([], from, to, from));
    }

    [Fact]
    public void ALineThroughTheCornerOfEightCellsIsStoppedByAnyOfTheSixBetween()
    {
        // The line from (0,0,0) to (1,1,1) crosses the cube's corner where eight cells meet, and
        // each of the six between the two ends stops it, or none does.
        var from = new LevelCellIndex(0, 0, 0);
        var to = new LevelCellIndex(1, 1, 1);
        var between = new[] { (1, 0, 0), (0, 1, 0), (0, 0, 1), (1, 1, 0), (1, 0, 1), (0, 1, 1) };

        Assert.Contains(to, LevelGeometry.Visible([], from, to, from));
        foreach (var (x, y, z) in between)
            Assert.DoesNotContain(to, LevelGeometry.Visible([Stone(x, y, z)], from, to, from));
    }

    [Fact]
    public void SightThroughACornerIsMutual()
    {
        var shut = new[] { Stone(1, 0, 0), Stone(2, 0, 2) };
        var (low, high) = (new LevelCellIndex(0, 0, 0), new LevelCellIndex(3, 1, 3));
        foreach (var from in LevelGeometry.Visible([], low, high, low))
            foreach (var other in LevelGeometry.Visible(shut, low, high, from))
                Assert.Contains(from, LevelGeometry.Visible(shut, low, high, other));
    }

    [Fact]
    public void ALineThroughAFilledCellOffTheCornerIsStopped()
    {
        // The line from (0,0,0) to (2,0,1) leaves its first cell along X, into (1,0,0), crosses
        // into (1,0,1) at its middle and then into (2,0,1), so both of those stop it.
        var shut = new[] { Stone(1, 0, 0), Stone(1, 0, 1) };

        var sees = LevelGeometry.Visible(shut, new LevelCellIndex(0, 0, 0), new LevelCellIndex(2, 0, 1), new LevelCellIndex(0, 0, 0));

        Assert.DoesNotContain(new LevelCellIndex(2, 0, 1), sees);
    }

    [Fact]
    public void WhatOneCellSeesInTheRoomSeesItBack()
    {
        var cells = Room(doorShut: false);
        var from = new LevelCellIndex(3, 1, -2);
        foreach (var other in LevelGeometry.Visible(cells, RoomLow, RoomHigh, from))
            Assert.Contains(from, LevelGeometry.Visible(cells, RoomLow, RoomHigh, other));
    }

    // The portals from cell x to the next along X within the east wall's length, the rows of Z the
    // wall stands across from the corner of the north wall to the south wall's.
    private static IEnumerable<LevelPortal> Through(IEnumerable<LevelPortal> portals, int x) =>
        portals.Where(portal => portal.From.X == x && portal.To.X == x + 1 && portal.From.Z is >= -9 and <= 8);

    [Fact]
    public void ARoomWithItsDoorShutHasNoPortalThroughTheDoorway()
    {
        var portals = LevelGeometry.Portals(Room(doorShut: true), RoomLow, RoomHigh);

        Assert.Empty(Through(portals, 7));
        Assert.Empty(Through(portals, 8));
    }

    [Fact]
    public void ARoomWithItsDoorOpenHasAPortalOnEachFaceOfTheArchedOpeningAndAnotherBeyondIt()
    {
        var portals = LevelGeometry.Portals(Room(doorShut: false), RoomLow, RoomHigh);

        // The opening is four cells across and five high where its arch allows, and two across in
        // the sixth, where the arch narrows to 43 units.
        Assert.Equal(22, Through(portals, 7).Count());
        Assert.Equal(22, Through(portals, 8).Count());
    }

    [Fact]
    public void ACellInTheRoomSeesThroughTheDoorwayOnlyWhenTheDoorIsOpen()
    {
        var inside = new LevelCellIndex(0, 0, 0);
        var outside = new LevelCellIndex(11, 0, 0);

        Assert.DoesNotContain(outside, LevelGeometry.Visible(Room(doorShut: true), RoomLow, RoomHigh, inside));
        Assert.Contains(outside, LevelGeometry.Visible(Room(doorShut: false), RoomLow, RoomHigh, inside));
    }

    [Fact]
    public void ACellInTheRoomNeverSeesThroughAWallBesideTheDoorway()
    {
        var sees = LevelGeometry.Visible(Room(doorShut: false), RoomLow, RoomHigh, new LevelCellIndex(0, 0, 6));

        // The east wall fills cell 8 along X and the north wall cell 8 along Z, and only the
        // doorway's rows of Z from minus two to one are open in the east wall.
        Assert.DoesNotContain(sees, cell => cell.Z >= 8 || (cell.X == 8 && cell.Z > 1));
    }
}

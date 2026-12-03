namespace Levels;

public static partial class LevelGeometry
{
    /// <summary>
    /// The faces two open cells of a grid share, each a way a reader passes from one cell to the
    /// next, in order of the lesser cell along X, then Y, then Z, and for one cell along X, then
    /// Y, then Z.
    /// </summary>
    /// <param name="filled">The cells a level's brushes fill, as
    /// <see cref="Cells(LevelEntity, double, double, int)"/> gives them, a cell given twice
    /// counting once.</param>
    /// <param name="low">The least index along each axis of the cells looked at, inclusive.</param>
    /// <param name="high">The greatest index along each axis of the cells looked at,
    /// inclusive.</param>
    /// <remarks>
    /// <para>
    /// A cell is open where it lies within the two corners and no filled cell holds its index. The
    /// grid has no edge of its own, so the corners say where the level ends, and a face on the
    /// edge of them has no portal, as a cell outside them is not looked at. A brush entity whose
    /// cells are left out, a door that stands open, leaves its cells open.
    /// </para>
    /// <para>
    /// Two open cells share a face when they differ by one along one axis, and a diagonal one
    /// shares no face, an edge or a corner not being a way through. An engine that cuts a level
    /// into sectors joins the open cells these portals join.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">A corner's index is below the other's along an
    /// axis.</exception>
    public static IReadOnlyList<LevelPortal> Portals(IEnumerable<LevelCell> filled, LevelCellIndex low, LevelCellIndex high)
    {
        ArgumentNullException.ThrowIfNull(filled);
        Check(low, high);
        var shut = Shut(filled);
        var portals = new List<LevelPortal>();
        for (var x = low.X; x <= high.X; x++)
        for (var y = low.Y; y <= high.Y; y++)
        for (var z = low.Z; z <= high.Z; z++)
        {
            if (shut.Contains((x, y, z))) continue;
            var from = new LevelCellIndex(x, y, z);
            foreach (var to in new[] { new LevelCellIndex(x + 1, y, z), new LevelCellIndex(x, y + 1, z), new LevelCellIndex(x, y, z + 1) })
                if (to.X <= high.X && to.Y <= high.Y && to.Z <= high.Z && !shut.Contains((to.X, to.Y, to.Z)))
                    portals.Add(new LevelPortal(from, to));
        }

        return portals;
    }

    /// <summary>
    /// The open cells one open cell sees, those a straight line from its middle to theirs reaches
    /// through open cells alone, in order along X, then Y, then Z.
    /// </summary>
    /// <param name="filled">The cells a level's brushes fill, as <see cref="Portals"/> takes
    /// them.</param>
    /// <param name="low">The least index along each axis of the cells looked at, inclusive.</param>
    /// <param name="high">The greatest index along each axis of the cells looked at,
    /// inclusive.</param>
    /// <param name="from">The cell that looks, which is not among those it sees.</param>
    /// <returns>The cells seen, none where the cell looking is filled or outside the
    /// corners.</returns>
    /// <remarks>
    /// <para>
    /// The line passes the cells a grid walk passes, each step into the cell whose side the line
    /// crosses next. Where it crosses the sides of two cells or three at one instant, at an edge
    /// or a corner, it touches every cell that shares that edge or corner, and one of them filled
    /// stops it, so a line that runs along the seam of two filled cells, or through a filled
    /// cell's edge or corner, is blocked, as light is by a seam that lets sight through. The test
    /// is done in whole numbers, so the walk from one cell to another and back touches the same
    /// cells and sight is mutual, as the tests hold it.
    /// </para>
    /// <para>
    /// Each cell is walked to separately, so the cost for every cell is the open cells squared
    /// times the longest line across the corners, which suits a few thousand cells and is costly
    /// for more.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">A corner's index is below the other's along an
    /// axis.</exception>
    public static IReadOnlyList<LevelCellIndex> Visible(
        IEnumerable<LevelCell> filled, LevelCellIndex low, LevelCellIndex high, LevelCellIndex from)
    {
        ArgumentNullException.ThrowIfNull(filled);
        Check(low, high);
        var shut = Shut(filled);
        bool Open(int x, int y, int z) =>
            x >= low.X && x <= high.X && y >= low.Y && y <= high.Y && z >= low.Z && z <= high.Z && !shut.Contains((x, y, z));
        var seen = new List<LevelCellIndex>();
        if (!Open(from.X, from.Y, from.Z)) return seen;

        for (var x = low.X; x <= high.X; x++)
        for (var y = low.Y; y <= high.Y; y++)
        for (var z = low.Z; z <= high.Z; z++)
        {
            var to = new LevelCellIndex(x, y, z);
            if (to != from && Open(x, y, z) && Reaches(from, to, Open)) seen.Add(to);
        }

        return seen;
    }

    // Whether the line from one cell's middle to another's passes open cells alone. The line
    // crosses a side along an axis a distance of (2 m + 1) / (2 n) of the way, for the n cells it
    // goes along it and m from 0 below n, so the next side along each axis is held as a fraction of
    // whole numbers and the least is found by crossing them over, without a rounding to differ by
    // the direction walked.
    private static bool Reaches(LevelCellIndex from, LevelCellIndex to, Func<int, int, int, bool> open)
    {
        Span<long> steps = [Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y), Math.Abs(to.Z - from.Z)];
        Span<int> way = [Math.Sign(to.X - from.X), Math.Sign(to.Y - from.Y), Math.Sign(to.Z - from.Z)];
        Span<int> at = [from.X, from.Y, from.Z];
        Span<long> crossed = [0, 0, 0];
        Span<int> tied = [0, 0, 0];
        while (true)
        {
            var next = -1;
            for (var axis = 0; axis < 3; axis++)
            {
                if (crossed[axis] == steps[axis]) continue;
                // (2 c + 1) / steps below the best's (2 b + 1) / its steps.
                if (next < 0 || (2 * crossed[axis] + 1) * steps[next] < (2 * crossed[next] + 1) * steps[axis]) next = axis;
            }

            if (next < 0) return true;
            var (number, of) = (2 * crossed[next] + 1, steps[next]);
            var count = 0;
            for (var axis = 0; axis < 3; axis++)
                if (crossed[axis] < steps[axis] && (2 * crossed[axis] + 1) * of == number * steps[axis]) tied[count++] = axis;

            // Every cell that shares the edge or corner crossed is touched, the one stepped into
            // and each one between, so a seam of filled cells is no way through.
            for (var mask = 1; mask < 1 << count; mask++)
            {
                var (x, y, z) = (at[0], at[1], at[2]);
                for (var bit = 0; bit < count; bit++)
                {
                    if ((mask >> bit & 1) == 0) continue;
                    if (tied[bit] == 0) x += way[0];
                    else if (tied[bit] == 1) y += way[1];
                    else z += way[2];
                }

                if (!open(x, y, z)) return false;
            }

            for (var bit = 0; bit < count; bit++)
            {
                at[tied[bit]] += way[tied[bit]];
                crossed[tied[bit]]++;
            }
        }
    }

    private static HashSet<(int, int, int)> Shut(IEnumerable<LevelCell> filled)
    {
        var shut = new HashSet<(int, int, int)>();
        foreach (var cell in filled) shut.Add((cell.X, cell.Y, cell.Z));
        return shut;
    }

    private static void Check(LevelCellIndex low, LevelCellIndex high)
    {
        if (high.X < low.X || high.Y < low.Y || high.Z < low.Z)
            throw new ArgumentException($"The corners {low} and {high} leave no cell, the second being below the first along an axis.", nameof(high));
    }
}

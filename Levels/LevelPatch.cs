namespace Levels;

/// <summary>
/// A quadratic Bezier patch of a level file, a curved surface made of a grid of control points and
/// one material, the smallest curved surface the format holds, as an arch, a pipe or the edge of a
/// slope is made.
/// </summary>
/// <remarks>
/// <para>
/// The grid is <see cref="Width"/> points across and <see cref="Height"/> down, each an odd number
/// of at least three, and it holds one 3 by 3 patch for each two columns and two rows, the last
/// point of one the first of the next, so a long pipe is one patch of many points. The surface
/// passes through the corner point of each such part and is pulled toward the points between, as
/// a Bezier curve is. Its sides are <see cref="LevelGeometry.Tessellate"/> to a mesh at a level of
/// detail the host asks for.
/// </para>
/// <para>
/// The front of the surface is the way the grid's column direction crossed with its row direction
/// points to, the file's right-handed axes. The file does not say it, so it is this module's own
/// rule, and a patch seen from its back is a patch wound the other way.
/// </para>
/// </remarks>
public sealed class LevelPatch
{
    private readonly LevelPatchPoint[] _points;

    /// <summary>
    /// A patch of a material, from a grid of control points given column by column.
    /// </summary>
    /// <param name="material">The material, one word of map text as a face's is.</param>
    /// <param name="width">How many columns the grid has, odd and at least three.</param>
    /// <param name="height">How many rows it has, odd and at least three.</param>
    /// <param name="points">The control points, the rows of the first column from first to last,
    /// then the second column's, as the file lists them, <paramref name="width"/> times
    /// <paramref name="height"/> of them.</param>
    /// <exception cref="ArgumentException">A size is not odd and at least three, or the points are
    /// not as many as the grid holds.</exception>
    public LevelPatch(string material, int width, int height, IEnumerable<LevelPatchPoint> points)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentNullException.ThrowIfNull(points);
        if (!Sized(width) || !Sized(height))
            throw new ArgumentException($"A patch's grid is {width} by {height}, where each side is an odd number of at least three.");
        _points = [.. points];
        if (_points.Length != width * height)
            throw new ArgumentException($"A patch's grid of {width} by {height} holds {width * height} points, where {_points.Length} are given.", nameof(points));
        (Material, Width, Height) = (material, width, height);
    }

    internal static bool Sized(int side) => side >= 3 && side % 2 == 1;

    /// <summary>The material, which <see cref="LevelTools"/> reads as it does a face's.</summary>
    public string Material { get; set; }

    /// <summary>How many columns the grid has.</summary>
    public int Width { get; }

    /// <summary>How many rows the grid has.</summary>
    public int Height { get; }

    /// <summary>The control points as the file lists them, column by column.</summary>
    public IReadOnlyList<LevelPatchPoint> Points => _points;

    /// <summary>One control point of the grid.</summary>
    /// <param name="column">Its column, from zero to one below <see cref="Width"/>.</param>
    /// <param name="row">Its row, from zero to one below <see cref="Height"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The column or the row is outside the
    /// grid.</exception>
    public LevelPatchPoint this[int column, int row]
    {
        get => _points[At(column, row)];
        set => _points[At(column, row)] = value;
    }

    private int At(int column, int row)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, Width);
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, Height);
        return column * Height + row;
    }
}

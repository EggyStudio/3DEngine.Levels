using System.Numerics;

namespace Levels;

public static partial class LevelGeometry
{
    /// <summary>
    /// How many steps each of a patch's 3 by 3 parts is cut into along each side when the host
    /// names no level of detail.
    /// </summary>
    public const int DefaultPatchDetail = 8;

    /// <summary>The most steps a part of a patch is cut into along a side.</summary>
    public const int MaxPatchDetail = 64;

    /// <summary>
    /// A patch as triangles, its surface sampled on a grid of the detail asked for, in meters with
    /// Y up about a place, the texture coordinates and the normals as the surface gives them.
    /// </summary>
    /// <param name="patch">The patch.</param>
    /// <param name="unitsPerMeter">How many of the file's units make a meter,
    /// <see cref="Level.UnitsPerMeter"/>.</param>
    /// <param name="origin">The place in meters the corners are given about.</param>
    /// <param name="detail">How many steps each 3 by 3 part of the grid is cut into along each
    /// side, from one to <see cref="MaxPatchDetail"/>.</param>
    /// <returns>The mesh, of the patch's own material, the same wherever the patch is cut
    /// at.</returns>
    /// <remarks>
    /// <para>
    /// A part is sampled at its steps and the vertices where two parts meet are one vertex, so the
    /// mesh has no crack along them. A vertex's normal is the cross of the way the surface runs
    /// along the columns and along the rows there, taken between the vertex before and the vertex
    /// after, so a seam between two parts is shaded as one surface and the normal at the top of
    /// an arch is straight up however the quads are cut into triangles. A point the surface is
    /// pinched to, the tip of a cone, has no such cross and takes the sum of the normals of the
    /// triangles that are left around it. A triangle with no area is left out.
    /// </para>
    /// <para>
    /// The triangles run counter-clockwise seen from the patch's front, <see cref="LevelPatch"/>
    /// names which side that is. The texture coordinates are the patch's own, taken through the
    /// same Bezier weights as the positions and left as picture repeats, for no picture's size
    /// enters them.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The detail is below one or above
    /// <see cref="MaxPatchDetail"/>, or the units a meter is not above zero.</exception>
    public static LevelMesh Tessellate(LevelPatch patch, double unitsPerMeter, Vector3 origin, int detail = DefaultPatchDetail)
    {
        ArgumentNullException.ThrowIfNull(patch);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitsPerMeter);
        ArgumentOutOfRangeException.ThrowIfLessThan(detail, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(detail, MaxPatchDetail);

        var (columns, rows) = ((patch.Width - 1) / 2 * detail + 1, (patch.Height - 1) / 2 * detail + 1);
        var positions = new Vector3[columns * rows];
        var uvs = new Vector2[columns * rows];
        for (var column = 0; column < columns; column++)
        for (var row = 0; row < rows; row++)
        {
            var (x, y, z, u, v) = Sample(patch, column, row, detail);
            positions[column * rows + row] = new LevelPoint(x, y, z).Meters(unitsPerMeter) - origin;
            uvs[column * rows + row] = new Vector2((float)u, (float)v);
        }

        var indices = new List<uint>((columns - 1) * (rows - 1) * 6);
        var sums = new Vector3[positions.Length];
        for (var column = 0; column + 1 < columns; column++)
        for (var row = 0; row + 1 < rows; row++)
        {
            // The quad's corners, the one along the columns and the one along the rows from the
            // first, and two triangles that are counter-clockwise from the front.
            var a = (uint)(column * rows + row);
            var (b, c, d) = (a + (uint)rows, a + (uint)rows + 1, a + 1);
            foreach (var (one, two, three) in new[] { (a, b, c), (a, c, d) })
            {
                var cross = Vector3.Cross(positions[two] - positions[one], positions[three] - positions[one]);
                if (cross == Vector3.Zero) continue;
                indices.Add(one);
                indices.Add(two);
                indices.Add(three);
                sums[one] += cross;
                sums[two] += cross;
                sums[three] += cross;
            }
        }

        var normals = new Vector3[positions.Length];
        for (var column = 0; column < columns; column++)
        for (var row = 0; row < rows; row++)
        {
            // Differences between the neighbors either side, one-sided at the grid's edge.
            var along = positions[Math.Min(column + 1, columns - 1) * rows + row] - positions[Math.Max(column - 1, 0) * rows + row];
            var down = positions[column * rows + Math.Min(row + 1, rows - 1)] - positions[column * rows + Math.Max(row - 1, 0)];
            var normal = Vector3.Cross(along, down);
            var i = column * rows + row;
            if (normal.LengthSquared() < 1e-12f) normal = sums[i];
            normals[i] = normal == Vector3.Zero ? Vector3.UnitY : Vector3.Normalize(normal);
        }

        return new LevelMesh(patch.Material, positions, normals, uvs, [.. indices]);
    }

    // The surface at a vertex of the sampled grid, the point's x, y, z and its texture u and v, in
    // the part that vertex stands in, the last part for the grid's last line.
    private static (double X, double Y, double Z, double U, double V) Sample(LevelPatch patch, int column, int row, int detail)
    {
        var (parts, rowParts) = ((patch.Width - 1) / 2, (patch.Height - 1) / 2);
        var (partColumn, partRow) = (Math.Min(column / detail, parts - 1), Math.Min(row / detail, rowParts - 1));
        var (s, t) = ((column - partColumn * detail) / (double)detail, (row - partRow * detail) / (double)detail);
        var (weightS, weightT) = (Weights(s), Weights(t));
        double x = 0, y = 0, z = 0, u = 0, v = 0;
        for (var i = 0; i < 3; i++)
        for (var j = 0; j < 3; j++)
        {
            var weight = weightS[i] * weightT[j];
            var point = patch[partColumn * 2 + i, partRow * 2 + j];
            x += weight * point.Position.X;
            y += weight * point.Position.Y;
            z += weight * point.Position.Z;
            u += weight * point.U;
            v += weight * point.V;
        }

        return (x, y, z, u, v);
    }

    // A quadratic Bezier curve's three weights at a step along it.
    private static double[] Weights(double t) => [(1 - t) * (1 - t), 2 * t * (1 - t), t * t];

    // The cells a patch's tessellated triangles touch, each with the patch's material, for a patch
    // is a surface that stops sight where a brush stops it.
    private static IEnumerable<LevelCell> PatchCells(LevelPatch patch, double cellMeters, double unitsPerMeter, int detail)
    {
        var mesh = Tessellate(patch, unitsPerMeter, Vector3.Zero, detail);
        var touched = new HashSet<(int, int, int)>();
        var half = (float)(cellMeters / 2);
        for (var i = 0; i + 2 < mesh.Indices.Length; i += 3)
        {
            var (a, b, c) = (mesh.Positions[mesh.Indices[i]], mesh.Positions[mesh.Indices[i + 1]], mesh.Positions[mesh.Indices[i + 2]]);
            var (from, to) = (Index(Vector3.Min(a, Vector3.Min(b, c)), cellMeters, Math.Floor), Index(Vector3.Max(a, Vector3.Max(b, c)), cellMeters, Math.Floor));
            for (var x = from.X; x <= to.X; x++)
            for (var y = from.Y; y <= to.Y; y++)
            for (var z = from.Z; z <= to.Z; z++)
            {
                var middle = new Vector3((float)((x + 0.5) * cellMeters), (float)((y + 0.5) * cellMeters), (float)((z + 0.5) * cellMeters));
                if (Touches(a - middle, b - middle, c - middle, half)) touched.Add((x, y, z));
            }
        }

        return touched.Order().Select(cell => new LevelCell(cell.Item1, cell.Item2, cell.Item3, patch.Material));
    }

    // Whether a triangle, its corners given from a box's middle, touches the box of the half size
    // about it, by the separating axes of a triangle and a box, a touch counting.
    private static bool Touches(Vector3 a, Vector3 b, Vector3 c, float half)
    {
        if (Math.Min(a.X, Math.Min(b.X, c.X)) > half || Math.Max(a.X, Math.Max(b.X, c.X)) < -half) return false;
        if (Math.Min(a.Y, Math.Min(b.Y, c.Y)) > half || Math.Max(a.Y, Math.Max(b.Y, c.Y)) < -half) return false;
        if (Math.Min(a.Z, Math.Min(b.Z, c.Z)) > half || Math.Max(a.Z, Math.Max(b.Z, c.Z)) < -half) return false;

        Vector3[] edges = [b - a, c - b, a - c];
        var normal = Vector3.Cross(edges[0], edges[1]);
        if (Math.Abs(Vector3.Dot(normal, a)) > half * (Math.Abs(normal.X) + Math.Abs(normal.Y) + Math.Abs(normal.Z))) return false;

        foreach (var edge in edges)
        foreach (var unit in new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ })
        {
            var axis = Vector3.Cross(unit, edge);
            var (p, q, r) = (Vector3.Dot(axis, a), Vector3.Dot(axis, b), Vector3.Dot(axis, c));
            var reach = half * (Math.Abs(axis.X) + Math.Abs(axis.Y) + Math.Abs(axis.Z));
            if (Math.Min(p, Math.Min(q, r)) > reach || Math.Max(p, Math.Max(q, r)) < -reach) return false;
        }

        return true;
    }
}

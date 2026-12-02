namespace Levels;

/// <summary>
/// The face two open cells share, through which a reader passes from one to the other, as
/// <see cref="LevelGeometry.Portals"/> lists it.
/// </summary>
/// <param name="From">The cell of the lesser index along the axis the two differ on.</param>
/// <param name="To">The cell one more along that axis.</param>
public readonly record struct LevelPortal(LevelCellIndex From, LevelCellIndex To);

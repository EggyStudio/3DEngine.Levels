namespace Levels;

/// <summary>
/// The place of a cell in a grid in meters with Y up, by its index along each axis from the
/// level's origin, as <see cref="LevelCell"/> has it without the material.
/// </summary>
/// <param name="X">Its index along X.</param>
/// <param name="Y">Its index up.</param>
/// <param name="Z">Its index along Z.</param>
public readonly record struct LevelCellIndex(int X, int Y, int Z);

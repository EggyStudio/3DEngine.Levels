namespace Levels;

/// <summary>
/// A control point of a Bezier patch, where it stands in the file's units with Z up and where it
/// falls on the patch's material.
/// </summary>
/// <param name="Position">The point, in the file's units.</param>
/// <param name="U">Along the picture, in repeats of it.</param>
/// <param name="V">Down the picture, in repeats of it.</param>
/// <remarks>
/// A patch's texture coordinates belong to its points and not to planes, as a face's do, so they
/// are given in repeats of the picture and no size of it is read, and the surface between the
/// points takes the coordinates the same curve gives it (<see cref="LevelPatch"/>).
/// </remarks>
public readonly record struct LevelPatchPoint(LevelPoint Position, double U, double V);

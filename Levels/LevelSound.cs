namespace Levels;

/// <summary>
/// A volume of the level that carries a room or an ambience, as <see cref="LevelEntity.Sound"/>
/// reads it from a <c>sound_volume</c>'s keys.
/// </summary>
/// <param name="Name">The volume's own name, its <c>targetname</c>, by which the Acoustics module
/// reads it and the host binds it, or an empty string where it has none.</param>
/// <param name="Room">The name of the acoustic room a listener inside it hears the level through,
/// or nothing where it names none.</param>
/// <param name="Ambience">The name of the ambience that plays while a listener is inside it, or
/// nothing where it names none.</param>
/// <remarks>
/// <para>
/// The values are plain, so the module knows no room and no ambience. The host resolves the names,
/// as the engine resolves a tree's species, and binds them to the volume's name for the Acoustics
/// module to read.
/// </para>
/// <para>
/// The volume's shape is the brushes of its entity, which <see cref="LevelGeometry.Volume"/> and
/// <see cref="LevelGeometry.InsideVolume"/> hold a point against, so the host asks which volume a
/// listener stands in as it asks it of a trigger.
/// </para>
/// </remarks>
public readonly record struct LevelSound(string Name, string? Room, string? Ambience)
{
    /// <summary>The class of a volume carrying a room or an ambience.</summary>
    public const string Class = "sound_volume";
}

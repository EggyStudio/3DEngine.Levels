using System.Numerics;

namespace Levels;

/// <summary>What a spawn point is for.</summary>
public enum LevelSpawnKind
{
    /// <summary>A place a player starts at.</summary>
    Player,

    /// <summary>A place an item appears at.</summary>
    Item,
}

/// <summary>
/// A place something is put into the level at and the way it faces there, as
/// <see cref="LevelEntity.Spawn"/> reads it from an <c>info_spawn</c> or an
/// <c>info_player_start</c>.
/// </summary>
/// <param name="Kind">Whether a player or an item is put there.</param>
/// <param name="Item">The item's name as the level writes it, or nothing for a player and for an
/// item that names none.</param>
/// <param name="Position">Where it stands, in meters with Y up.</param>
/// <param name="Facing">The unit vector it faces along, in meters' axes with Y up, where the arrow
/// TrenchBroom draws for the entity points.</param>
/// <remarks>
/// The values are plain, so the module knows no item. The engine's game resolves the name, and
/// says what an item of no name or of a name it has none for becomes, as it does for a tree's
/// species. A level holds as many spawn points as it likes, and which one a player takes is the
/// game's to say.
/// </remarks>
public readonly record struct LevelSpawn(LevelSpawnKind Kind, string? Item, Vector3 Position, Vector3 Facing)
{
    /// <summary>The class of a spawn point for a player or an item.</summary>
    public const string Class = "info_spawn";

    /// <summary>The class of the player's start, which is a spawn point of a player.</summary>
    public const string StartClass = "info_player_start";

    /// <summary>The words <c>kind</c> takes, for a player's spawn point and an item's.</summary>
    public const string PlayerKind = "player", ItemKind = "item";
}

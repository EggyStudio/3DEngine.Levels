using System.Numerics;

namespace Levels;

public sealed partial class LevelEntity
{
    /// <summary>
    /// The spawn point the entity is, read from its keys, or nothing where its class is neither
    /// <c>info_spawn</c> nor <c>info_player_start</c>.
    /// </summary>
    /// <param name="unitsPerMeter">How many of the file's units make a meter,
    /// <see cref="Level.UnitsPerMeter"/>.</param>
    /// <remarks>
    /// <para>
    /// An <c>info_player_start</c> is a spawn point of a player and reads no more than its
    /// <c>angle</c>. An <c>info_spawn</c> reads <c>kind</c>, <c>player</c> where it is missing or
    /// empty and <c>item</c> for an item's, and <c>item</c>, the name of what appears, which is
    /// read for an item and left unread for a player.
    /// </para>
    /// <para>
    /// It stands where <see cref="Placement"/> says and faces where its arrow points, the way
    /// <see cref="Light"/> reads a spot's, minus Z turned by the entity's angles.
    /// </para>
    /// </remarks>
    /// <exception cref="FormatException">The <c>kind</c> is neither <c>player</c> nor
    /// <c>item</c>, or the origin or the angle is not the numbers it is read as.</exception>
    public LevelSpawn? Spawn(double unitsPerMeter)
    {
        if (ClassName is not (LevelSpawn.Class or LevelSpawn.StartClass)) return null;

        var item = false;
        if (ClassName == LevelSpawn.Class && this["kind"] is { Length: > 0 } kind)
        {
            item = kind switch
            {
                LevelSpawn.PlayerKind => false,
                LevelSpawn.ItemKind => true,
                _ => throw Refused("kind", kind, "player or item"),
            };
        }

        var placed = Placement(unitsPerMeter);
        var facing = Vector3.Normalize(Vector3.Transform(-Vector3.UnitZ, placed.Rotation));
        var name = item && this["item"] is { Length: > 0 } named ? named : null;
        return new LevelSpawn(item ? LevelSpawnKind.Item : LevelSpawnKind.Player, name, placed.Position, facing);
    }

    /// <summary>
    /// The room and the ambience a <c>sound_volume</c> carries, read from its keys, or nothing
    /// where its class is not <c>sound_volume</c>.
    /// </summary>
    /// <remarks>
    /// The keys are Levels.fgd's, <c>room</c>, the name of an acoustic room, and <c>ambience</c>,
    /// the name of an ambience, each nothing where it is missing or empty. A volume may carry
    /// either or both. <see cref="Level.Check"/> names a volume that carries neither or has no
    /// brush to hold a point.
    /// </remarks>
    public LevelSound? Sound()
    {
        if (ClassName != LevelSound.Class) return null;
        return new LevelSound(
            TargetName,
            this["room"] is { Length: > 0 } room ? room : null,
            this["ambience"] is { Length: > 0 } ambience ? ambience : null);
    }
}

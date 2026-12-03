using System.Numerics;
using System.Text.RegularExpressions;
using Xunit;

namespace Levels.Tests;

/// <summary>
/// The classes Levels.fgd gives TrenchBroom held to the module's readers, each class with the keys
/// they read and the defaults they take, so a level drawn in the editor reads as it was drawn.
/// </summary>
public sealed partial class FgdTests
{
    private const float Close = 1e-5f;

    // The keys each class's reader reads, besides classname and origin, which every entity has.
    private static readonly Dictionary<string, string[]> Read = new()
    {
        ["worldspawn"] = [Level.UnitsPerMeterKey, "_sky", "_ambient", "_ambient_lux"],
        ["info_player_start"] = ["targetname", "angle"],
        [LevelSpawn.Class] = ["targetname", "kind", "item", "angle"],
        [LevelLight.PointClass] = ["targetname", "_color", "intensity", "range", "style", "pattern"],
        [LevelLight.SpotClass] = ["targetname", "angles", "_color", "intensity", "range", "_inner_cone", "_cone", "style", "pattern"],
        [LevelLight.DirectionalClass] = ["targetname", "angles", "_color", "intensity", "style", "pattern"],
        [LevelTree.Class] = ["targetname", "species", "seed"],
        ["func_door"] = ["targetname", "angle", "lip", "speed", "wait", "OnOpen", "OnClose"],
        ["func_button"] = ["targetname", "angle", "lip", "speed", "wait", "OnPressed"],
        ["func_rotating"] = ["targetname", "speed", "spawnflags"],
        ["trigger_once"] = ["targetname", "OnTrigger"],
        [LevelSound.Class] = ["targetname", "room", "ambience"],
    };

    // The keys every entity has, which no class declares, or the editor's own.
    private static readonly string[] Everywhere = ["classname", "origin"];

    // A key the library reads where a literal names it, in the call of an accessor of an entity.
    [GeneratedRegex(@"(?:\b(?:Point|Number|WholeNumber|AtLeastZero|All|Try)\(|this\[)""(?<key>\w+)""")]
    private static partial Regex ReadPattern();

    [GeneratedRegex(@"@(?<kind>\w+)Class(?<head>[^=]*)=\s*(?<name>\w+)\s*:[^\[]*\[(?<keys>[^\]]*)\]")]
    private static partial Regex ClassPattern();

    [GeneratedRegex(@"\bbase\((?<bases>[^)]*)\)")]
    private static partial Regex BasePattern();

    [GeneratedRegex(@"^\s*(?<key>\w+)\(\w+\)\s*:\s*""[^""]*""\s*:\s*(?:""(?<text>[^""]*)""|(?<number>[^\s:]+))?\s*:", RegexOptions.Multiline)]
    private static partial Regex KeyPattern();

    private static string Root()
    {
        var at = new DirectoryInfo(AppContext.BaseDirectory);
        while (at is not null && !File.Exists(Path.Combine(at.FullName, "Levels.slnx"))) at = at.Parent;
        return at!.FullName;
    }

    // The classes an entity is made of, the keys of each base class it names ahead of its own, so
    // a key a base declares is read as the class's. A base class is no class of a level and is
    // left out.
    private static Dictionary<string, Dictionary<string, string>> Classes()
    {
        var fgd = File.ReadAllText(Path.Combine(Root(), "TrenchBroom", "Levels.fgd"));
        var declared = ClassPattern().Matches(fgd).ToDictionary(
            match => match.Groups["name"].Value,
            match => (Base: match.Groups["kind"].Value == "Base", Match: match));

        Dictionary<string, string> KeysOf(string name)
        {
            var match = declared[name].Match;
            var keys = new Dictionary<string, string>();
            foreach (Match bases in BasePattern().Matches(match.Groups["head"].Value))
                foreach (var parent in bases.Groups["bases"].Value.Split(',', StringSplitOptions.TrimEntries))
                    foreach (var (key, value) in KeysOf(parent)) keys[key] = value;
            foreach (Match key in KeyPattern().Matches(match.Groups["keys"].Value))
                keys[key.Groups["key"].Value] = key.Groups["text"].Success ? key.Groups["text"].Value : key.Groups["number"].Value;
            return keys;
        }

        return declared.Where(pair => !pair.Value.Base).ToDictionary(pair => pair.Key, pair => KeysOf(pair.Key));
    }

    [Fact]
    public void EveryKeyAnAccessorReadsIsDeclaredByAClass()
    {
        var read = new SortedSet<string>();
        foreach (var file in Directory.GetFiles(Path.Combine(Root(), "Levels"), "*.cs"))
            foreach (var line in File.ReadLines(file).Where(line => !line.TrimStart().StartsWith("//")))
                foreach (Match match in ReadPattern().Matches(line)) read.Add(match.Groups["key"].Value);
        read.Add(Level.UnitsPerMeterKey);

        var declared = Classes().Values.SelectMany(keys => keys.Keys).ToHashSet();
        var missing = read.Where(key => !declared.Contains(key) && !Everywhere.Contains(key)).ToList();

        Assert.True(missing.Count == 0, $"The library reads {string.Join(", ", missing)}, which no class of Levels.fgd declares.");
    }

    [Fact]
    public void TheFgdNamesTheClassesTheModuleReadsWithTheKeysItReads()
    {
        var classes = Classes();

        Assert.Equal(Read.Keys.Order(), classes.Keys.Order());
        foreach (var (name, keys) in Read)
            Assert.True(keys.Order().SequenceEqual(classes[name].Keys.Order()),
                $"{name} reads {string.Join(", ", keys)} and the fgd gives {string.Join(", ", classes[name].Keys)}");
    }

    public static TheoryData<string> ClassNames() => [.. Read.Keys];

    [Theory]
    [MemberData(nameof(ClassNames))]
    public void AnEntityOfNoKeysReadsAsOneOfTheDefaultsTheFgdShows(string name)
    {
        var bare = new LevelEntity();
        bare["classname"] = name;
        var given = new LevelEntity();
        given["classname"] = name;
        foreach (var (key, value) in Classes()[name]) given[key] = value;

        Assert.Equal(Units(bare), Units(given));
        Near(bare.Placement(32), given.Placement(32));
        Assert.Equal(bare.Tree(), given.Tree());
        Assert.Equal(bare.Spawn(32), given.Spawn(32));
        Assert.Equal(bare.Sound(), given.Sound());
        foreach (var entity in new[] { bare, given })
            entity.Brushes.Add(LevelBrush.Box(new LevelPoint(0, 0, 0), new LevelPoint(64, 8, 96), "door"));
        Assert.Equal(bare.Travel(32), given.Travel(32));
        Assert.Equal(bare.Spin(32), given.Spin(32));
        Assert.Equal(bare.Timing(32), given.Timing(32));
        if (bare.Ambient() is { } ambient)
        {
            var other = given.Ambient()!.Value;
            Assert.Equal((ambient.Sky, ambient.Lux), (other.Sky, other.Lux));
            Assert.True(Vector3.Distance(ambient.Color, other.Color) < Close);
        }
        if (bare.Light(32) is { } light)
        {
            var other = given.Light(32)!;
            Assert.Equal(light with { Color = default }, other with { Color = default });
            Assert.True(Vector3.Distance(light.Color, other.Color) < Close, $"{light.Color} and {other.Color}");
        }
        else
        {
            Assert.Null(given.Light(32));
        }
    }

    private static double Units(LevelEntity entity)
    {
        var level = new Level();
        level.Entities.Add(entity);
        return level.UnitsPerMeter;
    }

    private static void Near(LevelPlacement expected, LevelPlacement actual)
    {
        Assert.True(Vector3.Distance(expected.Position, actual.Position) < Close);
        Assert.True(Math.Abs(Quaternion.Dot(expected.Rotation, actual.Rotation)) > 1 - Close,
            $"{actual.Rotation} where {expected.Rotation} is meant");
    }

    // The reader each class is read by, for the table TrenchBroom's README holds.
    private static readonly Dictionary<string, string> ReadBy = new()
    {
        ["worldspawn"] = "`Level.UnitsPerMeter`, `LevelEntity.Ambient`",
        ["info_player_start"] = "`LevelEntity.Placement`, `LevelEntity.Spawn`",
        [LevelSpawn.Class] = "`LevelEntity.Spawn`",
        [LevelLight.PointClass] = "`LevelEntity.Light`",
        [LevelLight.SpotClass] = "`LevelEntity.Light`",
        [LevelLight.DirectionalClass] = "`LevelEntity.Light`",
        [LevelTree.Class] = "`LevelEntity.Tree`",
        ["func_door"] = "`LevelEntity.Travel`, `LevelEntity.Timing`, `LevelEntity.Outputs`",
        ["func_button"] = "`LevelEntity.Travel`, `LevelEntity.Timing`, `LevelEntity.Outputs`",
        ["func_rotating"] = "`LevelEntity.Spin`",
        ["trigger_once"] = "`LevelGeometry.Volume`, `LevelEntity.Outputs`",
        [LevelSound.Class] = "`LevelEntity.Sound`, `LevelGeometry.Volume`",
    };

    private const string TableMark = "<!-- written by FgdTests from Levels.fgd -->";

    [Fact]
    public void TrenchBroomsReadmeTablesTheClassesAsTheFgdGivesThem()
    {
        var path = Path.Combine(Root(), "TrenchBroom", "README.md");
        var lines = new List<string> { TableMark, "", "| Class | Keys, with their defaults | Read by |", "|---|---|---|" };
        foreach (var (name, keys) in Classes())
        {
            var listed = string.Join(", ", keys.Select(pair => pair.Value.Length > 0 ? $"`{pair.Key}` {pair.Value}" : $"`{pair.Key}`"));
            lines.Add($"| `{name}` | {listed} | {ReadBy[name]} |");
        }

        var table = string.Join("\n", lines);
        var readme = File.ReadAllText(path).ReplaceLineEndings("\n");
        var start = readme.IndexOf(TableMark, StringComparison.Ordinal);
        var end = start < 0 ? -1 : readme.IndexOf("\n\n", readme.IndexOf("|---|", start, StringComparison.Ordinal), StringComparison.Ordinal);
        var held = start < 0 ? "" : readme[start..(end < 0 ? readme.TrimEnd('\n').Length : end)];
        if (Environment.GetEnvironmentVariable("LEVELS_TABLE_WRITE") == "1" && held != table)
        {
            readme = start < 0 ? readme.TrimEnd('\n') + "\n\n" + table + "\n" : readme.Replace(held, table);
            File.WriteAllText(path, readme);
            held = table;
        }

        Assert.True(held == table, "TrenchBroom/README.md's table of classes is not what Levels.fgd gives. Run the tests with LEVELS_TABLE_WRITE=1 to write it again.");
    }
}

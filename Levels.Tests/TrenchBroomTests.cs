using System.Text.Json;
using Xunit;

namespace Levels.Tests;

/// <summary>
/// TrenchBroom's game config and the base entity classes, held to the format the module reads, so
/// a level TrenchBroom saves with them is one the module reads at the scale it was drawn at.
/// </summary>
public sealed class TrenchBroomTests
{
    // The Valve game's folder, the TrenchBroom folder itself, and the Quake 3 game's, the folder
    // inside it, each holding a game config and the fgd the config names.
    public static TheoryData<string, string> Games => new()
    {
        { "", Level.ValveFormat },
        { "Quake3", Level.Quake3ValveFormat },
    };

    private static string Folder
    {
        get
        {
            // The repository's root is the folder above the tests that holds the solution.
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at is not null && !File.Exists(Path.Combine(at.FullName, "Levels.slnx"))) at = at.Parent;
            return Path.Combine(at?.FullName ?? throw new DirectoryNotFoundException("No Levels.slnx above the tests."), "TrenchBroom");
        }
    }

    [Theory]
    [MemberData(nameof(Games))]
    public void TheGameConfigSavesItsFormatAndANewFaceAtTheScaleAMeterSpans(string game, string format)
    {
        using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder, game, "GameConfig.cfg")));
        var root = config.RootElement;
        Assert.Equal([format], root.GetProperty("fileformats").EnumerateArray().Select(format => format.GetProperty("format").GetString()));
        Assert.Equal(["Levels.fgd"], root.GetProperty("entities").GetProperty("definitions").EnumerateArray().Select(file => file.GetString()));

        // A sixteenth, so a picture of 512 texels spans the default units a meter.
        var scale = root.GetProperty("faceattribs").GetProperty("defaults").GetProperty("scale").EnumerateArray().Select(value => value.GetDouble()).ToArray();
        Assert.Equal([1.0 / 16, 1.0 / 16], scale);
        Assert.Equal(Level.DefaultUnitsPerMeter, 512 * scale[0]);
    }

    [Fact]
    public void TheQuake3GameHoldsTheSameClassesTheValveGameDoes()
    {
        // A game's folder holds its own copy of the fgd, since TrenchBroom reads a definition only
        // from the game's folder, so the copies are held equal here.
        Assert.Equal(
            File.ReadAllText(Path.Combine(Folder, "Levels.fgd")).ReplaceLineEndings("\n"),
            File.ReadAllText(Path.Combine(Folder, "Quake3", "Levels.fgd")).ReplaceLineEndings("\n"));
    }

    [Fact]
    public void TheTwoGamesDifferOnlyInTheirNameAndTheirFormat()
    {
        static string Text(string game, string name, string format) =>
            File.ReadAllText(Path.Combine(Folder, game, "GameConfig.cfg")).Replace(name, "NAME").Replace(format, "FORMAT").ReplaceLineEndings("\n");
        Assert.Equal(Text("", "\"Levels\"", "Valve"), Text("Quake3", "\"Levels (Quake 3)\"", "Quake3 (Valve)"));
    }

    [Fact]
    public void TheBaseClassesAreTheWorldWithItsUnitsAMeterAndThePlayersStart()
    {
        var fgd = File.ReadAllText(Path.Combine(Folder, "Levels.fgd"));
        Assert.Contains("@SolidClass = worldspawn", fgd);
        Assert.Contains($"{Level.UnitsPerMeterKey}(float)", fgd);
        Assert.Contains($": {Level.DefaultUnitsPerMeter.ToString(System.Globalization.CultureInfo.InvariantCulture)} :", fgd);
        Assert.Contains("= info_player_start", fgd);
    }

    // The tool materials the module treats as tools, each a public constant of LevelTools.
    private static string[] Tools() => [.. typeof(LevelTools).GetFields()
        .Where(field => field.IsLiteral && field.FieldType == typeof(string))
        .Select(field => (string)field.GetRawConstantValue()!)
        .Order()];

    [Theory]
    [InlineData("")]
    [InlineData("Quake3")]
    public void EveryToolMaterialIsAFaceTagThatTheEditorCanShowOrHide(string game)
    {
        using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder, game, "GameConfig.cfg")));
        var tags = config.RootElement.GetProperty("tags").GetProperty("brushface").EnumerateArray().ToList();

        // Version 9 names the match a material, and a pattern with a slash is matched whole.
        Assert.All(tags, tag => Assert.Equal("material", tag.GetProperty("match").GetString()));
        Assert.Equal(Tools(), tags.Select(tag => tag.GetProperty("pattern").GetString()!).Order());
        Assert.All(tags, tag => Assert.Equal(["transparent"], tag.GetProperty("attribs").EnumerateArray().Select(a => a.GetString())));

        // A tag's name is its material's last segment with a capital, as the editor lists it.
        Assert.All(tags, tag => Assert.Equal(
            string.Concat(char.ToUpperInvariant(tag.GetProperty("pattern").GetString()![6]), tag.GetProperty("pattern").GetString()![7..]),
            tag.GetProperty("name").GetString()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Quake3")]
    public void EveryTriggerClassOfTheFgdIsHeldByTheBrushTag(string game)
    {
        using var config = JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder, game, "GameConfig.cfg")));
        var tag = Assert.Single(config.RootElement.GetProperty("tags").GetProperty("brush").EnumerateArray());
        Assert.Equal("classname", tag.GetProperty("match").GetString());

        var pattern = new System.Text.RegularExpressions.Regex(
            "^" + System.Text.RegularExpressions.Regex.Escape(tag.GetProperty("pattern").GetString()!).Replace("\\*", ".*").Replace("\\?", ".") + "$");
        var fgd = File.ReadAllText(Path.Combine(Folder, game, "Levels.fgd"));
        var classes = System.Text.RegularExpressions.Regex.Matches(fgd, @"@SolidClass[^=]*=\s*(\w+)").Select(match => match.Groups[1].Value);
        var triggers = classes.Where(name => name.StartsWith("trigger", StringComparison.Ordinal)).ToList();

        Assert.NotEmpty(triggers);
        Assert.All(triggers, name => Assert.Matches(pattern, name));
        Assert.DoesNotMatch(pattern, "func_door");
    }
}

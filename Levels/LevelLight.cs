using System.Numerics;

namespace Levels;

/// <summary>The kind of a level's light, by its class.</summary>
public enum LevelLightKind
{
    /// <summary>A <c>light</c>, sending its light every way from its place.</summary>
    Point,

    /// <summary>A <c>light_spot</c>, sending its light in a cone about the way it faces.</summary>
    Spot,

    /// <summary>
    /// A <c>light_environment</c>, the sun, its light falling the way it faces across the whole
    /// level, its place read by no engine.
    /// </summary>
    Directional,
}

/// <summary>
/// A light of a level in physical units, as <see cref="LevelEntity.Light"/> reads it from a light
/// class's keys, for an engine to make a light of.
/// </summary>
/// <param name="Kind">The kind, by the entity's class.</param>
/// <param name="Position">The place, in meters with Y up.</param>
/// <param name="Direction">The way the light faces, a length of one, where the entity's arrow
/// points in TrenchBroom.</param>
/// <param name="Color">The color in linear sRGB, each channel from 0 to 1.</param>
/// <param name="Intensity">The strength, the lumens a point light sends over the whole sphere or a
/// spot over its outer cone, or the lux the sun gives a surface facing it.</param>
/// <param name="Range">How far in meters a point or a spot reaches, zero for the sun.</param>
/// <param name="InnerCone">A spot's full strength out to this angle in degrees from its
/// axis.</param>
/// <param name="OuterCone">A spot's light out to this angle in degrees from its axis, fading
/// from the inner one.</param>
/// <remarks>
/// <para>
/// A spot's lumens are those it sends over its outer cone, so a spot keeps its lumens as its cone
/// narrows and grows brighter along its axis. An engine whose spot takes the lumens of a point
/// light of the same candelas gives it the lumens times 2 over (1 minus the outer cone's cosine).
/// </para>
/// <para>
/// The sun's <see cref="DefaultLux"/> is a default alone. An engine whose level has a sky that
/// places the sun by its clock takes the sun's strength from there and may leave a
/// <c>light_environment</c>'s intensity unread.
/// </para>
/// </remarks>
public sealed record LevelLight(
    LevelLightKind Kind,
    Vector3 Position,
    Vector3 Direction,
    Vector3 Color,
    double Intensity,
    double Range,
    double InnerCone,
    double OuterCone)
{
    /// <summary>
    /// The letter pattern the light's brightness follows, ten letters a second and around again, or
    /// nothing for a steady light.
    /// </summary>
    /// <remarks>
    /// A level gives it by its <c>pattern</c> key, letters from a to z, or by its <c>style</c>, the
    /// number of one of <see cref="Presets"/>, the pattern first where it gives both, and a style
    /// of 0 or none is steady.
    /// </remarks>
    public string? Pattern { get; init; }

    /// <summary>
    /// The map format's twelve conventional patterns by their number, which a light's
    /// <c>style</c> names, 0 steady.
    /// </summary>
    public static IReadOnlyList<string> Presets { get; } =
    [
        // The twelve are the light styles Quake's world code sets, from its source.
        "m", "mmnmmommommnonmmonqnmmo", "abcdefghijklmnopqrstuvwxyzyxwvutsrqponmlkjihgfedcba",
        "mmmmmaaaaammmmmaaaaaabcdefgabcdefg", "mamamamamama", "jklmnopqrstuvwxyzyxwvutsrqponmlkj",
        "nmonqnmomnmomomno", "mmmaaaabcdefgmmmmaaaammmaamm", "mmmaaammmaaammmabcdefaaaammmmabcdefmmmaaaa",
        "aaaaaaaazzzzzzzz", "mmamammmmammamamaaamammma", "abcdefghijklmnopqrrqponmlkjihgfedcba",
    ];

    /// <summary>
    /// What the light's strength is multiplied by at a time, its pattern's letter then, a at none,
    /// m at one and z at 25 over 12, and one for a steady light.
    /// </summary>
    /// <param name="seconds">The time from the pattern's start, ten letters a second.</param>
    public double StyleAt(double seconds)
    {
        if (Pattern is not { Length: > 0 } pattern) return 1;
        var at = (int)Math.Floor(seconds * 10) % pattern.Length;
        if (at < 0) at += pattern.Length;
        return (pattern[at] - 'a') / 12.0;
    }

    /// <summary>The class of a point light.</summary>
    public const string PointClass = "light";

    /// <summary>The class of a spot.</summary>
    public const string SpotClass = "light_spot";

    /// <summary>The class of the sun.</summary>
    public const string DirectionalClass = "light_environment";

    /// <summary>
    /// The lumens of a point or a spot with no <c>intensity</c>, a 60 watt bulb's.
    /// </summary>
    public const double DefaultLumens = 800;

    /// <summary>The lux of a sun with no <c>intensity</c>, a clear noon's.</summary>
    public const double DefaultLux = 100_000;

    /// <summary>The meters a point or a spot with no <c>range</c> reaches.</summary>
    public const double DefaultRange = 10;

    /// <summary>
    /// The inner cone of a spot with no <c>_inner_cone</c>, in degrees from its axis.
    /// </summary>
    public const double DefaultInnerCone = 25;

    /// <summary>The outer cone of a spot with no <c>_cone</c>, in degrees from its axis.</summary>
    public const double DefaultOuterCone = 30;

    /// <summary>
    /// The lux the light gives a surface facing it at a distance, along a spot's axis, which says
    /// what the light's range means.
    /// </summary>
    /// <param name="meters">The distance from the light in meters, from a sun read as any.</param>
    /// <param name="degreesFromAxis">The angle of the way to the surface from a spot's
    /// axis.</param>
    /// <remarks>
    /// <para>
    /// A point light's lumens over the whole sphere are its candelas times 4 pi, and a spot's over
    /// its outer cone its candelas times 2 pi times 1 minus the cone's cosine. Its light falls as
    /// the inverse square of the distance, a distance under a centimeter taken as one, times
    /// glTF's KHR_lights_punctual window, 1 minus (d over the range) to the fourth, so it gives
    /// nothing at the range or past it. The sun gives its lux at any distance. Off a spot's axis
    /// its light is full inside the inner cone, nothing past the outer, and between them the square
    /// of a ramp in the angle's cosine from the outer cone's to the inner's, as the same extension
    /// gives a spot's falloff.
    /// </para>
    /// <para>
    /// The window leaves 94 parts in a hundred of the inverse square at half the range and 34 at
    /// nine tenths of it, so an engine whose light is cut at its range with no window gives some
    /// three times as much at nine tenths of the range, one with another window more or less near
    /// it, and one with no range the inverse square alone.
    /// </para>
    /// </remarks>
    public double IlluminanceAt(double meters, double degreesFromAxis = 0)
    {
        if (Kind == LevelLightKind.Directional) return Intensity;
        var near = Math.Max(meters, 0.01);
        if (!(near < Range) || (Kind == LevelLightKind.Spot && !(OuterCone > 0))) return 0;
        var candelas = Kind == LevelLightKind.Point
            ? Intensity / (4 * Math.PI)
            : Intensity / (2 * Math.PI * (1 - Math.Cos(OuterCone * Math.PI / 180)));
        var window = Math.Clamp(1 - Math.Pow(near / Range, 4), 0, 1);
        return candelas / (near * near) * window * Cone(degreesFromAxis);
    }

    // A spot's share of its light at an angle from its axis, full inside the inner cone, nothing
    // past the outer, and between them the square of a ramp in the angle's cosine, as glTF's
    // KHR_lights_punctual gives it, its ramp's width held to a thousandth where the cones are one.
    private double Cone(double degreesFromAxis)
    {
        if (Kind != LevelLightKind.Spot) return 1;
        static double Cos(double degrees) => Math.Cos(degrees * Math.PI / 180);
        var scale = 1 / Math.Max(0.001, Cos(InnerCone) - Cos(OuterCone));
        var ramp = Math.Clamp((Cos(degreesFromAxis) - Cos(OuterCone)) * scale, 0, 1);
        return ramp * ramp;
    }

    /// <summary>
    /// A color of 0 to 255 a channel in sRGB, as TrenchBroom's color picker writes it, in linear
    /// sRGB from 0 to 1, decoded by sRGB's own curve.
    /// </summary>
    /// <param name="red">The red channel, from 0 to 255.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    public static Vector3 Linear(double red, double green, double blue)
    {
        static float Decode(double channel)
        {
            var c = Math.Clamp(channel / 255, 0, 1);
            return (float)(c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4));
        }

        return new Vector3(Decode(red), Decode(green), Decode(blue));
    }
}

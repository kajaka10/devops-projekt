using System.Reflection;

namespace ProductApi;

/// <summary>Informacje o aplikacji: wersja (ustawiana w pipeline) i autorzy.</summary>
public static class AppInfo
{
    public const string Name = "ProductApi";

    public static readonly IReadOnlyList<string> Authors =
    [
        "Wojciech Szlosek (64274)",
        "Karol Wojtas (64410)",
    ];

    /// <summary>Wersja aplikacji, np. "1.4.0" (bez sufiksu z hashem commita).</summary>
    public static string Version { get; } = ReadVersion();

    /// <summary>Hash commita, z którego zbudowano aplikację (ustawiany w pipeline).</summary>
    public static string Commit { get; } = ReadCommit();

    private static string InformationalVersion =>
        typeof(AppInfo).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "0.0.0-local";

    private static string ReadVersion() => InformationalVersion.Split('+')[0];

    private static string ReadCommit()
    {
        var parts = InformationalVersion.Split('+');
        return parts.Length > 1 ? parts[1] : "local";
    }
}

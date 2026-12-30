using System.Reflection;

namespace Sabakize.Tests;

internal static class Fixture
{
    private static readonly string Root = typeof(Fixture).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Single(a => a.Key == "FixturesDir").Value!;

    public static string Solution(string name) =>
        Path.GetFullPath(Path.Combine(Root, name, $"{name}.slnx"));
}
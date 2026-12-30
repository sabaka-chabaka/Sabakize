namespace Sabakize.Loading;

internal static class SolutionLocator
{
    public static string Locate(string? path, string currentDirectory) =>
        path is null
            ? FindUpwards(currentDirectory)
            : Validate(Path.GetFullPath(path, currentDirectory));

    static string Validate(string fullPath)
    {
        if (!IsSolution(fullPath))
            throw new ArgumentException($"Not a .slnx file: {fullPath}");

        return File.Exists(fullPath)
            ? fullPath
            : throw new FileNotFoundException($"Solution file not found: {fullPath}", fullPath);
    }

    static string FindUpwards(string start)
    {
        for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
        {
            var found = dir.EnumerateFiles()
                .Where(f => IsSolution(f.Name))
                .Select(f => f.FullName)
                .ToArray();

            if (found.Length == 1)
                return found[0];

            if (found.Length > 1)
                throw new InvalidOperationException(
                    $"Multiple solutions found, use --solution:\n{string.Join('\n', found)}");
        }

        throw new FileNotFoundException($"No .slnx file found from {start} upwards");
    }
    
    static bool IsSolution(string path) =>
        Path.GetExtension(path).Equals(".slnx", StringComparison.OrdinalIgnoreCase);
}
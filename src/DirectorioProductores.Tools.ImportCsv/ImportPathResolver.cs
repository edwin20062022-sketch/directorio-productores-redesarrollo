namespace DirectorioProductores.Tools.ImportCsv;

internal static class ImportPathResolver
{
    private static readonly string[] CandidateRelativePaths =
    [
        Path.Combine("Resources", "productores.csv"),
        Path.Combine("Resources", "productores-heredado.csv"),
        Path.Combine("database", "Resources", "productores.csv"),
        Path.Combine("database", "resources", "productores.csv")
    ];

    internal static string ResolveCsvPath(string[] args, string rootDirectory)
    {
        var index = Array.IndexOf(args, "--csv");
        if (index >= 0 && index + 1 < args.Length)
        {
            var explicitPath = args[index + 1];
            if (File.Exists(explicitPath))
            {
                return Path.GetFullPath(explicitPath);
            }
        }

        foreach (var candidate in CandidateRelativePaths)
        {
            var fullPath = Path.Combine(rootDirectory, candidate);
            if (File.Exists(fullPath))
            {
                return fullPath;
            }
        }

        throw new FileNotFoundException("No se encontró un CSV heredado. Usa --csv <ruta> para indicar el archivo.");
    }

    internal static string ResolveMediaRoot(string rootDirectory)
    {
        var candidate = Path.Combine(rootDirectory, "src", "DirectorioProductores.Web", "wwwroot", "media");
        Directory.CreateDirectory(candidate);
        return candidate;
    }
}
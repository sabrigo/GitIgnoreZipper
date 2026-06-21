namespace GitIgnoreZipper.Archiving;

internal static class ArchiveFileSelector
{
    public static IReadOnlyList<ArchiveFile> Select(
        IReadOnlyList<string> repositoryFiles,
        string gitRoot,
        string sourceDirectory,
        string outputPath)
    {
        string relativeSource = Path.GetRelativePath(gitRoot, sourceDirectory);
        bool sourceIsRepositoryRoot = relativeSource == ".";
        string sourcePrefix = sourceIsRepositoryRoot
            ? string.Empty
            : NormalizePath(relativeSource).TrimEnd('/') + "/";

        string normalizedOutput = Path.GetFullPath(outputPath);
        StringComparison pathComparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        var selected = new List<ArchiveFile>(repositoryFiles.Count);

        foreach (string repositoryRelativePath in repositoryFiles)
        {
            string normalizedRepositoryPath = NormalizePath(repositoryRelativePath);

            if (!sourceIsRepositoryRoot &&
                !normalizedRepositoryPath.StartsWith(sourcePrefix, StringComparison.Ordinal))
            {
                continue;
            }

            string absolutePath = Path.GetFullPath(Path.Combine(gitRoot, repositoryRelativePath));
            if (!File.Exists(absolutePath) ||
                string.Equals(absolutePath, normalizedOutput, pathComparison))
            {
                continue;
            }

            string archivePath = sourceIsRepositoryRoot
                ? normalizedRepositoryPath
                : normalizedRepositoryPath[sourcePrefix.Length..];

            selected.Add(new ArchiveFile(absolutePath, archivePath));
        }

        return selected
            .OrderBy(file => file.ArchivePath, StringComparer.Ordinal)
            .ToArray();
    }

    private static string NormalizePath(string path) => path.Replace('\\', '/');
}

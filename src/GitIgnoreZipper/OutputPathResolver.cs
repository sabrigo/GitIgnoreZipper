namespace GitIgnoreZipper;

internal static class OutputPathResolver
{
    public static string Resolve(string? requestedOutput, string sourceDirectory)
    {
        if (!string.IsNullOrWhiteSpace(requestedOutput))
        {
            string path = requestedOutput.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
                ? requestedOutput
                : requestedOutput + ".zip";

            return Path.GetFullPath(path);
        }

        string directoryName = new DirectoryInfo(sourceDirectory).Name;
        string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        return Path.Combine(sourceDirectory, $"{directoryName}-{timestamp}.zip");
    }
}

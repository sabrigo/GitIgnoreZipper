using System.Diagnostics;
using System.Text;

namespace GitIgnoreZipper.Git;

internal static class GitRepository
{
    public static async Task<string> FindRootAsync(string workingDirectory)
    {
        GitResult result = await RunAsync(
            workingDirectory,
            ["rev-parse", "--show-toplevel"]);

        if (result.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"The source directory is not inside a Git repository.{Environment.NewLine}{result.StandardError.Trim()}");
        }

        string root = result.StandardOutput.Trim();
        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
        {
            throw new InvalidOperationException("Git returned an invalid repository root.");
        }

        return Path.GetFullPath(root);
    }

    public static async Task<IReadOnlyList<string>> GetIncludedFilesAsync(string gitRoot)
    {
        GitResult result = await RunAsync(
            gitRoot,
            ["ls-files", "--cached", "--others", "--exclude-standard", "-z"]);

        if (result.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Git could not enumerate repository files.{Environment.NewLine}{result.StandardError.Trim()}");
        }

        return result.StandardOutput
            .Split('\0', StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private static async Task<GitResult> RunAsync(string workingDirectory, IReadOnlyList<string> arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "git",
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = new Process { StartInfo = startInfo };

        try
        {
            if (!process.Start())
            {
                throw new InvalidOperationException("Failed to start Git.");
            }
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or FileNotFoundException)
        {
            throw new InvalidOperationException(
                "Git was not found. Install Git and make sure the git command is available on PATH.",
                exception);
        }

        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
        Task<string> standardError = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        return new GitResult(
            process.ExitCode,
            await standardOutput,
            await standardError);
    }

    private sealed record GitResult(int ExitCode, string StandardOutput, string StandardError);
}

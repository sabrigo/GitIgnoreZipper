using System.Text;
using GitIgnoreZipper.Archiving;
using GitIgnoreZipper.CommandLine;
using GitIgnoreZipper.Git;

namespace GitIgnoreZipper;

internal static class Program
{
    private const int Success = 0;
    private const int RuntimeFailure = 1;
    private const int InvalidArguments = 2;

    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            AppOptions options = AppOptions.Parse(args);

            if (options.ShowHelp)
            {
                HelpText.Print();
                return Success;
            }

            string sourceDirectory = Path.GetFullPath(options.SourceDirectory);
            if (!Directory.Exists(sourceDirectory))
            {
                Console.Error.WriteLine($"Source directory does not exist: {sourceDirectory}");
                return InvalidArguments;
            }

            string gitRoot = await GitRepository.FindRootAsync(sourceDirectory);
            string outputPath = OutputPathResolver.Resolve(options.OutputPath, sourceDirectory);

            IReadOnlyList<string> repositoryFiles = await GitRepository.GetIncludedFilesAsync(gitRoot);
            IReadOnlyList<ArchiveFile> files = ArchiveFileSelector.Select(
                repositoryFiles,
                gitRoot,
                sourceDirectory,
                outputPath);

            if (files.Count == 0)
            {
                Console.Error.WriteLine("No files were found to add to the ZIP.");
                return RuntimeFailure;
            }

            string? outputDirectory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            if (File.Exists(outputPath))
            {
                if (!options.Overwrite)
                {
                    Console.Error.WriteLine($"Output already exists: {outputPath}");
                    Console.Error.WriteLine("Use --overwrite to replace it.");
                    return InvalidArguments;
                }

                File.Delete(outputPath);
            }

            ZipArchiveWriter.Create(outputPath, files, options.CompressionLevel);

            long bytes = new FileInfo(outputPath).Length;
            Console.WriteLine($"Created: {outputPath}");
            Console.WriteLine($"Files:   {files.Count:N0}");
            Console.WriteLine($"Size:    {ByteSizeFormatter.Format(bytes)}");
            return Success;
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine(exception.Message);
            Console.Error.WriteLine("Run GitIgnoreZipper --help for usage.");
            return InvalidArguments;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Error: {exception.Message}");
            return RuntimeFailure;
        }
    }
}

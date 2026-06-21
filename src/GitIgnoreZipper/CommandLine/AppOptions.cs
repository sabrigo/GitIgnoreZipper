using System.IO.Compression;

namespace GitIgnoreZipper.CommandLine;

internal sealed record AppOptions(
    string SourceDirectory,
    string? OutputPath,
    bool Overwrite,
    bool ShowHelp,
    CompressionLevel CompressionLevel)
{
    public static AppOptions Parse(string[] args)
    {
        string source = Directory.GetCurrentDirectory();
        string? output = null;
        bool overwrite = false;
        bool showHelp = false;
        CompressionLevel compression = CompressionLevel.Optimal;
        var positional = new List<string>();

        for (int index = 0; index < args.Length; index++)
        {
            string argument = args[index];

            switch (argument)
            {
                case "-h":
                case "--help":
                case "/?":
                    showHelp = true;
                    break;

                case "-f":
                case "--overwrite":
                    overwrite = true;
                    break;

                case "--fast":
                    compression = CompressionLevel.Fastest;
                    break;

                case "--store":
                    compression = CompressionLevel.NoCompression;
                    break;

                case "-o":
                case "--output":
                    if (++index >= args.Length)
                    {
                        throw new ArgumentException($"Missing value for {argument}.");
                    }

                    output = args[index];
                    break;

                default:
                    if (argument.StartsWith("-", StringComparison.Ordinal))
                    {
                        throw new ArgumentException($"Unknown option: {argument}");
                    }

                    positional.Add(argument);
                    break;
            }
        }

        if (positional.Count > 2)
        {
            throw new ArgumentException("Too many positional arguments.");
        }

        if (positional.Count >= 1)
        {
            source = positional[0];
        }

        if (positional.Count == 2)
        {
            if (output is not null)
            {
                throw new ArgumentException("Output was provided both positionally and with --output.");
            }

            output = positional[1];
        }

        return new AppOptions(source, output, overwrite, showHelp, compression);
    }
}

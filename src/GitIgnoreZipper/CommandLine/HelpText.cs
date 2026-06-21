namespace GitIgnoreZipper.CommandLine;

internal static class HelpText
{
    public static void Print()
    {
        Console.WriteLine(
            """
            GitIgnoreZipper
            Creates a ZIP containing tracked and untracked files accepted by Git ignore rules.

            Usage:
              GitIgnoreZipper [source-directory] [output.zip] [options]

            Examples:
              GitIgnoreZipper
              GitIgnoreZipper . project.zip
              GitIgnoreZipper C:\Projects\MyApp C:\Backups\MyApp.zip --overwrite
              GitIgnoreZipper . project.zip --fast

            Options:
              -o, --output <path>  Output ZIP path.
              -f, --overwrite      Replace an existing ZIP.
                  --fast           Use faster, lower compression.
                  --store          Store files without compression.
              -h, --help           Show this help.

            Requirements:
              - Run inside a Git repository.
              - Git must be installed and available on PATH.

            Git evaluates .gitignore, nested .gitignore files, .git/info/exclude,
            global exclusions, and negated patterns such as !important.log.
            """);
    }
}

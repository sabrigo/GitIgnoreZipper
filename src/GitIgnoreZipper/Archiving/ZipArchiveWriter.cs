using System.IO.Compression;
using System.Text;

namespace GitIgnoreZipper.Archiving;

internal static class ZipArchiveWriter
{
    public static void Create(
        string outputPath,
        IReadOnlyList<ArchiveFile> files,
        CompressionLevel compressionLevel)
    {
        using FileStream output = new(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: false, Encoding.UTF8);

        foreach (ArchiveFile file in files)
        {
            ZipArchiveEntry entry = archive.CreateEntry(file.ArchivePath, compressionLevel);
            entry.LastWriteTime = File.GetLastWriteTime(file.AbsolutePath);

            using Stream input = new FileStream(
                file.AbsolutePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using Stream destination = entry.Open();
            input.CopyTo(destination);
        }
    }
}

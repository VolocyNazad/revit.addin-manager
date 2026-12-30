using System.Text;

namespace AddinManager.Core.Storage;

/// <summary>
/// Writes and copies files through a unique temporary file in the target directory so a failed
/// operation does not leave a partially written target. Text writes preserve an existing UTF-8 BOM.
/// </summary>
public static class AtomicFile
{
    /// <summary>Writes text atomically, preserving the target's UTF-8 BOM and optionally a backup file.</summary>
    /// <param name="path">The target file path.</param>
    /// <param name="text">The complete new file text.</param>
    /// <param name="backupPath">The previous file backup path, or <see langword="null"/>.</param>
    public static void WriteAllText(string path, string text, string? backupPath = null)
    {
        string? directory = Path.GetDirectoryName(path);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException($"The file path '{path}' has no directory.");

        bool hasBom = File.Exists(path) && HasUtf8Bom(File.ReadAllBytes(path));
        string temporaryPath = CreateTemporaryPath(directory, path);
        try
        {
            File.WriteAllText(temporaryPath, text, new UTF8Encoding(hasBom));
            ReplaceOrMove(temporaryPath, path, backupPath);
        }
        finally
        {
            TryDelete(temporaryPath);
        }
    }

    /// <summary>Writes bytes atomically through a unique temporary file in the target directory.</summary>
    /// <param name="path">The target file path.</param>
    /// <param name="content">The complete new file content.</param>
    public static void WriteAllBytes(string path, byte[] content)
    {
        string? directory = Path.GetDirectoryName(path);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException($"The file path '{path}' has no directory.");

        string temporaryPath = CreateTemporaryPath(directory, path);
        try
        {
            File.WriteAllBytes(temporaryPath, content);
            ReplaceOrMove(temporaryPath, path, backupPath: null);
        }
        finally
        {
            TryDelete(temporaryPath);
        }
    }

    /// <summary>Copies a file atomically into the target directory.</summary>
    /// <param name="sourcePath">The source file path.</param>
    /// <param name="targetPath">The target file path.</param>
    /// <param name="overwrite">Whether an existing target may be replaced.</param>
    /// <param name="beforeCommit">
    /// An optional action that runs after the temporary copy exists and before the target is
    /// replaced, for example to recycle the previous target.
    /// </param>
    public static void Copy(string sourcePath, string targetPath, bool overwrite, Action? beforeCommit = null)
    {
        string? directory = Path.GetDirectoryName(targetPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new InvalidOperationException($"The file path '{targetPath}' has no directory.");
        if (!overwrite && File.Exists(targetPath))
            throw new IOException($"The file already exists: '{targetPath}'.");

        string temporaryPath = CreateTemporaryPath(directory, targetPath);
        try
        {
            File.Copy(sourcePath, temporaryPath, overwrite: true);
            beforeCommit?.Invoke();
            Commit(temporaryPath, targetPath, backupPath: null);
        }
        finally
        {
            TryDelete(temporaryPath);
        }
    }

    /// <summary>Moves a file atomically into the target directory.</summary>
    /// <param name="sourcePath">The source file path.</param>
    /// <param name="targetPath">The target file path.</param>
    /// <param name="overwrite">Whether an existing target may be replaced.</param>
    /// <param name="beforeCommit">
    /// An optional action that runs after the temporary copy exists and before the target is
    /// replaced, for example to recycle the previous target.
    /// </param>
    public static void Move(string sourcePath, string targetPath, bool overwrite, Action? beforeCommit = null)
    {
        Copy(sourcePath, targetPath, overwrite, beforeCommit);
        File.Delete(sourcePath);
    }

    private static string CreateTemporaryPath(string directory, string targetPath) =>
        Path.Combine(
            directory,
            "." + Path.GetFileName(targetPath) + "." + Guid.NewGuid().ToString("N") + ".tmp");

    private static void Commit(string temporaryPath, string targetPath, string? backupPath) =>
        ReplaceOrMove(temporaryPath, targetPath, backupPath);

    private static void ReplaceOrMove(string temporaryPath, string targetPath, string? backupPath)
    {
        if (!File.Exists(targetPath))
        {
            File.Move(temporaryPath, targetPath);
            return;
        }

        File.Replace(
            temporaryPath,
            targetPath,
            string.IsNullOrWhiteSpace(backupPath) ? null : backupPath);
    }

    private static bool HasUtf8Bom(byte[] content) =>
        content.Length >= 3 && content[0] == 0xEF && content[1] == 0xBB && content[2] == 0xBF;

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // A leftover temporary file must not hide the operation result.
        }
    }
}

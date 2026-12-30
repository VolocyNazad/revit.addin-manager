using System.Text;

namespace AddinManager.Core.Storage;

/// <summary>
/// Записывает и копирует файлы через уникальный временный файл в целевой папке, чтобы неудачная
/// операция не оставила частично записанную цель. Текстовая запись сохраняет существующий UTF-8 BOM.
/// </summary>
public static class AtomicFile
{
    /// <summary>Атомарно записывает текст, сохраняя UTF-8 BOM цели и, при необходимости, файл резервной копии.</summary>
    /// <param name="path">Путь целевого файла.</param>
    /// <param name="text">Полный новый текст файла.</param>
    /// <param name="backupPath">Путь резервной копии предыдущего файла или <see langword="null"/>.</param>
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

    /// <summary>Атомарно записывает байты через уникальный временный файл в целевой папке.</summary>
    /// <param name="path">Путь целевого файла.</param>
    /// <param name="content">Полное новое содержимое файла.</param>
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

    /// <summary>Атомарно копирует файл в целевую папку.</summary>
    /// <param name="sourcePath">Путь исходного файла.</param>
    /// <param name="targetPath">Путь целевого файла.</param>
    /// <param name="overwrite">Можно ли заменить существующую цель.</param>
    /// <param name="beforeCommit">
    /// Необязательное действие, которое выполняется после создания временной копии и до замены цели,
    /// например чтобы отправить предыдущую цель в корзину.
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

    /// <summary>Атомарно перемещает файл в целевую папку.</summary>
    /// <param name="sourcePath">Путь исходного файла.</param>
    /// <param name="targetPath">Путь целевого файла.</param>
    /// <param name="overwrite">Можно ли заменить существующую цель.</param>
    /// <param name="beforeCommit">
    /// Необязательное действие, которое выполняется после создания временной копии и до замены цели,
    /// например чтобы отправить предыдущую цель в корзину.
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

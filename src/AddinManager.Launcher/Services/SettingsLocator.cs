using System.IO;

namespace AddinManager.Launcher.Services;

/// <summary>Выбирает первую доступную для записи папку настроек и переносит прежние настройки.</summary>
public static class SettingsLocator
{
    private static readonly string[] MigratedFiles =
    [
        "language.txt",
        "theme.txt",
        "color-scheme.txt",
        "fonts.json",
        "scale.txt",
        "editor-scale.txt",
        "list-filters.json",
        "window-settings.json",
    ];

    /// <summary>Возвращает первую папку-кандидат, в которую может писать этот процесс.</summary>
    /// <param name="candidates">Папки в порядке предпочтения.</param>
    /// <returns>Первая доступная для записи папка или первый кандидат, если ни одна не доступна.</returns>
    public static string Resolve(IReadOnlyList<string> candidates)
    {
        if (candidates.Count == 0)
            throw new ArgumentException("At least one settings directory is required.", nameof(candidates));
        return candidates.FirstOrDefault(IsDirectoryWritable) ?? candidates[0];
    }

    /// <summary>Копирует известные файлы настроек из старой папки, не перезаписывая более новые значения.</summary>
    /// <param name="source">Папка с ранее сохранёнными настройками.</param>
    /// <param name="target">Папка, которая теперь хранит настройки.</param>
    public static void Migrate(string source, string target)
    {
        if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase) || !Directory.Exists(source))
            return;
        try
        {
            Directory.CreateDirectory(target);
            foreach (string name in MigratedFiles)
            {
                string from = Path.Combine(source, name);
                string to = Path.Combine(target, name);
                if (File.Exists(from) && !File.Exists(to)) File.Copy(from, to);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Migration is best-effort; defaults remain available.
        }
    }

    /// <summary>Проверяет, можно ли создать каталог и писать в него.</summary>
    /// <param name="directory">Проверяемая папка.</param>
    /// <returns><see langword="true"/>, если пробный файл удаётся создать и удалить.</returns>
    public static bool IsDirectoryWritable(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory)) return false;
        try
        {
            Directory.CreateDirectory(directory);
            string probe = Path.Combine(directory, ".write-probe-" + Guid.NewGuid().ToString("N"));
            using (File.Create(probe))
            {
                // Creating and deleting the probe proves this process can write here.
            }

            File.Delete(probe);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }
}

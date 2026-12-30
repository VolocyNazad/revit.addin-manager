using System.IO;

namespace AddinManager.Launcher.Services;

/// <summary>Selects the first writable settings folder and migrates legacy settings.</summary>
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

    /// <summary>Returns the first candidate folder this process can write into.</summary>
    /// <param name="candidates">Folders in preference order.</param>
    /// <returns>The first writable folder, or the first candidate when none is writable.</returns>
    public static string Resolve(IReadOnlyList<string> candidates)
    {
        if (candidates.Count == 0)
            throw new ArgumentException("At least one settings directory is required.", nameof(candidates));
        return candidates.FirstOrDefault(IsDirectoryWritable) ?? candidates[0];
    }

    /// <summary>Copies known settings files from an older folder without overwriting newer values.</summary>
    /// <param name="source">Folder with previously saved settings.</param>
    /// <param name="target">Folder that owns settings now.</param>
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

    /// <summary>Checks whether a directory can be created and written to.</summary>
    /// <param name="directory">Folder to probe.</param>
    /// <returns><see langword="true"/> when a probe file can be created and deleted.</returns>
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

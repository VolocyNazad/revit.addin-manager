using System.Globalization;
using System.IO;
using Revit.AddinManager.Setup.Abstractions;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Appends timestamped setup diagnostics to a file.</summary>
public sealed class FileSetupLog : ISetupLog
{
    private readonly Lock _gate = new();

    /// <summary>Creates a log that writes to the given path.</summary>
    /// <param name="path">The absolute log file path.</param>
    public FileSetupLog(string path)
    {
        Path = path;
    }

    /// <inheritdoc />
    public string Path { get; }

    /// <inheritdoc />
    public void Info(string message) => Write("INFO", message);

    /// <inheritdoc />
    public void Error(string message) => Write("ERROR", message);

    private void Write(string level, string message)
    {
        try
        {
            lock (_gate)
            {
                string? directory = System.IO.Path.GetDirectoryName(Path);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string line = string.Create(
                    CultureInfo.InvariantCulture,
                    $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}Z] [{level}] {message}{Environment.NewLine}");
                File.AppendAllText(Path, line);
            }
        }
        catch (IOException)
        {
            // Logging must never break the installation.
        }
        catch (UnauthorizedAccessException)
        {
            // Same as above.
        }
    }
}

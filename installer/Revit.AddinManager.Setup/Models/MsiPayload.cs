using System.IO;
namespace Revit.AddinManager.Setup.Models;

/// <summary>An MSI file ready for msiexec, optionally extracted into a temporary directory.</summary>
public sealed class MsiPayload : IDisposable
{
    private readonly string? _temporaryDirectory;

    /// <summary>Creates a payload lease for the given MSI path.</summary>
    /// <param name="msiPath">The MSI file path.</param>
    /// <param name="temporaryDirectory">The temporary directory to delete on dispose, if any.</param>
    public MsiPayload(string msiPath, string? temporaryDirectory)
    {
        MsiPath = msiPath;
        _temporaryDirectory = temporaryDirectory;
    }

    /// <summary>Gets the MSI file path.</summary>
    public string MsiPath { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_temporaryDirectory is null || !Directory.Exists(_temporaryDirectory))
            return;

        try
        {
            Directory.Delete(_temporaryDirectory, recursive: true);
        }
        catch (IOException)
        {
            // A leftover temporary file is harmless; the install already finished.
        }
        catch (UnauthorizedAccessException)
        {
            // Same as above: cleanup is best effort.
        }
    }
}


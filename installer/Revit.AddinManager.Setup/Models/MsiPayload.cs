using System.IO;
namespace Revit.AddinManager.Setup.Models;

/// <summary>MSI-файл, готовый для msiexec, при необходимости извлечённый во временный каталог.</summary>
public sealed class MsiPayload : IDisposable
{
    private readonly string? _temporaryDirectory;

    /// <summary>Создаёт объект владения пакетом для указанного пути к MSI-файлу.</summary>
    /// <param name="msiPath">Путь к MSI-файлу.</param>
    /// <param name="temporaryDirectory">Временный каталог для удаления при освобождении, если он есть.</param>
    public MsiPayload(string msiPath, string? temporaryDirectory)
    {
        MsiPath = msiPath;
        _temporaryDirectory = temporaryDirectory;
    }

    /// <summary>Получает путь к MSI-файлу.</summary>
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


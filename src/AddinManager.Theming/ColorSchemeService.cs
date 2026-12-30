using System.IO;
using AddinManager.Theming.Abstractions;

namespace AddinManager.Theming;

/// <summary>Хранит идентификатор выбранной цветовой схемы.</summary>
/// <param name="storagePath">Файл предпочтений цветовой схемы или <see langword="null"/>.</param>
/// <param name="legacyStoragePath">
/// Необязательный старый файл предпочтений, который может по-прежнему содержать идентификатор цветовой схемы, например
/// после разделения хранилищ режима темы и цветовой схемы.
/// </param>
public sealed class ColorSchemeService(string? storagePath, string? legacyStoragePath = null) : IColorSchemeService
{
    private ColorSchemeDefinition? _cached;

    /// <inheritdoc />
    public ColorSchemeDefinition Current => _cached ??= ColorSchemeCatalog.GetOrDefault(Load());

    /// <inheritdoc />
    public string CurrentId => Current.Id;

    /// <inheritdoc />
    public void SetScheme(string schemeId)
    {
        ColorSchemeDefinition scheme = ColorSchemeCatalog.GetOrDefault(schemeId);
        _cached = scheme;
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null) Directory.CreateDirectory(directory);
            File.WriteAllText(storagePath, scheme.Id);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the choice stays in memory.
        }
    }

    private string? Load()
    {
        string? stored = Read(storagePath);
        if (stored is not null && ColorSchemeCatalog.IsKnownSchemeOrLegacyScheme(stored))
            return stored;
        if (!string.IsNullOrWhiteSpace(legacyStoragePath))
        {
            string? legacy = Read(legacyStoragePath);
            if (legacy is not null && ColorSchemeCatalog.IsKnownSchemeOrLegacyScheme(legacy))
                return legacy;
        }

        return stored ?? Read(legacyStoragePath);
    }

    private static string? Read(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            if (File.Exists(path))
                return File.ReadAllText(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A missing or unreadable setting falls back to the default scheme.
        }

        return null;
    }
}

using System.IO;
using System.Text.Json;
using AddinManager.Fonts.Abstractions;

namespace AddinManager.Fonts;

/// <summary>Default font family names used when no custom choice is stored.</summary>
public static class FontSettingsDefaults
{
    /// <summary>Gets the default interface font family.</summary>
    public const string InterfaceFont = "Segoe UI";

    /// <summary>Gets the default code font family.</summary>
    public const string CodeFont = "Consolas";
}

/// <summary>Stores the interface and code font choices in a small JSON file.</summary>
/// <param name="storagePath">The font settings file, or <see langword="null"/>.</param>
public sealed class FontSettingsService(string? storagePath) : IFontSettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private FontSettingsData _settings = Load(storagePath);

    /// <inheritdoc />
    public string InterfaceFont => Normalize(_settings.InterfaceFont, FontSettingsDefaults.InterfaceFont);

    /// <inheritdoc />
    public string CodeFont => Normalize(_settings.CodeFont, FontSettingsDefaults.CodeFont);

    /// <inheritdoc />
    public void SetInterfaceFont(string fontFamily)
    {
        string value = Normalize(fontFamily, FontSettingsDefaults.InterfaceFont);
        if (string.Equals(_settings.InterfaceFont, value, StringComparison.Ordinal)) return;
        _settings = _settings with { InterfaceFont = value };
        Save();
    }

    /// <inheritdoc />
    public void SetCodeFont(string fontFamily)
    {
        string value = Normalize(fontFamily, FontSettingsDefaults.CodeFont);
        if (string.Equals(_settings.CodeFont, value, StringComparison.Ordinal)) return;
        _settings = _settings with { CodeFont = value };
        Save();
    }

    private static string Normalize(string? value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

    private static FontSettingsData Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return new FontSettingsData();
        try
        {
            if (!File.Exists(path)) return new FontSettingsData();
            return JsonSerializer.Deserialize<FontSettingsData>(File.ReadAllText(path), SerializerOptions)
                ?? new FontSettingsData();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            return new FontSettingsData();
        }
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null) Directory.CreateDirectory(directory);
            File.WriteAllText(storagePath, JsonSerializer.Serialize(_settings, SerializerOptions));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the choice stays in memory.
        }
    }

    private sealed record FontSettingsData
    {
        public string? InterfaceFont { get; init; }

        public string? CodeFont { get; init; }
    }
}

using System.IO;
using System.Text.Json;
using AddinManager.Fonts.Abstractions;

namespace AddinManager.Fonts;

/// <summary>Имена семейств шрифтов по умолчанию, используемые, когда пользовательский выбор не сохранён.</summary>
public static class FontSettingsDefaults
{
    /// <summary>Возвращает семейство шрифта интерфейса по умолчанию.</summary>
    public const string InterfaceFont = "Segoe UI";

    /// <summary>Возвращает семейство шрифта кода по умолчанию.</summary>
    public const string CodeFont = "Consolas";
}

/// <summary>Хранит выбор шрифтов интерфейса и кода в небольшом JSON-файле.</summary>
/// <param name="storagePath">Файл настроек шрифтов или <see langword="null"/>.</param>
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

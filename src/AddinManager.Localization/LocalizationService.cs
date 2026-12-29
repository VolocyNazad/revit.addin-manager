using System.Globalization;
using AddinManager.Localization.Abstractions;

namespace AddinManager.Localization;

/// <summary>
/// Stores the language choice and resolves it together with the system culture.
/// </summary>
/// <param name="systemCulture">Returns the operating system UI culture.</param>
/// <param name="storagePath">The language preference file, or <see langword="null"/>.</param>
public sealed class LocalizationService(Func<CultureInfo> systemCulture, string? storagePath) : ILocalizationService
{
    /// <summary>Creates the service over the operating system culture and an optional file.</summary>
    /// <param name="storagePath">The language preference file, or <see langword="null"/>.</param>
    public LocalizationService(string? storagePath)
        : this(static () => CultureInfo.InstalledUICulture, storagePath)
    {
    }

    private static readonly CultureInfo RussianCulture = new("ru");
    private static readonly CultureInfo EnglishCulture = new("en");

    private AppLanguage? _cached;

    /// <inheritdoc />
    public AppLanguage Language => _cached ??= Load();

    /// <inheritdoc />
    public CultureInfo Culture => Language switch
    {
        AppLanguage.Russian => RussianCulture,
        AppLanguage.English => EnglishCulture,
        _ => string.Equals(
            systemCulture().TwoLetterISOLanguageName,
            RussianCulture.TwoLetterISOLanguageName,
            StringComparison.OrdinalIgnoreCase)
            ? RussianCulture
            : EnglishCulture,
    };

    /// <inheritdoc />
    public event EventHandler? LanguageChanged;

    /// <inheritdoc />
    public void SetLanguage(AppLanguage language)
    {
        _cached = language;
        Save(language);
        ApplyCurrentCulture();
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public void ApplyCurrentCulture()
    {
        CultureInfo.CurrentUICulture = Culture;
        CultureInfo.DefaultThreadCurrentUICulture = Culture;
    }

    private AppLanguage Load()
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return AppLanguage.System;
        try
        {
            if (File.Exists(storagePath)
                && Enum.TryParse(File.ReadAllText(storagePath).Trim(), out AppLanguage language))
                return language;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A missing or unreadable setting falls back to the system language.
        }

        return AppLanguage.System;
    }

    private void Save(AppLanguage language)
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null) Directory.CreateDirectory(directory);
            File.WriteAllText(storagePath, language.ToString());
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the language choice stays in memory.
        }
    }
}

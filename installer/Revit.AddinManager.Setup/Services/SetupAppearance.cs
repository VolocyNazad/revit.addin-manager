using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using AddinManager.Core.Abstractions;
using AddinManager.Fonts;
using AddinManager.Fonts.Wpf;
using AddinManager.Launcher.Services;
using AddinManager.Theming;
using AddinManager.Theming.Wpf;
using Microsoft.Win32;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Применяет сохранённые в лаунчере язык, палитру, шрифты и масштаб интерфейса к окну установщика.</summary>
public static class SetupAppearance
{
    private const int MinimumScalePercent = 75;
    private const int MaximumScalePercent = 125;

    /// <summary>Применяет сохранённое оформление и возвращает коэффициент масштаба интерфейса.</summary>
    /// <returns>Множитель масштаба из настроек лаунчера или 1, если он недоступен.</returns>
    public static double Apply()
    {
        string settingsDirectory = ResolveSettingsDirectory();
        ApplyLanguage(Path.Combine(settingsDirectory, ProductIdentity.LanguageFileName));

        ThemeService themeService = new(
            IsSystemDark,
            Path.Combine(settingsDirectory, ProductIdentity.ThemeFileName));
        string schemeId = ReadText(Path.Combine(settingsDirectory, ProductIdentity.ColorSchemeFileName)) ?? string.Empty;
        ColorSchemePalette palette = ColorSchemeCatalog.GetOrDefault(schemeId).Resolve(themeService.IsDark);
        ColorSchemeDictionaries.Apply(palette);

        Application application = Application.Current;
        application.Resources["AccentBrush"] = CreateBrush(palette.Accent);
        application.Resources["MutedForegroundBrush"] = CreateBrush(palette.TooltipLabel);

        FontSettingsService fontSettings = new(
            Path.Combine(settingsDirectory, ProductIdentity.FontSettingsFileName));
        FontResourceApplier.Apply(fontSettings.InterfaceFont, fontSettings.CodeFont);

        int scalePercent = ReadScale(Path.Combine(settingsDirectory, ProductIdentity.ScaleFileName));
        double factor = scalePercent / 100.0;
        ScaleTransform transform = new(factor, factor);
        transform.Freeze();
        application.Resources["AppScaleTransform"] = transform;
        return factor;
    }

    private static string ResolveSettingsDirectory()
    {
        string roaming = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ProductIdentity.CompanyDirectoryName,
            ProductIdentity.ProductDirectoryName);
        string local = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            ProductIdentity.CompanyDirectoryName,
            ProductIdentity.ProductDirectoryName);
        return SettingsLocator.Resolve(
        [
            roaming,
            local,
            Path.Combine(AppContext.BaseDirectory, "settings"),
            Path.Combine(AppContext.BaseDirectory, "temp", "settings"),
        ]);
    }

    private static void ApplyLanguage(string languagePath)
    {
        string? setting = ReadText(languagePath)?.Trim();
        bool russian = string.Equals(setting, "Russian", StringComparison.OrdinalIgnoreCase)
            || (string.IsNullOrEmpty(setting)
                || string.Equals(setting, "System", StringComparison.OrdinalIgnoreCase))
            && string.Equals(CultureInfo.InstalledUICulture.TwoLetterISOLanguageName, "ru", StringComparison.OrdinalIgnoreCase);
        CultureInfo culture = new(russian ? "ru" : "en");
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    private static bool IsSystemDark()
    {
        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return false;
        }
    }

    private static int ReadScale(string path)
    {
        string? text = ReadText(path)?.Trim();
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int percent)
            && percent is >= MinimumScalePercent and <= MaximumScalePercent
            ? percent
            : 100;
    }

    private static string? ReadText(string path)
    {
        try
        {
            return File.Exists(path) ? File.ReadAllText(path) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    private static SolidColorBrush CreateBrush(string hex)
    {
        SolidColorBrush brush = new((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }
}

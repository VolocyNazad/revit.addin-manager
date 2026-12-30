using System.IO;
using AddinManager.Theming.Abstractions;

namespace AddinManager.Theming;

/// <summary>Хранит выбор режима темы и определяет его с учётом системного флага темы.</summary>
/// <param name="isSystemDark">Возвращает значение, указывающее, используется ли в Windows сейчас тёмная тема.</param>
/// <param name="storagePath">Файл предпочтений режима темы или <see langword="null"/>.</param>
public sealed class ThemeService(Func<bool> isSystemDark, string? storagePath) : IThemeService
{
    private AppTheme? _cached;

    /// <inheritdoc />
    public AppTheme Theme
    {
        get
        {
            _cached ??= Load();
            return _cached.Value;
        }
    }

    /// <inheritdoc />
    public bool IsDark => Theme switch
    {
        AppTheme.Dark => true,
        AppTheme.Light => false,
        _ => isSystemDark(),
    };

    /// <inheritdoc />
    public void SetTheme(AppTheme theme)
    {
        _cached = theme;
        if (string.IsNullOrWhiteSpace(storagePath)) return;
        try
        {
            string? directory = Path.GetDirectoryName(storagePath);
            if (directory is not null) Directory.CreateDirectory(directory);
            File.WriteAllText(storagePath, theme.ToString());
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the choice stays in memory.
        }
    }

    private AppTheme Load()
    {
        if (string.IsNullOrWhiteSpace(storagePath)) return AppTheme.System;
        try
        {
            if (File.Exists(storagePath)
                && Enum.TryParse(File.ReadAllText(storagePath).Trim(), out AppTheme theme))
                return theme;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // A missing or unreadable setting falls back to the system theme.
        }

        return AppTheme.System;
    }
}

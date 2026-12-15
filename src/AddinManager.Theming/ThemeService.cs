using AddinManager.Theming.Abstractions;

namespace AddinManager.Theming;

/// <summary>
/// Управление темой: выбор хранится в файле, системная резолвится делегатом.
/// Чистая логика без UI-зависимостей.
/// </summary>
/// <param name="isSystemDark">Делегат: темная ли сейчас системная тема.</param>
/// <param name="storagePath">Файл выбора темы; путь собирает композиция.</param>
public sealed class ThemeService(Func<bool> isSystemDark, string storagePath) : IThemeService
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
        var directory = Path.GetDirectoryName(storagePath);
        if (directory is not null)
            Directory.CreateDirectory(directory);
        File.WriteAllText(storagePath, theme.ToString());
    }

    private AppTheme Load()
    {
        try
        {
            if (File.Exists(storagePath)
                && Enum.TryParse<AppTheme>(File.ReadAllText(storagePath).Trim(), out var theme))
                return theme;
        }
        catch (IOException)
        {
            // Битый или недоступный файл выбора — откатываемся к System ниже.
        }
        catch (UnauthorizedAccessException)
        {
            // Нет прав на чтение — откатываемся к System ниже.
        }

        return AppTheme.System;
    }
}

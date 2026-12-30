namespace AddinManager.Theming.Abstractions;

/// <summary>Хранит выбор режима темы и определяет его с учётом системного флага темы.</summary>
public interface IThemeService
{
    /// <summary>Возвращает выбранный режим темы.</summary>
    AppTheme Theme { get; }

    /// <summary>Возвращает значение, указывающее, является ли определённый режим тёмным.</summary>
    bool IsDark { get; }

    /// <summary>Выбирает и сохраняет режим темы.</summary>
    /// <param name="theme">Режим темы.</param>
    void SetTheme(AppTheme theme);
}

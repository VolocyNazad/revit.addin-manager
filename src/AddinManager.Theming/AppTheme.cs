namespace AddinManager.Theming;

/// <summary>Режим темы приложения: системный, светлый или тёмный.</summary>
public enum AppTheme
{
    /// <summary>Следует теме Windows.</summary>
    System,

    /// <summary>Светлый вариант выбранной цветовой схемы.</summary>
    Light,

    /// <summary>Тёмный вариант выбранной цветовой схемы.</summary>
    Dark,
}

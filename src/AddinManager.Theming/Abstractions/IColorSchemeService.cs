namespace AddinManager.Theming.Abstractions;

/// <summary>Хранит выбранную цветовую схему.</summary>
public interface IColorSchemeService
{
    /// <summary>Возвращает выбранную цветовую схему.</summary>
    ColorSchemeDefinition Current { get; }

    /// <summary>Возвращает идентификатор выбранной цветовой схемы.</summary>
    string CurrentId { get; }

    /// <summary>Выбирает и сохраняет цветовую схему.</summary>
    /// <param name="schemeId">Идентификатор схемы.</param>
    void SetScheme(string schemeId);
}

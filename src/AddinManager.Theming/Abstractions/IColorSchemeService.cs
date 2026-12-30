namespace AddinManager.Theming.Abstractions;

/// <summary>Stores the selected color scheme.</summary>
public interface IColorSchemeService
{
    /// <summary>Gets the selected color scheme.</summary>
    ColorSchemeDefinition Current { get; }

    /// <summary>Gets the identifier of the selected color scheme.</summary>
    string CurrentId { get; }

    /// <summary>Selects and persists a color scheme.</summary>
    /// <param name="schemeId">The scheme identifier.</param>
    void SetScheme(string schemeId);
}

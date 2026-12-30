namespace AddinManager.Theming.Abstractions;

/// <summary>Stores the theme mode choice and resolves it together with the system theme flag.</summary>
public interface IThemeService
{
    /// <summary>Gets the selected theme mode.</summary>
    AppTheme Theme { get; }

    /// <summary>Gets whether the resolved mode is dark.</summary>
    bool IsDark { get; }

    /// <summary>Selects and persists the theme mode.</summary>
    /// <param name="theme">The theme mode.</param>
    void SetTheme(AppTheme theme);
}

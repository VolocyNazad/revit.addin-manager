namespace AddinManager.Theming;

/// <summary>One named color scheme with a light and a dark palette.</summary>
/// <param name="Id">The stable scheme identifier stored in settings.</param>
/// <param name="DisplayName">The canonical English name used as a fallback.</param>
/// <param name="Light">The light palette used when the theme mode is light.</param>
/// <param name="Dark">The dark palette used when the theme mode is dark.</param>
public sealed record ColorSchemeDefinition(
    string Id,
    string DisplayName,
    ColorSchemePalette Light,
    ColorSchemePalette Dark)
{
    /// <summary>Resolves the palette for the requested dark/light mode.</summary>
    /// <param name="dark">Whether the dark palette is required.</param>
    /// <returns>The palette to apply.</returns>
    public ColorSchemePalette Resolve(bool dark) => dark ? Dark : Light;
}

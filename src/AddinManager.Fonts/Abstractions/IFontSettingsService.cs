namespace AddinManager.Fonts.Abstractions;

/// <summary>Stores the font families used by the interface and code blocks.</summary>
public interface IFontSettingsService
{
    /// <summary>Gets the interface font family name.</summary>
    string InterfaceFont { get; }

    /// <summary>Gets the code font family name.</summary>
    string CodeFont { get; }

    /// <summary>Sets and persists the interface font family.</summary>
    /// <param name="fontFamily">The font family name.</param>
    void SetInterfaceFont(string fontFamily);

    /// <summary>Sets and persists the code font family.</summary>
    /// <param name="fontFamily">The font family name.</param>
    void SetCodeFont(string fontFamily);
}

using CommunityToolkit.Mvvm.ComponentModel;

namespace AddinManager.Launcher.ViewModels;

/// <summary>One row in the color scheme picker with its preview swatch and selection state.</summary>
public sealed partial class ColorSchemeOptionViewModel : ObservableObject
{
    /// <summary>Creates a picker row for one color scheme.</summary>
    /// <param name="id">The scheme identifier.</param>
    /// <param name="name">The localized scheme display name.</param>
    /// <param name="previewBackground">The preview tile background color.</param>
    /// <param name="previewAccent">The preview accent strip color.</param>
    /// <param name="isSelected">Whether this scheme is currently selected.</param>
    public ColorSchemeOptionViewModel(
        string id,
        string name,
        string previewBackground,
        string previewAccent,
        bool isSelected)
    {
        Id = id;
        _previewBackground = previewBackground;
        _previewAccent = previewAccent;
        _name = name;
        _isSelected = isSelected;
    }

    /// <summary>Gets the scheme identifier.</summary>
    public string Id { get; }

    /// <summary>Gets or sets the preview tile background color for the current mode.</summary>
    [ObservableProperty]
    private string _previewBackground;

    /// <summary>Gets or sets the preview accent strip color for the current mode.</summary>
    [ObservableProperty]
    private string _previewAccent;

    /// <summary>Gets or sets the localized scheme display name.</summary>
    [ObservableProperty]
    private string _name;

    /// <summary>Gets or sets whether this scheme is currently selected.</summary>
    [ObservableProperty]
    private bool _isSelected;
}

namespace AddinManager.Launcher.ViewModels;

/// <summary>One installed font family row in the font picker.</summary>
/// <param name="Name">The font family name.</param>
/// <param name="IsSelected">Whether this font is currently selected for the active font target.</param>
public sealed record FontOptionViewModel(string Name, bool IsSelected);

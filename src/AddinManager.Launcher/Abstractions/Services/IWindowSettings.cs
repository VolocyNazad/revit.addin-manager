using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>
/// Stores the launcher layout, editor mode, split fractions and window bounds between launches.
/// </summary>
public interface IWindowSettings
{
    /// <summary>Gets or sets the main layout.</summary>
    MainLayout MainLayout { get; set; }

    /// <summary>Gets or sets the editor mode.</summary>
    EditorMode EditorMode { get; set; }

    /// <summary>Gets or sets the files/editor split fraction.</summary>
    double ListFraction { get; set; }

    /// <summary>Gets or sets the entries/detail split fraction.</summary>
    double EntriesFraction { get; set; }

    /// <summary>Gets or sets the restored window width.</summary>
    double WindowWidth { get; set; }

    /// <summary>Gets or sets the restored window height.</summary>
    double WindowHeight { get; set; }

    /// <summary>Gets or sets whether the window was maximized.</summary>
    bool IsWindowMaximized { get; set; }
}

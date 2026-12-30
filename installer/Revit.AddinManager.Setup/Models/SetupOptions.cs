namespace Revit.AddinManager.Setup.Models;

/// <summary>The choices passed to one installation run.</summary>
/// <param name="InstallDirectory">The target directory passed to the MSI.</param>
/// <param name="DesktopShortcut">Whether to create a desktop shortcut.</param>
/// <param name="StartMenuShortcut">Whether to create a Start menu shortcut.</param>
/// <param name="LaunchAfterInstall">Whether to start the launcher after a successful install.</param>
/// <param name="MsiPath">An explicit MSI path, or <see langword="null"/> for the embedded payload.</param>
public sealed record SetupOptions(
    string InstallDirectory,
    bool DesktopShortcut,
    bool StartMenuShortcut,
    bool LaunchAfterInstall,
    string? MsiPath);

namespace Revit.AddinManager.Setup.Models;

/// <summary>The values passed to one msiexec installation.</summary>
/// <param name="MsiPath">The MSI file path.</param>
/// <param name="LogPath">The verbose msiexec log path.</param>
/// <param name="InstallDirectory">The target directory.</param>
/// <param name="DesktopShortcut">Whether to create a desktop shortcut.</param>
/// <param name="StartMenuShortcut">Whether to create a Start menu shortcut.</param>
public sealed record MsiInstallOptions(
    string MsiPath,
    string LogPath,
    string InstallDirectory,
    bool DesktopShortcut,
    bool StartMenuShortcut);

/// <summary>The raw result of one msiexec process.</summary>
/// <param name="Outcome">The mapped outcome.</param>
/// <param name="ExitCode">The process exit code.</param>
public sealed record MsiInstallResult(InstallOutcome Outcome, int ExitCode);

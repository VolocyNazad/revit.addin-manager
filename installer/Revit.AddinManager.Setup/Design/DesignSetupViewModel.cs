using Revit.AddinManager.Setup.ViewModels;

namespace Revit.AddinManager.Setup.Design;

/// <summary>Design-time data for the setup window preview.</summary>
public sealed class DesignSetupViewModel
{
    /// <summary>Gets the step shown in the designer.</summary>
    public SetupStep Step { get; } = SetupStep.Welcome;

    /// <summary>Gets the welcome page subtitle.</summary>
    public string Subtitle { get; } = "Version 1.0.0 · Pre-launch manager for Autodesk Revit .addin manifests.";

    /// <summary>Gets the installation directory.</summary>
    public string InstallDirectory { get; } = @"C:\Program Files\VolocyNazad\Revit.AddinManager";

    /// <summary>Gets the desktop shortcut choice.</summary>
    public bool DesktopShortcut { get; set; } = true;

    /// <summary>Gets the Start menu shortcut choice.</summary>
    public bool StartMenuShortcut { get; set; } = true;

    /// <summary>Gets the launch-after-install choice.</summary>
    public bool LaunchAfterInstall { get; set; } = true;

    /// <summary>Gets the progress status text.</summary>
    public string StatusText { get; } = "Installing files...";

    /// <summary>Gets the failure message.</summary>
    public string ErrorMessage { get; } = "The installer exited with code 1603. See the setup log for details.";

    /// <summary>Gets the setup log path.</summary>
    public string LogPath { get; } = @"C:\Users\User\AppData\Local\Volocy\Revit.AddinManager\logs\setup.log";

    /// <summary>Gets whether the welcome page is visible.</summary>
    public bool IsWelcome => true;

    /// <summary>Gets whether the progress page is visible.</summary>
    public bool IsInstalling => false;

    /// <summary>Gets whether the success page is visible.</summary>
    public bool IsFinished => false;

    /// <summary>Gets whether the failure page is visible.</summary>
    public bool IsFailed => false;

    /// <summary>Gets whether closing is allowed.</summary>
    public bool CanClose => true;
}

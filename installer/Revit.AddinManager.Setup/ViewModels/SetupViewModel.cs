using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.ViewModels;

/// <summary>The state and commands of the setup window.</summary>
public partial class SetupViewModel : ObservableObject
{
    private readonly ISetupService _setupService;
    private readonly ILauncherProcessLauncher _launcher;
    private readonly ISetupLog _log;
    private readonly string? _msiPath;

    /// <summary>Creates the view model for one installation run.</summary>
    /// <param name="setupService">Runs the installation.</param>
    /// <param name="launcher">Starts the installed launcher.</param>
    /// <param name="log">The setup log.</param>
    /// <param name="options">The choices to show initially.</param>
    public SetupViewModel(
        ISetupService setupService,
        ILauncherProcessLauncher launcher,
        ISetupLog log,
        SetupOptions options)
    {
        _setupService = setupService;
        _launcher = launcher;
        _log = log;
        _msiPath = options.MsiPath;
        InstallDirectory = options.InstallDirectory;
        _desktopShortcut = options.DesktopShortcut;
        _startMenuShortcut = options.StartMenuShortcut;
        _launchAfterInstall = options.LaunchAfterInstall;
    }

    /// <summary>Raised when the window should close.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Gets the setup product version.</summary>
    public string VersionText => SetupInfo.Version;

    /// <summary>Gets the welcome page subtitle.</summary>
    public string Subtitle => string.Format(SetupStrings.Get("SubtitleFormat"), VersionText);

    /// <summary>Gets the installation directory passed to the MSI.</summary>
    public string InstallDirectory { get; }

    /// <summary>Gets the setup log path shown on the failure page.</summary>
    public string LogPath => _log.Path;

    /// <summary>Gets whether closing the window is allowed; the installation page cannot be cancelled.</summary>
    public bool CanClose => Step != SetupStep.Installing;

    /// <summary>Gets whether the welcome page is visible.</summary>
    public bool IsWelcome => Step == SetupStep.Welcome;

    /// <summary>Gets whether the progress page is visible.</summary>
    public bool IsInstalling => Step == SetupStep.Installing;

    /// <summary>Gets whether the success page is visible.</summary>
    public bool IsFinished => Step == SetupStep.Finished;

    /// <summary>Gets whether the failure page is visible.</summary>
    public bool IsFailed => Step == SetupStep.Failed;

    [ObservableProperty]
    private SetupStep _step = SetupStep.Welcome;

    [ObservableProperty]
    private bool _desktopShortcut;

    [ObservableProperty]
    private bool _startMenuShortcut;

    [ObservableProperty]
    private bool _launchAfterInstall;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>Starts the installation and switches to the success or failure page.</summary>
    [RelayCommand]
    private async Task InstallAsync()
    {
        Step = SetupStep.Installing;
        StatusText = SetupStrings.Get("StatusPreparing");
        Progress<string> progress = new(text => StatusText = text);
        SetupOptions options = new(InstallDirectory, DesktopShortcut, StartMenuShortcut, LaunchAfterInstall, _msiPath);
        try
        {
            InstallResult result = await _setupService.InstallAsync(options, progress, CancellationToken.None);
            if (result.Outcome is InstallOutcome.Success or InstallOutcome.SuccessRebootRequired)
            {
                Step = SetupStep.Finished;
                return;
            }

            ErrorMessage = result.ErrorMessage ?? SetupStrings.Get("SetupFailedFormat");
            Step = SetupStep.Failed;
        }
        catch (Exception exception)
        {
            _log.Error($"Setup failed: {exception}");
            ErrorMessage = exception.Message;
            Step = SetupStep.Failed;
        }
    }

    /// <summary>Finishes the wizard, optionally starting the launcher.</summary>
    [RelayCommand]
    private void Finish()
    {
        if (LaunchAfterInstall)
        {
            try
            {
                _launcher.Launch(InstallDirectory);
            }
            catch (Exception exception)
            {
                _log.Error($"The launcher could not be started: {exception}");
            }
        }

        CloseRequested?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Closes the window without launching the application.</summary>
    [RelayCommand(CanExecute = nameof(CanClose))]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);

    partial void OnStepChanged(SetupStep value)
    {
        OnPropertyChanged(nameof(IsWelcome));
        OnPropertyChanged(nameof(IsInstalling));
        OnPropertyChanged(nameof(IsFinished));
        OnPropertyChanged(nameof(IsFailed));
        OnPropertyChanged(nameof(CanClose));
        CancelCommand.NotifyCanExecuteChanged();
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.ViewModels;

/// <summary>Состояние и команды окна установщика.</summary>
public partial class SetupViewModel : ObservableObject
{
    private readonly ISetupService _setupService;
    private readonly ILauncherProcessLauncher _launcher;
    private readonly ISetupLog _log;
    private readonly string? _msiPath;

    /// <summary>Создаёт модель представления для одного запуска установки.</summary>
    /// <param name="setupService">Выполняет установку.</param>
    /// <param name="launcher">Запускает установленный лаунчер.</param>
    /// <param name="log">Журнал установщика.</param>
    /// <param name="options">Выборы, отображаемые изначально.</param>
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

    /// <summary>Возникает, когда окно должно закрыться.</summary>
    public event EventHandler? CloseRequested;

    /// <summary>Получает версию продукта установщика.</summary>
    public string VersionText => SetupInfo.Version;

    /// <summary>Получает подзаголовок страницы приветствия.</summary>
    public string Subtitle => string.Format(SetupStrings.Get("SubtitleFormat"), VersionText);

    /// <summary>Получает каталог установки, передаваемый MSI-пакету.</summary>
    public string InstallDirectory { get; }

    /// <summary>Получает путь к журналу установщика, отображаемый на странице ошибки.</summary>
    public string LogPath => _log.Path;

    /// <summary>Получает, разрешено ли закрытие окна; страницу установки нельзя отменить.</summary>
    public bool CanClose => Step != SetupStep.Installing;

    /// <summary>Получает, видна ли страница приветствия.</summary>
    public bool IsWelcome => Step == SetupStep.Welcome;

    /// <summary>Получает, видна ли страница выполнения.</summary>
    public bool IsInstalling => Step == SetupStep.Installing;

    /// <summary>Получает, видна ли страница успешного завершения.</summary>
    public bool IsFinished => Step == SetupStep.Finished;

    /// <summary>Получает, видна ли страница ошибки.</summary>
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

    /// <summary>Запускает установку и переключается на страницу успешного завершения или ошибки.</summary>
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

    /// <summary>Завершает мастер, при необходимости запуская лаунчер.</summary>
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

    /// <summary>Закрывает окно без запуска приложения.</summary>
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

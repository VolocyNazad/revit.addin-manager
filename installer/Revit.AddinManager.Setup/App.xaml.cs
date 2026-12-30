using AddinManager.Core.Abstractions;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Models;
using Revit.AddinManager.Setup.Services;
using Revit.AddinManager.Setup.ViewModels;

namespace Revit.AddinManager.Setup;

/// <summary>The setup application: composes services and runs the window or the silent path.</summary>
public partial class App
{
    private ServiceProvider? _services;

    private static string DefaultLogPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        ProductIdentity.CompanyDirectoryName,
        ProductIdentity.ProductDirectoryName,
        ProductIdentity.LogsFolderName,
        "setup.log");

    private static string DefaultInstallDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
        ProductIdentity.InstallVendor,
        ProductIdentity.ProductName);

    /// <inheritdoc />
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        SetupArguments arguments;
        try
        {
            arguments = SetupArguments.Parse(e.Args);
        }
        catch (ArgumentException exception)
        {
            new FileSetupLog(DefaultLogPath).Error(exception.Message);
            Shutdown(1);
            return;
        }

        string logPath = string.IsNullOrWhiteSpace(arguments.LogPath)
            ? DefaultLogPath
            : Path.GetFullPath(arguments.LogPath);
        ServiceCollection services = new();
        services.AddSingleton<ISetupLog>(new FileSetupLog(logPath));
        services.AddSingleton<IMsiPayloadProvider, MsiPayloadProvider>();
        services.AddSingleton<IRunningApplicationCloser, RunningApplicationCloser>();
        services.AddSingleton<IMsiInstaller, MsiInstaller>();
        services.AddSingleton<ISetupService, SetupService>();
        services.AddSingleton<ILauncherProcessLauncher, LauncherProcessLauncher>();
        _services = services.BuildServiceProvider();

        if (arguments.Silent)
        {
            Shutdown(RunSilent(arguments));
            return;
        }

        double scale = SetupAppearance.Apply();
        SetupViewModel viewModel = new(
            _services.GetRequiredService<ISetupService>(),
            _services.GetRequiredService<ILauncherProcessLauncher>(),
            _services.GetRequiredService<ISetupLog>(),
            CreateOptions(arguments, silent: false));
        MainWindow window = new() { DataContext = viewModel };
        if (Math.Abs(scale - 1.0) > 0.001)
        {
            window.Width *= scale;
            window.Height *= scale;
        }

        viewModel.CloseRequested += (_, _) => window.Close();
        MainWindow = window;
        window.Show();
    }

    /// <inheritdoc />
    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        _services = null;
        base.OnExit(e);
    }

    private int RunSilent(SetupArguments arguments)
    {
        IServiceProvider provider = _services!;
        ISetupService setupService = provider.GetRequiredService<ISetupService>();
        ISetupLog log = provider.GetRequiredService<ISetupLog>();
        SetupOptions options = CreateOptions(arguments, silent: true);
        try
        {
            InstallResult result = setupService.InstallAsync(options, null, CancellationToken.None).GetAwaiter().GetResult();
            if (result.Outcome is not (InstallOutcome.Success or InstallOutcome.SuccessRebootRequired))
                return 1;

            if (options.LaunchAfterInstall)
                provider.GetRequiredService<ILauncherProcessLauncher>().Launch(options.InstallDirectory);

            return 0;
        }
        catch (Exception exception)
        {
            log.Error($"Setup failed: {exception}");
            return 1;
        }
    }

    private static SetupOptions CreateOptions(SetupArguments arguments, bool silent)
    {
        string installDirectory = string.IsNullOrWhiteSpace(arguments.InstallDirectory)
            ? DefaultInstallDirectory
            : Path.GetFullPath(arguments.InstallDirectory);
        bool desktopShortcut = arguments.DesktopShortcut ?? !silent;
        bool startMenuShortcut = arguments.StartMenuShortcut ?? true;
        bool launchAfterInstall = silent ? arguments.Launch : true;
        return new SetupOptions(
            installDirectory,
            desktopShortcut,
            startMenuShortcut,
            launchAfterInstall,
            arguments.MsiPath);
    }
}


using Revit.AddinManager.Setup.Models;
using Revit.AddinManager.Setup.ViewModels;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class SetupViewModelTests
{
    private static readonly SetupOptions Options = new(
        @"C:\Program Files\VolocyNazad\Revit.AddinManager",
        DesktopShortcut: true,
        StartMenuShortcut: true,
        LaunchAfterInstall: true,
        MsiPath: @"C:\Payload\app.msi");

    [Fact]
    public async Task Install_Success_MovesToFinishedAndPassesEditedOptions()
    {
        var service = new FakeSetupService
        {
            OnInstall = progress => progress?.Report("Installing..."),
        };
        var viewModel = new SetupViewModel(service, new FakeLauncherProcessLauncher(), new FakeSetupLog(), Options);
        var statusReported = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(SetupViewModel.StatusText) && viewModel.StatusText == "Installing...")
                statusReported.TrySetResult();
        };
        viewModel.DesktopShortcut = false;
        viewModel.StartMenuShortcut = false;
        viewModel.LaunchAfterInstall = false;

        await viewModel.InstallCommand.ExecuteAsync(null);
        await statusReported.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        SetupOptions passed = Assert.Single(service.Options);
        Assert.Equal(Options.InstallDirectory, passed.InstallDirectory);
        Assert.False(passed.DesktopShortcut);
        Assert.False(passed.StartMenuShortcut);
        Assert.False(passed.LaunchAfterInstall);
        Assert.Equal(Options.MsiPath, passed.MsiPath);
        Assert.Equal(SetupStep.Finished, viewModel.Step);
        Assert.True(viewModel.IsFinished);
        Assert.False(viewModel.IsInstalling);
        Assert.True(viewModel.CanClose);
        Assert.Equal("Installing...", viewModel.StatusText);
    }

    [Fact]
    public async Task Install_FailedResult_MovesToFailedWithMessage()
    {
        var service = new FakeSetupService
        {
            Result = new InstallResult(InstallOutcome.Failed, 1603, "MSI failed"),
        };
        var viewModel = new SetupViewModel(service, new FakeLauncherProcessLauncher(), new FakeSetupLog(), Options);

        await viewModel.InstallCommand.ExecuteAsync(null);

        Assert.Equal(SetupStep.Failed, viewModel.Step);
        Assert.True(viewModel.IsFailed);
        Assert.Equal("MSI failed", viewModel.ErrorMessage);
    }

    [Fact]
    public async Task Install_FailedResultWithoutMessage_UsesFallbackError()
    {
        var service = new FakeSetupService { Result = new InstallResult(InstallOutcome.Canceled, 1602) };
        var viewModel = new SetupViewModel(service, new FakeLauncherProcessLauncher(), new FakeSetupLog(), Options);

        await viewModel.InstallCommand.ExecuteAsync(null);

        Assert.Equal(SetupStep.Failed, viewModel.Step);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
    }

    [Fact]
    public async Task Install_Exception_MovesToFailedAndLogsError()
    {
        var log = new FakeSetupLog();
        var service = new FakeSetupService { Exception = new InvalidOperationException("kaboom") };
        var viewModel = new SetupViewModel(service, new FakeLauncherProcessLauncher(), log, Options);

        await viewModel.InstallCommand.ExecuteAsync(null);

        Assert.Equal(SetupStep.Failed, viewModel.Step);
        Assert.Equal("kaboom", viewModel.ErrorMessage);
        Assert.Contains(log.ErrorMessages, message => message.Contains("kaboom", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Install_DuringExecution_CancelIsDisabledUntilFinished()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new FakeSetupService { Gate = gate };
        var viewModel = new SetupViewModel(service, new FakeLauncherProcessLauncher(), new FakeSetupLog(), Options);

        Task installTask = viewModel.InstallCommand.ExecuteAsync(null);

        Assert.Equal(SetupStep.Installing, viewModel.Step);
        Assert.True(viewModel.IsInstalling);
        Assert.False(viewModel.CanClose);
        Assert.False(viewModel.CancelCommand.CanExecute(null));

        gate.SetResult();
        await installTask;

        Assert.Equal(SetupStep.Finished, viewModel.Step);
        Assert.True(viewModel.CanClose);
        Assert.True(viewModel.CancelCommand.CanExecute(null));
    }

    [Fact]
    public void Finish_LaunchesWhenRequestedAndRaisesClose()
    {
        var launcher = new FakeLauncherProcessLauncher();
        var viewModel = new SetupViewModel(
            new FakeSetupService(),
            launcher,
            new FakeSetupLog(),
            Options with { LaunchAfterInstall = true });
        var closed = false;
        viewModel.CloseRequested += (_, _) => closed = true;

        viewModel.FinishCommand.Execute(null);

        Assert.Equal([Options.InstallDirectory], launcher.LaunchedDirectories);
        Assert.True(closed);
    }

    [Fact]
    public void Finish_DoesNotLaunchWhenNotRequested()
    {
        var launcher = new FakeLauncherProcessLauncher();
        var viewModel = new SetupViewModel(
            new FakeSetupService(),
            launcher,
            new FakeSetupLog(),
            Options with { LaunchAfterInstall = false });
        var closed = false;
        viewModel.CloseRequested += (_, _) => closed = true;

        viewModel.FinishCommand.Execute(null);

        Assert.Empty(launcher.LaunchedDirectories);
        Assert.True(closed);
    }

    [Fact]
    public void Finish_LaunchFailure_IsLoggedAndStillCloses()
    {
        var log = new FakeSetupLog();
        var launcher = new FakeLauncherProcessLauncher { Exception = new InvalidOperationException("launch failed") };
        var viewModel = new SetupViewModel(new FakeSetupService(), launcher, log, Options);
        var closed = false;
        viewModel.CloseRequested += (_, _) => closed = true;

        viewModel.FinishCommand.Execute(null);

        Assert.True(closed);
        Assert.Contains(log.ErrorMessages, message => message.Contains("launch failed", StringComparison.Ordinal));
    }

    [Fact]
    public void Cancel_RaisesClose()
    {
        var viewModel = new SetupViewModel(
            new FakeSetupService(),
            new FakeLauncherProcessLauncher(),
            new FakeSetupLog(),
            Options);
        var closed = false;
        viewModel.CloseRequested += (_, _) => closed = true;

        viewModel.CancelCommand.Execute(null);

        Assert.True(closed);
    }
}

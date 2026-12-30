using System.IO;
using Revit.AddinManager.Setup.Models;
using Revit.AddinManager.Setup.Services;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class SetupServiceTests
{
    private static readonly SetupOptions Options = new(
        @"C:\Program Files\VolocyNazad\Revit.AddinManager",
        DesktopShortcut: true,
        StartMenuShortcut: false,
        LaunchAfterInstall: true,
        MsiPath: @"C:\Payload\external.msi");

    [Fact]
    public async Task Install_RunsPayloadThenCloserThenMsiAndReturnsSuccess()
    {
        var order = new List<string>();
        var payloadProvider = new FakeMsiPayloadProvider { OnAcquire = () => order.Add("payload") };
        var closer = new FakeRunningApplicationCloser { OnClose = () => order.Add("close") };
        var installer = new FakeMsiInstaller { OnInstall = () => order.Add("msi") };
        var log = new FakeSetupLog();
        var service = new SetupService(payloadProvider, closer, installer, log);
        var progressMessages = new List<string>();
        var progress = new SynchronousProgress(progressMessages);

        InstallResult result = await service.InstallAsync(Options, progress, TestContext.Current.CancellationToken);

        Assert.Equal(InstallOutcome.Success, result.Outcome);
        Assert.Equal(0, result.ExitCode);
        Assert.Null(result.ErrorMessage);
        Assert.Equal([@"C:\Payload\external.msi"], payloadProvider.RequestedPaths);
        Assert.Equal(["payload", "close", "msi"], order);
        Assert.Equal(
            new MsiInstallOptions(
                @"C:\Payload\app.msi",
                @"C:\Logs\setup.msi.log",
                Options.InstallDirectory,
                DesktopShortcut: true,
                StartMenuShortcut: false),
            Assert.Single(installer.Options));
        Assert.Equal(3, progressMessages.Count);
        Assert.Empty(log.ErrorMessages);
        Assert.Contains(log.InfoMessages, message => message.Contains("Installation completed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Install_SuccessRebootRequired_IsSuccessful()
    {
        var installer = new FakeMsiInstaller { Result = new MsiInstallResult(InstallOutcome.SuccessRebootRequired, 3010) };
        var service = new SetupService(
            new FakeMsiPayloadProvider(),
            new FakeRunningApplicationCloser(),
            installer,
            new FakeSetupLog());

        InstallResult result = await service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken);

        Assert.Equal(InstallOutcome.SuccessRebootRequired, result.Outcome);
        Assert.Equal(3010, result.ExitCode);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task Install_Canceled_ReturnsCanceledResultAndLogsError()
    {
        var installer = new FakeMsiInstaller { Result = new MsiInstallResult(InstallOutcome.Canceled, 1602) };
        var log = new FakeSetupLog();
        var service = new SetupService(
            new FakeMsiPayloadProvider(),
            new FakeRunningApplicationCloser(),
            installer,
            log);

        InstallResult result = await service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken);

        Assert.Equal(InstallOutcome.Canceled, result.Outcome);
        Assert.Equal(1602, result.ExitCode);
        Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
        Assert.Single(log.ErrorMessages);
    }

    [Fact]
    public async Task Install_Failed_IncludesExitCodeInErrorAndLogsError()
    {
        var installer = new FakeMsiInstaller { Result = new MsiInstallResult(InstallOutcome.Failed, 1603) };
        var log = new FakeSetupLog();
        var service = new SetupService(
            new FakeMsiPayloadProvider(),
            new FakeRunningApplicationCloser(),
            installer,
            log);

        InstallResult result = await service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken);

        Assert.Equal(InstallOutcome.Failed, result.Outcome);
        Assert.Equal(1603, result.ExitCode);
        Assert.Contains("1603", result.ErrorMessage, StringComparison.Ordinal);
        Assert.Single(log.ErrorMessages);
    }

    [Fact]
    public async Task Install_PayloadFailure_DoesNotCloseLauncherOrRunMsi()
    {
        var payloadProvider = new FakeMsiPayloadProvider { Exception = new FileNotFoundException("missing") };
        var closer = new FakeRunningApplicationCloser();
        var installer = new FakeMsiInstaller();
        var service = new SetupService(payloadProvider, closer, installer, new FakeSetupLog());

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken));

        Assert.Empty(closer.Calls);
        Assert.Empty(installer.Options);
    }

    [Fact]
    public async Task Install_CloserFailure_DoesNotRunMsi()
    {
        var closer = new FakeRunningApplicationCloser { Exception = new InvalidOperationException("close failed") };
        var installer = new FakeMsiInstaller();
        var service = new SetupService(new FakeMsiPayloadProvider(), closer, installer, new FakeSetupLog());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken));

        Assert.Empty(installer.Options);
    }

    [Fact]
    public async Task Install_DisposesPayloadTemporaryDirectory()
    {
        string temporaryDirectory = Path.Combine(
            Path.GetTempPath(),
            "AddinManager-setup-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporaryDirectory);
        string msiPath = Path.Combine(temporaryDirectory, "app.msi");
        await File.WriteAllBytesAsync(msiPath, [1, 2, 3], TestContext.Current.CancellationToken);
        var payloadProvider = new FakeMsiPayloadProvider
        {
            Payload = new MsiPayload(msiPath, temporaryDirectory),
        };
        var service = new SetupService(
            payloadProvider,
            new FakeRunningApplicationCloser(),
            new FakeMsiInstaller(),
            new FakeSetupLog());

        await service.InstallAsync(Options, progress: null, TestContext.Current.CancellationToken);

        Assert.False(Directory.Exists(temporaryDirectory));
    }

    private sealed class SynchronousProgress(List<string> messages) : IProgress<string>
    {
        public void Report(string value) => messages.Add(value);
    }
}

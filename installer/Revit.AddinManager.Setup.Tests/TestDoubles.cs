using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Tests;

internal sealed class FakeMsiPayloadProvider : IMsiPayloadProvider
{
    public List<string?> RequestedPaths { get; } = [];
    public MsiPayload Payload { get; set; } = new(@"C:\Payload\app.msi", temporaryDirectory: null);
    public Exception? Exception { get; set; }
    public Action? OnAcquire { get; set; }

    public Task<MsiPayload> AcquireAsync(string? explicitMsiPath, CancellationToken cancellationToken)
    {
        RequestedPaths.Add(explicitMsiPath);
        OnAcquire?.Invoke();
        if (Exception is not null)
            return Task.FromException<MsiPayload>(Exception);
        return Task.FromResult(Payload);
    }
}

internal sealed class FakeRunningApplicationCloser : IRunningApplicationCloser
{
    public List<string> Calls { get; } = [];
    public Exception? Exception { get; set; }
    public Action? OnClose { get; set; }

    public Task CloseAsync(CancellationToken cancellationToken)
    {
        Calls.Add(nameof(CloseAsync));
        OnClose?.Invoke();
        if (Exception is not null)
            return Task.FromException(Exception);
        return Task.CompletedTask;
    }
}

internal sealed class FakeMsiInstaller : IMsiInstaller
{
    public List<MsiInstallOptions> Options { get; } = [];
    public MsiInstallResult Result { get; set; } = new(InstallOutcome.Success, 0);
    public Exception? Exception { get; set; }
    public Action? OnInstall { get; set; }

    public Task<MsiInstallResult> InstallAsync(MsiInstallOptions options, CancellationToken cancellationToken)
    {
        Options.Add(options);
        OnInstall?.Invoke();
        if (Exception is not null)
            return Task.FromException<MsiInstallResult>(Exception);
        return Task.FromResult(Result);
    }
}

internal sealed class FakeSetupLog : ISetupLog
{
    public string Path { get; set; } = @"C:\Logs\setup.log";
    public List<string> InfoMessages { get; } = [];
    public List<string> ErrorMessages { get; } = [];

    public void Info(string message) => InfoMessages.Add(message);

    public void Error(string message) => ErrorMessages.Add(message);
}

internal sealed class FakeLauncherProcessLauncher : ILauncherProcessLauncher
{
    public List<string> LaunchedDirectories { get; } = [];
    public Exception? Exception { get; set; }

    public void Launch(string installDirectory)
    {
        if (Exception is not null)
            throw Exception;
        LaunchedDirectories.Add(installDirectory);
    }
}

internal sealed class FakeSetupService : ISetupService
{
    public List<SetupOptions> Options { get; } = [];
    public InstallResult Result { get; set; } = new(InstallOutcome.Success, 0);
    public Exception? Exception { get; set; }
    public TaskCompletionSource? Gate { get; set; }
    public Action<IProgress<string>?>? OnInstall { get; set; }

    public async Task<InstallResult> InstallAsync(
        SetupOptions options,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        Options.Add(options);
        OnInstall?.Invoke(progress);
        if (Gate is not null)
            await Gate.Task.WaitAsync(cancellationToken);
        if (Exception is not null)
            throw Exception;
        return Result;
    }
}

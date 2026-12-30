using AddinManager.Core.Abstractions;
using System.Globalization;
using System.IO;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Coordinates payload extraction, closing the launcher and running the MSI.</summary>
public sealed class SetupService(
    IMsiPayloadProvider payloadProvider,
    IRunningApplicationCloser runningApplicationCloser,
    IMsiInstaller msiInstaller,
    ISetupLog log) : ISetupService
{
    /// <inheritdoc />
    public async Task<InstallResult> InstallAsync(
        SetupOptions options,
        IProgress<string>? progress,
        CancellationToken cancellationToken)
    {
        log.Info($"Installing {ProductIdentity.DisplayName} {SetupInfo.Version} into '{options.InstallDirectory}'.");
        progress?.Report(SetupStrings.Get("StatusPreparing"));
        using MsiPayload payload = await payloadProvider.AcquireAsync(options.MsiPath, cancellationToken);

        progress?.Report(SetupStrings.Get("StatusClosing"));
        await runningApplicationCloser.CloseAsync(cancellationToken);

        progress?.Report(SetupStrings.Get("StatusInstalling"));
        string msiLogPath = Path.ChangeExtension(log.Path, ".msi.log");
        MsiInstallResult msiResult = await msiInstaller.InstallAsync(
            new MsiInstallOptions(
                payload.MsiPath,
                msiLogPath,
                options.InstallDirectory,
                options.DesktopShortcut,
                options.StartMenuShortcut),
            cancellationToken);

        if (msiResult.Outcome is InstallOutcome.Success or InstallOutcome.SuccessRebootRequired)
        {
            log.Info("Installation completed successfully.");
            return new InstallResult(msiResult.Outcome, msiResult.ExitCode);
        }

        string message = msiResult.Outcome == InstallOutcome.Canceled
            ? SetupStrings.Get("InstallCancelled")
            : string.Format(
                CultureInfo.InvariantCulture,
                SetupStrings.Get("InstallErrorExitCodeFormat"),
                msiResult.ExitCode);
        log.Error(message);
        return new InstallResult(msiResult.Outcome, msiResult.ExitCode, message);
    }
}


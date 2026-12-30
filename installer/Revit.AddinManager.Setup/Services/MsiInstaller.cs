using System.Diagnostics;
using System.Globalization;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;
using Revit.AddinManager.Setup.Models;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Runs msiexec silently for the Revit.AddinManager MSI.</summary>
public sealed class MsiInstaller(ISetupLog log) : IMsiInstaller
{
    private const int SuccessExitCode = 0;
    private const int SuccessRebootRequiredExitCode = 3010;
    private const int RebootInitiatedExitCode = 1641;
    private const int CancelledExitCode = 1602;

    /// <summary>Builds the msiexec command line for the supplied options.</summary>
    /// <param name="options">The installation options.</param>
    /// <returns>The arguments passed to msiexec.</returns>
    public static string BuildArguments(MsiInstallOptions options)
    {
        List<string> arguments =
        [
            "/i", Quote(options.MsiPath),
            "/qn",
            "/norestart",
            "/l*v", Quote(options.LogPath),
            $"DESKTOPSHORTCUT={(options.DesktopShortcut ? 1 : 0)}",
            $"STARTMENUSHORTCUT={(options.StartMenuShortcut ? 1 : 0)}",
        ];

        if (!string.IsNullOrWhiteSpace(options.InstallDirectory))
            arguments.Add($"INSTALLDIR={Quote(options.InstallDirectory)}");

        return string.Join(' ', arguments);
    }

    /// <inheritdoc />
    public async Task<MsiInstallResult> InstallAsync(MsiInstallOptions options, CancellationToken cancellationToken)
    {
        string arguments = BuildArguments(options);
        log.Info($"msiexec {arguments}");

        ProcessStartInfo startInfo = new("msiexec.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            Arguments = arguments,
        };

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException(SetupStrings.Get("MsiexecStartError"));
        await process.WaitForExitAsync(cancellationToken);
        int exitCode = process.ExitCode;
        log.Info($"msiexec exited with code {exitCode.ToString(CultureInfo.InvariantCulture)}.");
        return new MsiInstallResult(MapExitCode(exitCode), exitCode);
    }

    internal static InstallOutcome MapExitCode(int exitCode) => exitCode switch
    {
        SuccessExitCode => InstallOutcome.Success,
        SuccessRebootRequiredExitCode or RebootInitiatedExitCode => InstallOutcome.SuccessRebootRequired,
        CancelledExitCode => InstallOutcome.Canceled,
        _ => InstallOutcome.Failed,
    };

    private static string Quote(string value) => $"\"{value.Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
}

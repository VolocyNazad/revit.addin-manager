using AddinManager.Core.Abstractions;
using System.Diagnostics;
using System.IO;
using Revit.AddinManager.Setup.Abstractions;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Starts the installed launcher executable.</summary>
public sealed class LauncherProcessLauncher(ISetupLog log) : ILauncherProcessLauncher
{
    /// <inheritdoc />
    public void Launch(string installDirectory)
    {
        string executable = Path.Combine(installDirectory, ProductIdentity.LauncherExecutableName);
        if (!File.Exists(executable))
            throw new FileNotFoundException($"The installed launcher was not found: '{executable}'.", executable);

        log.Info($"Starting '{executable}'.");
        Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
    }
}


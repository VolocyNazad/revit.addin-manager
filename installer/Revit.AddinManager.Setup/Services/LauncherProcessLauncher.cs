using AddinManager.Core.Abstractions;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Revit.AddinManager.Setup.Abstractions;
using Revit.AddinManager.Setup.Localization;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Запускает установленный исполняемый файл лаунчера.</summary>
public sealed class LauncherProcessLauncher(ISetupLog log) : ILauncherProcessLauncher
{
    /// <inheritdoc />
    public void Launch(string installDirectory)
    {
        string executable = Path.Combine(installDirectory, ProductIdentity.LauncherExecutableName);
        if (!File.Exists(executable))
            throw new FileNotFoundException(
                string.Format(CultureInfo.InvariantCulture, SetupStrings.Get("LauncherNotFoundFormat"), executable),
                executable);

        log.Info($"Starting '{executable}'.");
        Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
    }
}


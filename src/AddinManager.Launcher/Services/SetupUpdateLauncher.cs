using System.Diagnostics;
using System.IO;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.Services;

/// <summary>Тихо запускает скачанный установочный файл, чтобы он заменил лаунчер и запустил новую версию.</summary>
public sealed class SetupUpdateLauncher(ILogger<SetupUpdateLauncher> logger) : IUpdateLauncher
{
    /// <inheritdoc />
    public void Start(string setupPath)
    {
        if (!File.Exists(setupPath))
            throw new FileNotFoundException(UpdateStrings.Format("UpdateSetupNotFound", setupPath), setupPath);

        string logDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            ProductIdentity.CompanyDirectoryName,
            ProductIdentity.ProductDirectoryName,
            ProductIdentity.LogsFolderName);
        Directory.CreateDirectory(logDirectory);
        string logPath = Path.Combine(logDirectory, "update.log");
        string arguments = $"--silent --launch --log \"{logPath}\"";

        logger.LogInformation("Starting update setup {SetupPath}", setupPath);
        _ = Process.Start(new ProcessStartInfo(setupPath)
        {
            UseShellExecute = true,
            Arguments = arguments,
        }) ?? throw new InvalidOperationException(UpdateStrings.Get("UpdateSetupStartFailed"));
    }
}

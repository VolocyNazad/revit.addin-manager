using AddinManager.Core.Abstractions;
using System.Diagnostics;
using System.IO;
using Revit.AddinManager.Setup.Abstractions;

namespace Revit.AddinManager.Setup.Services;

/// <summary>Закрывает запущенные экземпляры лаунчера перед заменой его файлов MSI-пакетом.</summary>
public sealed class RunningApplicationCloser(ISetupLog log) : IRunningApplicationCloser
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromSeconds(10);
    private static readonly string ProcessName = Path.GetFileNameWithoutExtension(ProductIdentity.LauncherExecutableName);

    /// <inheritdoc />
    public async Task CloseAsync(CancellationToken cancellationToken)
    {
        Process[] processes = Process.GetProcessesByName(ProcessName);
        if (processes.Length == 0)
            return;

        log.Info($"Closing {processes.Length} running {ProductIdentity.DisplayName} process(es).");
        foreach (Process process in processes)
        {
            try
            {
                if (!process.HasExited)
                    process.CloseMainWindow();
            }
            catch (InvalidOperationException)
            {
                // The process exited between enumeration and the call.
            }
            finally
            {
                process.Dispose();
            }
        }

        Stopwatch stopwatch = Stopwatch.StartNew();
        while (stopwatch.Elapsed < GracePeriod)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Process.GetProcessesByName(ProcessName).Length == 0)
                return;

            await Task.Delay(250, cancellationToken);
        }

        foreach (Process process in Process.GetProcessesByName(ProcessName))
        {
            try
            {
                log.Info($"Ending {process.ProcessName} (PID {process.Id}).");
                process.Kill();
                process.WaitForExit(5000);
            }
            catch (InvalidOperationException)
            {
                // Already gone.
            }
            finally
            {
                process.Dispose();
            }
        }
    }
}


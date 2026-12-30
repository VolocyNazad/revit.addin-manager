using System.IO;
using System.Net.Http;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.Services;

/// <summary>Downloads the setup executable into the per-user updates folder and verifies its signature.</summary>
public sealed class SetupUpdateDownloader(
    HttpClient httpClient,
    IUpdatePackageVerifier packageVerifier,
    ILogger<SetupUpdateDownloader> logger,
    string updatesDirectory,
    bool allowUnsignedUpdates = false) : IUpdateDownloader
{
    private const int BufferSize = 81920;

    /// <inheritdoc />
    public async Task<string> DownloadAsync(
        string installerUrl,
        string version,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (!UpdateResultEvaluator.IsTrustedSetupAssetUrl(installerUrl, version))
            throw new InvalidOperationException("Untrusted update installer link.");

        string versionDirectory = Path.Combine(updatesDirectory, version);
        string destination = Path.Combine(versionDirectory, ProductIdentity.GetSetupAssetName(version));
        if (File.Exists(destination) && packageVerifier.Verify(destination))
        {
            progress?.Report(1);
            return destination;
        }

        if (allowUnsignedUpdates && File.Exists(destination))
        {
            logger.LogWarning(
                "Reusing unsigned cached update {Version} because AllowUnsignedUpdates is enabled",
                version);
            progress?.Report(1);
            return destination;
        }

        Directory.CreateDirectory(versionDirectory);
        string partialPath = destination + ".partial";
        try
        {
            logger.LogInformation("Downloading update {Version} from {Url}", version, installerUrl);
            using HttpResponseMessage response = await httpClient.GetAsync(
                installerUrl,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            response.EnsureSuccessStatusCode();

            long? contentLength = response.Content.Headers.ContentLength;
            await using (Stream source = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (FileStream target = new(
                partialPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                BufferSize,
                useAsync: true))
            {
                byte[] buffer = new byte[BufferSize];
                long downloaded = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    downloaded += read;
                    if (contentLength is > 0)
                        progress?.Report((double)downloaded / contentLength.Value);
                }
            }

            if (!packageVerifier.Verify(partialPath))
            {
                if (!allowUnsignedUpdates)
                {
                    logger.LogWarning("Downloaded update {Version} has no trusted signature", version);
                    throw new InvalidDataException("The downloaded update is not signed by a trusted publisher.");
                }

                // Временный режим до внедрения Authenticode-подписи: пользователь уже подтвердил
                // обновление в лаунчере, дальше его проверит UAC (предупреждение о неизвестном издателе).
                logger.LogWarning(
                    "Allowing unsigned update {Version} because AllowUnsignedUpdates is enabled",
                    version);
            }

            File.Move(partialPath, destination, overwrite: true);
            progress?.Report(1);
            logger.LogInformation("Update {Version} downloaded to {Path}", version, destination);
            return destination;
        }
        catch
        {
            TryDelete(partialPath);
            throw;
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (IOException)
        {
            // Best-effort cleanup; a stale partial file is overwritten on the next attempt.
        }
        catch (UnauthorizedAccessException)
        {
            // Same as above.
        }
    }
}

namespace AddinManager.Launcher.Abstractions.Services;

/// <summary>Downloads and verifies the setup executable of a newer release.</summary>
public interface IUpdateDownloader
{
    /// <summary>Downloads the trusted setup asset for the version and verifies its signature.</summary>
    /// <param name="installerUrl">The trusted setup download URL.</param>
    /// <param name="version">The release version without the leading <c>v</c>.</param>
    /// <param name="progress">Optional progress in the 0..1 range.</param>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <returns>The path of the verified local setup executable.</returns>
    Task<string> DownloadAsync(
        string installerUrl,
        string version,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);
}

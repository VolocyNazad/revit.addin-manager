using AddinManager.Launcher.Abstractions.Services;

namespace AddinManager.Launcher.Tests.TestDoubles;

/// <summary>Records update download requests and returns a configured result without touching the network.</summary>
public sealed class FakeUpdateDownloader : IUpdateDownloader
{
    /// <summary>Gets the requested installer URLs.</summary>
    public List<string> Urls { get; } = [];

    /// <summary>Gets the requested versions.</summary>
    public List<string> Versions { get; } = [];

    /// <summary>Gets or sets the path returned on success.</summary>
    public string Result { get; set; } = @"C:\updates\RevitAddinManager-Setup-1.2.3.exe";

    /// <summary>Gets or sets an optional exception thrown by the download.</summary>
    public Exception? Exception { get; set; }

    /// <inheritdoc />
    public Task<string> DownloadAsync(
        string installerUrl,
        string version,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        Urls.Add(installerUrl);
        Versions.Add(version);
        if (Exception is not null)
            return Task.FromException<string>(Exception);

        progress?.Report(1);
        return Task.FromResult(Result);
    }
}

using System.IO;
using System.Net;
using System.Net.Http;
using AddinManager.Core.Abstractions;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.Services;

public sealed class SetupUpdateDownloaderTests
{
    private const string Version = "1.2.3";
    private static readonly string TrustedUrl =
        ProductIdentity.ReleasesUrl + "/download/v1.2.3/" + ProductIdentity.GetSetupAssetName("1.2.3");

    [Fact]
    public async Task Downloads_verifies_and_moves_setup_into_version_directory()
    {
        using var directory = new TemporaryDirectory();
        var handler = new StubHandler([1, 2, 3, 4]);
        var verifier = new FakeVerifier { Result = true };
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            verifier,
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path);

        string path = await downloader.DownloadAsync(TrustedUrl, Version, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(Path.Combine(directory.Path, Version, ProductIdentity.GetSetupAssetName(Version)), path);
        Assert.True(File.Exists(path));
        Assert.Equal([1, 2, 3, 4], await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal([TrustedUrl], handler.RequestedUrls);
        Assert.Equal([path + ".partial"], verifier.VerifiedPaths);
    }

    [Fact]
    public async Task Rejects_download_without_trusted_signature_and_cleans_partial()
    {
        using var directory = new TemporaryDirectory();
        var handler = new StubHandler([1, 2, 3]);
        var verifier = new FakeVerifier { Result = false };
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            verifier,
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path);

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            downloader.DownloadAsync(TrustedUrl, Version, cancellationToken: TestContext.Current.CancellationToken));

        string versionDirectory = Path.Combine(directory.Path, Version);
        Assert.Empty(Directory.GetFiles(versionDirectory));
    }

    [Fact]
    public async Task Allows_unsigned_download_when_explicitly_enabled()
    {
        using var directory = new TemporaryDirectory();
        var handler = new StubHandler([1, 2, 3]);
        var verifier = new FakeVerifier { Result = false };
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            verifier,
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path,
            allowUnsignedUpdates: true);

        string path = await downloader.DownloadAsync(TrustedUrl, Version, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(File.Exists(path));
        Assert.Equal([1, 2, 3], await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal([path + ".partial"], verifier.VerifiedPaths);
    }

    [Fact]
    public async Task Reuses_cached_setup_when_its_signature_is_valid()
    {
        using var directory = new TemporaryDirectory();
        string destination = Path.Combine(directory.Path, Version, ProductIdentity.GetSetupAssetName(Version));
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        await File.WriteAllBytesAsync(destination, [9, 8, 7], TestContext.Current.CancellationToken);
        var handler = new StubHandler([1, 2, 3]);
        var verifier = new FakeVerifier { Result = true };
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            verifier,
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path);

        string path = await downloader.DownloadAsync(TrustedUrl, Version, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(destination, path);
        Assert.Empty(handler.RequestedUrls);
        Assert.Equal([destination], verifier.VerifiedPaths);
        Assert.Equal([9, 8, 7], await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Reuses_cached_unsigned_setup_only_when_unsigned_updates_are_allowed()
    {
        using var directory = new TemporaryDirectory();
        string destination = Path.Combine(directory.Path, Version, ProductIdentity.GetSetupAssetName(Version));
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        await File.WriteAllBytesAsync(destination, [9, 8, 7], TestContext.Current.CancellationToken);
        var handler = new StubHandler([1, 2, 3]);
        var verifier = new FakeVerifier { Result = false };
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            verifier,
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path,
            allowUnsignedUpdates: true);

        string path = await downloader.DownloadAsync(TrustedUrl, Version, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(destination, path);
        Assert.Empty(handler.RequestedUrls);
        Assert.Equal([9, 8, 7], await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Rejects_untrusted_url_without_network_request()
    {
        using var directory = new TemporaryDirectory();
        var handler = new StubHandler([1]);
        var downloader = new SetupUpdateDownloader(
            new HttpClient(handler),
            new FakeVerifier { Result = true },
            NullLogger<SetupUpdateDownloader>.Instance,
            directory.Path);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            downloader.DownloadAsync("https://example.com/setup.exe", Version, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Empty(handler.RequestedUrls);
    }

    private sealed class FakeVerifier : IUpdatePackageVerifier
    {
        public bool Result { get; set; }
        public List<string> VerifiedPaths { get; } = [];

        public bool Verify(string filePath)
        {
            VerifiedPaths.Add(filePath);
            return Result;
        }
    }

    private sealed class StubHandler(byte[] content) : HttpMessageHandler
    {
        public List<string> RequestedUrls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestedUrls.Add(request.RequestUri?.AbsoluteUri ?? string.Empty);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(content),
            });
        }
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AddinManager-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}

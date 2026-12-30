using System.IO;
using Revit.AddinManager.Setup.Services;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class MsiPayloadProviderTests
{
    [Fact]
    public async Task ExplicitMsiPath_IsReturnedWithoutTemporaryDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "AddinManager-payload-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "app.msi");
        try
        {
            await File.WriteAllBytesAsync(path, [1, 2, 3], TestContext.Current.CancellationToken);
            var provider = new MsiPayloadProvider();

            using var payload = await provider.AcquireAsync(path, TestContext.Current.CancellationToken);

            Assert.Equal(Path.GetFullPath(path), payload.MsiPath);
            payload.Dispose();
            Assert.True(File.Exists(path));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task MissingExplicitMsiPath_ThrowsFileNotFound()
    {
        string path = Path.Combine(Path.GetTempPath(), "AddinManager-missing-" + Guid.NewGuid().ToString("N") + ".msi");
        var provider = new MsiPayloadProvider();

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            provider.AcquireAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task MissingEmbeddedPayload_ThrowsInvalidOperation()
    {
        var provider = new MsiPayloadProvider();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            provider.AcquireAsync(explicitMsiPath: null, TestContext.Current.CancellationToken));
    }
}

using System.IO;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.Services;

public sealed class AuthenticodeUpdatePackageVerifierTests
{
    [Fact]
    public void Unsigned_or_missing_file_is_not_trusted()
    {
        string path = Path.Combine(Path.GetTempPath(), "AddinManager-unsigned-" + Guid.NewGuid().ToString("N") + ".exe");
        try
        {
            File.WriteAllBytes(path, [0x4D, 0x5A]);
            var verifier = new AuthenticodeUpdatePackageVerifier();

            Assert.False(verifier.Verify(path));
            Assert.False(verifier.Verify(path + ".missing"));
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

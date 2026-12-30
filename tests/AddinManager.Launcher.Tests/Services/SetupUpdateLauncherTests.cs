using System.IO;
using AddinManager.Launcher.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.Services;

public sealed class SetupUpdateLauncherTests
{
    [Fact]
    public void Start_MissingSetupFile_ThrowsFileNotFound()
    {
        string path = Path.Combine(Path.GetTempPath(), "AddinManager-missing-setup-" + Guid.NewGuid().ToString("N") + ".exe");
        var launcher = new SetupUpdateLauncher(NullLogger<SetupUpdateLauncher>.Instance);

        Assert.Throws<FileNotFoundException>(() => launcher.Start(path));
    }
}

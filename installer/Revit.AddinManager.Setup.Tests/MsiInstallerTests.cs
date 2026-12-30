using Revit.AddinManager.Setup.Models;
using Revit.AddinManager.Setup.Services;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class MsiInstallerTests
{
    [Fact]
    public void BuildsSilentInstallArguments()
    {
        MsiInstallOptions options = new(
            @"C:\Temp\Revit AddinManager.msi",
            @"C:\Logs\setup.msi.log",
            @"C:\Program Files\VolocyNazad\Revit.AddinManager",
            DesktopShortcut: true,
            StartMenuShortcut: false);

        string arguments = MsiInstaller.BuildArguments(options);

        Assert.Equal(
            "/i \"C:\\Temp\\Revit AddinManager.msi\" /qn /norestart /l*v \"C:\\Logs\\setup.msi.log\" DESKTOPSHORTCUT=1 STARTMENUSHORTCUT=0 INSTALLDIR=\"C:\\Program Files\\VolocyNazad\\Revit.AddinManager\"",
            arguments);
    }

    [Fact]
    public void OmitsInstallDirectoryWhenEmpty()
    {
        MsiInstallOptions options = new(@"C:\Temp\app.msi", @"C:\Logs\setup.msi.log", string.Empty, false, true);

        string arguments = MsiInstaller.BuildArguments(options);

        Assert.DoesNotContain("INSTALLDIR=", arguments, StringComparison.Ordinal);
        Assert.Contains("DESKTOPSHORTCUT=0 STARTMENUSHORTCUT=1", arguments, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0, InstallOutcome.Success)]
    [InlineData(3010, InstallOutcome.SuccessRebootRequired)]
    [InlineData(1641, InstallOutcome.SuccessRebootRequired)]
    [InlineData(1602, InstallOutcome.Canceled)]
    [InlineData(1603, InstallOutcome.Failed)]
    [InlineData(-1, InstallOutcome.Failed)]
    public void MapsMsiexecExitCodes(int exitCode, InstallOutcome expected) =>
        Assert.Equal(expected, MsiInstaller.MapExitCode(exitCode));
}

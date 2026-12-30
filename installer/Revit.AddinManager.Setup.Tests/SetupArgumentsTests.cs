using Revit.AddinManager.Setup.Models;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class SetupArgumentsTests
{
    [Fact]
    public void ParsesSilentShortcutAndPathSwitches()
    {
        SetupArguments arguments = SetupArguments.Parse(
        [
            "--silent",
            "--dir", @"C:\Apps\RevitAddinManager",
            "--log", @"C:\Logs\setup.log",
            "--no-desktop-shortcut",
            "--start-menu-shortcut",
            "--launch",
            "--msi", @"C:\Payload\app.msi",
        ]);

        Assert.True(arguments.Silent);
        Assert.Equal(@"C:\Apps\RevitAddinManager", arguments.InstallDirectory);
        Assert.Equal(@"C:\Logs\setup.log", arguments.LogPath);
        Assert.False(arguments.DesktopShortcut);
        Assert.True(arguments.StartMenuShortcut);
        Assert.True(arguments.Launch);
        Assert.Equal(@"C:\Payload\app.msi", arguments.MsiPath);
    }

    [Fact]
    public void AcceptsNsisSilentSwitchAndIgnoresUnknownArguments()
    {
        SetupArguments arguments = SetupArguments.Parse(["/S", "--unknown"]);

        Assert.True(arguments.Silent);
        Assert.Null(arguments.DesktopShortcut);
        Assert.Null(arguments.StartMenuShortcut);
    }

    [Theory]
    [InlineData("--dir")]
    [InlineData("--log")]
    [InlineData("--msi")]
    public void RejectsMissingValueAfterSwitch(string flag)
    {
        Assert.Throws<ArgumentException>(() => SetupArguments.Parse([flag]));
    }
}

using AddinManager.Core.Abstractions;
using Xunit;

namespace Revit.AddinManager.Setup.Tests;

public sealed class VersionNamingTests
{
    [Fact]
    public void KeepsPreReleaseLabelInMsiAndSetupAssetNames()
    {
        Assert.Equal("RevitAddinManager-1.10.0-preview.6.msi", ProductIdentity.GetMsiAssetName("1.10.0-preview.6"));
        Assert.Equal("RevitAddinManager-Setup-1.10.0-preview.6.exe", ProductIdentity.GetSetupAssetName("1.10.0-preview.6"));
    }
}

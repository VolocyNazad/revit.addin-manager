using Xunit;

namespace AddinManager.Fonts.Tests;

public sealed class FontSettingsServiceTests
{
    [Fact]
    public void MissingFile_DefaultsToBuiltInFonts()
    {
        var service = new FontSettingsService(TempPath());

        Assert.Equal(FontSettingsDefaults.InterfaceFont, service.InterfaceFont);
        Assert.Equal(FontSettingsDefaults.CodeFont, service.CodeFont);
    }

    [Fact]
    public void SetFonts_PersistsAcrossInstances()
    {
        string path = TempPath();
        var service = new FontSettingsService(path);
        service.SetInterfaceFont("Inter");
        service.SetCodeFont("JetBrains Mono");

        var reloaded = new FontSettingsService(path);
        Assert.Equal("Inter", reloaded.InterfaceFont);
        Assert.Equal("JetBrains Mono", reloaded.CodeFont);
    }

    [Fact]
    public void EmptyFont_RestoresDefaultAndTrimsWhitespace()
    {
        string path = TempPath();
        var service = new FontSettingsService(path);
        service.SetInterfaceFont("  Inter  ");
        Assert.Equal("Inter", service.InterfaceFont);

        service.SetInterfaceFont("   ");
        service.SetCodeFont(" OpenMono ");
        var reloaded = new FontSettingsService(path);

        Assert.Equal(FontSettingsDefaults.InterfaceFont, reloaded.InterfaceFont);
        Assert.Equal("OpenMono", reloaded.CodeFont);
    }

    [Fact]
    public void CorruptFile_DefaultsToBuiltInFonts()
    {
        string path = TempPath();
        File.WriteAllText(path, "not-json");

        var service = new FontSettingsService(path);

        Assert.Equal(FontSettingsDefaults.InterfaceFont, service.InterfaceFont);
        Assert.Equal(FontSettingsDefaults.CodeFont, service.CodeFont);
    }

    [Fact]
    public void UnavailableStorage_KeepsChoiceInMemory()
    {
        var service = new FontSettingsService(string.Empty);

        service.SetInterfaceFont("Inter");

        Assert.Equal("Inter", service.InterfaceFont);
    }

    private static string TempPath() => Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
}

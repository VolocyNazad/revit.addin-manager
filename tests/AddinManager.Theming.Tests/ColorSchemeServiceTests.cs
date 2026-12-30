using Xunit;

namespace AddinManager.Theming.Tests;

public sealed class ColorSchemeServiceTests
{
    [Fact]
    public void MissingFile_DefaultsToNatural()
    {
        Assert.Equal("natural", new ColorSchemeService(TempPath()).CurrentId);
    }

    [Fact]
    public void SetScheme_PersistsAcrossInstances()
    {
        string path = TempPath();
        new ColorSchemeService(path).SetScheme("catppuccin-frappe");

        ColorSchemeService reloaded = new(path);
        Assert.Equal("catppuccin-frappe", reloaded.CurrentId);
        Assert.True(reloaded.Current.Resolve(dark: true).IsDark);
    }

    [Theory]
    [InlineData("System", "natural")]
    [InlineData("Light", "natural")]
    [InlineData("Dark", "natural")]
    [InlineData("opencode", "natural")]
    [InlineData("Natural", "natural")]
    [InlineData("amoled", "amoled")]
    public void LegacyAndUnknownValues_NormalizeToCatalogScheme(string stored, string expected)
    {
        string path = TempPath();
        File.WriteAllText(path, stored);

        Assert.Equal(expected, new ColorSchemeService(path).CurrentId);
    }

    [Fact]
    public void CorruptFile_DefaultsToNatural()
    {
        string path = TempPath();
        File.WriteAllText(path, "not-a-scheme");

        Assert.Equal("natural", new ColorSchemeService(path).CurrentId);
    }

    [Fact]
    public void LegacyFile_WithKnownScheme_IsUsedWhenNewFileMissing()
    {
        string legacy = TempPath();
        File.WriteAllText(legacy, "cobalt2");

        var service = new ColorSchemeService(TempPath(), legacy);

        Assert.Equal("cobalt2", service.CurrentId);
    }

    [Fact]
    public void SetScheme_UnavailableStorage_KeepsChoiceInMemory()
    {
        var service = new ColorSchemeService(string.Empty);

        service.SetScheme("cobalt2");

        Assert.Equal("cobalt2", service.CurrentId);
    }

    private static string TempPath() => Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
}

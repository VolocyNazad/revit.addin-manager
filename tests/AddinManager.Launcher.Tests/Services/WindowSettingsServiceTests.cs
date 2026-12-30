using System.IO;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.Services;

public sealed class WindowSettingsServiceTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();

    [Fact]
    public void Save_ThenLoad_ReturnsTheSameSettings()
    {
        string path = NewPath();
        using (var service = new WindowSettingsService(path)
        {
            MainLayout = MainLayout.Editor,
            EditorMode = EditorMode.EntriesMarkup,
            ListFraction = 0.42,
            EntriesFraction = 0.55,
            WindowWidth = 1400,
            WindowHeight = 800,
            IsWindowMaximized = true,
        })
        {
            Assert.Equal(MainLayout.Editor, service.MainLayout);
        }

        using var loaded = new WindowSettingsService(path);

        Assert.Equal(MainLayout.Editor, loaded.MainLayout);
        Assert.Equal(EditorMode.EntriesMarkup, loaded.EditorMode);
        Assert.Equal(0.42, loaded.ListFraction, precision: 6);
        Assert.Equal(0.55, loaded.EntriesFraction, precision: 6);
        Assert.Equal(1400, loaded.WindowWidth);
        Assert.Equal(800, loaded.WindowHeight);
        Assert.True(loaded.IsWindowMaximized);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{ not json")]
    [InlineData("null")]
    public void Load_MissingOrCorruptFile_ReturnsDefaults(string? content)
    {
        string path = NewPath();
        if (content is not null)
            File.WriteAllText(path, content);

        var loaded = new WindowSettingsService(path);

        Assert.Equal(WindowSettings.Default.MainLayout, loaded.MainLayout);
        Assert.Equal(WindowSettings.Default.EditorMode, loaded.EditorMode);
        Assert.Equal(WindowSettings.Default.ListFraction, loaded.ListFraction);
        Assert.Equal(WindowSettings.Default.WindowWidth, loaded.WindowWidth);
    }

    [Fact]
    public void Load_OutOfRangeValues_AreNormalized()
    {
        string path = NewPath();
        File.WriteAllText(
            path,
            """
            {
              "MainLayout": 99,
              "EditorMode": 99,
              "ListFraction": 0.01,
              "EntriesFraction": 0.99,
              "WindowWidth": 100,
              "WindowHeight": 100,
              "IsWindowMaximized": true
            }
            """);

        var loaded = new WindowSettingsService(path);

        Assert.Equal(WindowSettings.Default.MainLayout, loaded.MainLayout);
        Assert.Equal(WindowSettings.Default.EditorMode, loaded.EditorMode);
        Assert.Equal(0.10, loaded.ListFraction, precision: 6);
        Assert.Equal(0.90, loaded.EntriesFraction, precision: 6);
        Assert.Equal(WindowSettings.Default.WindowWidth, loaded.WindowWidth);
        Assert.Equal(WindowSettings.Default.WindowHeight, loaded.WindowHeight);
        Assert.True(loaded.IsWindowMaximized);
    }

    [Fact]
    public void UnwritablePath_KeepsChoiceInMemory()
    {
        string directory = _tempDirectories.Create();
        File.WriteAllText(directory, "blocking file");
        using var service = new WindowSettingsService(Path.Combine(directory, "window-settings.json"));

        service.MainLayout = MainLayout.List;
        service.ListFraction = 0.25;

        Assert.Equal(MainLayout.List, service.MainLayout);
        Assert.Equal(0.25, service.ListFraction, precision: 6);
    }

    [Fact]
    public void Dispose_FlushesDebouncedSettings()
    {
        string path = NewPath();
        var service = new WindowSettingsService(path);
        service.MainLayout = MainLayout.List;
        service.ListFraction = 0.25;

        service.Dispose();

        using var loaded = new WindowSettingsService(path);
        Assert.Equal(MainLayout.List, loaded.MainLayout);
        Assert.Equal(0.25, loaded.ListFraction, precision: 6);
    }

    private string NewPath()
    {
        string directory = _tempDirectories.Create();
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "window-settings.json");
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}

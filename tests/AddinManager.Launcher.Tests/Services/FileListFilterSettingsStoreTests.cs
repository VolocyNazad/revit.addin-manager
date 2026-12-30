using System.IO;
using AddinManager.Launcher.Services;

namespace AddinManager.Launcher.Tests.Services;

/// <summary>
/// Файл осей списка: сохранение и чтение, тихие умолчания на битом или недоступном файле,
/// приведение чужих значений к допустимым осям.
/// </summary>
public sealed class FileListFilterSettingsStoreTests : IDisposable
{
    private readonly TempDirectorySet _tempDirectories = new();

    [Fact]
    public void Save_ThenLoad_ReturnsTheSameAxes()
    {
        string path = NewPath();
        var saved = new FileListQuery(
            ScopeFilter.Machine,
            "2026",
            EnabledFilter.Disabled,
            "accent",
            ListSortOrder.Version,
            SortDescending: true,
            GroupByScope: false,
            GroupByVersion: true);

        using (var store = new FileListFilterSettingsStore(path))
            store.Save(saved);
        using var loadedStore = new FileListFilterSettingsStore(path);
        FileListQuery loaded = loadedStore.Load();

        Assert.Equal(saved, loaded);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("{ not json")]
    [InlineData("""{ "Scope": "Galaxy", "Enabled": "All", "SortOrder": "Name" }""")]
    public void Load_MissingCorruptOrUnknownFile_ReturnsDefaults(string? content)
    {
        string path = NewPath();
        if (content is not null)
            File.WriteAllText(path, content);

        Assert.Equal(FileListQuery.Default, new FileListFilterSettingsStore(path).Load());
    }

    [Fact]
    public void Load_UnknownEnumNumbers_FallBackPerAxis()
    {
        string path = NewPath();
        File.WriteAllText(
            path,
            """
            {
              "Scope": 99,
              "Version": null,
              "Enabled": 42,
              "SearchText": null,
              "SortOrder": 7,
              "SortDescending": false,
              "GroupByScope": false,
              "GroupByVersion": false
            }
            """);

        Assert.Equal(FileListQuery.Default, new FileListFilterSettingsStore(path).Load());
    }

    [Fact]
    public void Load_BothGroupingFlags_KeepsTheScopeGrouping()
    {
        string path = NewPath();
        File.WriteAllText(
            path,
            """
            {
              "Scope": "All",
              "Version": null,
              "Enabled": "All",
              "SearchText": null,
              "SortOrder": "Name",
              "SortDescending": false,
              "GroupByScope": true,
              "GroupByVersion": true
            }
            """);

        FileListQuery loaded = new FileListFilterSettingsStore(path).Load();

        Assert.True(loaded.GroupByScope);
        Assert.False(loaded.GroupByVersion);
    }

    [Fact]
    public void Load_WhitespaceSearch_IsTreatedAsNoSearch()
    {
        string path = NewPath();
        File.WriteAllText(path, """{ "SearchText": "   " }""");

        Assert.Null(new FileListFilterSettingsStore(path).Load().SearchText);
    }

    [Fact]
    public void EmptyPath_KeepsDefaultsAndDoesNotThrow()
    {
        using var store = new FileListFilterSettingsStore(string.Empty);

        store.Save(FileListQuery.Default with { SearchText = "query" });

        Assert.Equal(FileListQuery.Default, store.Load());
    }

    [Fact]
    public void Dispose_FlushesDebouncedFilters()
    {
        string path = NewPath();
        var store = new FileListFilterSettingsStore(path);
        store.Save(FileListQuery.Default with { SearchText = "accent" });

        store.Dispose();

        using var loaded = new FileListFilterSettingsStore(path);
        Assert.Equal("accent", loaded.Load().SearchText);
    }

    private string NewPath()
    {
        string directory = _tempDirectories.Create();
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "list-filters.json");
    }

    /// <inheritdoc />
    public void Dispose() => _tempDirectories.Dispose();
}

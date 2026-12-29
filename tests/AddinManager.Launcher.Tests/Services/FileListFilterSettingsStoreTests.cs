using System.IO;
using AddinManager.Launcher.Services;
using AddinManager.Launcher.Tests.TestDoubles;
using AddinManager.Launcher.ViewModels;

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

        new FileListFilterSettingsStore(path).Save(saved);
        FileListQuery loaded = new FileListFilterSettingsStore(path).Load();

        Assert.Equal(saved, loaded);
    }

    [Fact]
    public void Load_MissingFile_ReturnsDefaults() =>
        Assert.Equal(FileListQuery.Default, new FileListFilterSettingsStore(NewPath()).Load());

    [Fact]
    public void Load_CorruptFile_ReturnsDefaults()
    {
        string path = NewPath();
        File.WriteAllText(path, "{ not json");

        Assert.Equal(FileListQuery.Default, new FileListFilterSettingsStore(path).Load());
    }

    [Fact]
    public void Load_UnknownEnumName_ReturnsDefaults()
    {
        string path = NewPath();
        File.WriteAllText(path, """{ "Scope": "Galaxy", "Enabled": "All", "SortOrder": "Name" }""");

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
        var store = new FileListFilterSettingsStore(string.Empty);

        store.Save(FileListQuery.Default with { SearchText = "query" });

        Assert.Equal(FileListQuery.Default, store.Load());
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

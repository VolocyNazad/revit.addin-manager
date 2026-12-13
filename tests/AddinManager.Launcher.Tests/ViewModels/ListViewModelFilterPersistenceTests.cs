using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Tests.TestDoubles;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Оси списка файлов (поиск, фильтры, сортировка, группировка) читаются из сохранённого файла
/// при старте и записываются при каждой правке; список записей это не затрагивает.
/// </summary>
public sealed class ListViewModelFilterPersistenceTests
{
    [Fact]
    public void Constructor_AppliesSavedFilters()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", AddinScope.User), NewFile("B.addin", AddinScope.Machine));
        var saved = new FileListQuery(
            ScopeFilter.Machine,
            "2025",
            EnabledFilter.All,
            "B",
            ListSortOrder.Version,
            SortDescending: true,
            GroupByScope: true,
            GroupByVersion: false);
        var filters = new FakeListFilterSettingsStore(saved);

        var list = ListViewModelFixture.Create(store, filterSettings: filters);

        Assert.Equal(ScopeFilter.Machine, list.ScopeFilter);
        Assert.Equal("2025", list.VersionFilter);
        Assert.Equal("B", list.SearchText);
        Assert.Equal(ListSortOrder.Version, list.SortOrder);
        Assert.True(list.SortDescending);
        Assert.True(list.GroupByScope);
        var visible = Assert.Single(list.FilesView.Cast<AddinFileRowViewModel>());
        Assert.Equal("B.addin", visible.FileName);
    }

    [Fact]
    public void Constructor_WithoutSavedFile_KeepsDefaultsAndWritesNothing()
    {
        var list = NewList(out var filters);

        Assert.Equal(ScopeFilter.All, list.ScopeFilter);
        Assert.Null(list.SearchText);
        Assert.Equal(ListSortOrder.Name, list.SortOrder);
        Assert.False(list.GroupByScope);
        Assert.Empty(filters.Saves);
    }

    [Fact]
    public void Constructor_SavedVersionThatDisappeared_IsDroppedAndSaved()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", AddinScope.User));
        var filters = new FakeListFilterSettingsStore(FileListQuery.Default with { Version = "2019" });

        var list = ListViewModelFixture.Create(store, filterSettings: filters);

        Assert.Null(list.VersionFilter);
        Assert.Null(filters.Saves[^1].Version);
    }

    [Fact]
    public void ChangingAxis_SavesTheWholeSnapshot()
    {
        var list = NewList(out var filters);

        list.SearchText = "A";
        list.SortOrder = ListSortOrder.Scope;
        list.SortDescending = true;

        FileListQuery last = filters.Saves[^1];
        Assert.Equal("A", last.SearchText);
        Assert.Equal(ListSortOrder.Scope, last.SortOrder);
        Assert.True(last.SortDescending);
        Assert.Equal(ScopeFilter.All, last.Scope);
    }

    [Fact]
    public void GroupingAxis_SavesMutuallyExclusiveFlags()
    {
        var list = NewList(out var filters);

        list.GroupByScope = true;
        Assert.True(filters.Saves[^1].GroupByScope);
        Assert.False(filters.Saves[^1].GroupByVersion);

        list.GroupByVersion = true;
        Assert.False(filters.Saves[^1].GroupByScope);
        Assert.True(filters.Saves[^1].GroupByVersion);
    }

    private static ListViewModel NewList(out FakeListFilterSettingsStore filters)
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", AddinScope.User), NewFile("B.addin", AddinScope.Machine));
        filters = new FakeListFilterSettingsStore();
        return ListViewModelFixture.Create(store, filterSettings: filters);
    }

    private static AddinFile NewFile(string fileName, AddinScope scope) =>
        new(fileName, scope, "2025", Enabled: true,
            FullPath: $@"C:\fake\2025\{fileName}",
            VersionRootDirectory: @"C:\fake\2025",
            Manifest: new AddinManifest([], null, null, null, null, [], [], []));
}

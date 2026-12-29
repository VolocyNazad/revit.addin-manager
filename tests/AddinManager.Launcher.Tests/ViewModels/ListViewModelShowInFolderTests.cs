using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// "Показать в папке": команда передаёт открывателю полный путь выбранного файла;
/// без выбора недоступна. Только новые тесты, существующие не трогаем.
/// </summary>
public sealed class ListViewModelShowInFolderTests
{
    [Fact]
    public void ShowInFolder_RevealsSelectedFilePath()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", AddinScope.User, "2025", enabled: true));
        var opener = new FakeFolderOpener();
        var list = NewList(store, opener);

        list.ShowInFolderCommand.Execute(null);

        Assert.Equal([list.SelectedFile!.FullPath], opener.RevealedPaths);
    }

    [Fact]
    public void ShowInFolder_NoSelection_CannotExecute()
    {
        var list = NewList(new FakeAddinStore(), new FakeFolderOpener());

        Assert.Null(list.SelectedFile);
        Assert.False(list.ShowInFolderCommand.CanExecute(null));
    }

    [Fact]
    public void ShowInFolder_ExplicitRow_RevealsThatRowNotSelection()
    {
        var store = new FakeAddinStore();
        store.SetFiles(
            "2025",
            NewFile("A.addin", AddinScope.User, "2025", enabled: true),
            NewFile("B.addin", AddinScope.User, "2025", enabled: true));
        var opener = new FakeFolderOpener();
        var list = NewList(store, opener);
        var clicked = list.Files.Single(f => f.FileName == "B.addin");
        Assert.NotEqual(clicked, list.SelectedFile);

        list.ShowInFolderCommand.Execute(clicked);

        Assert.Equal([clicked.FullPath], opener.RevealedPaths);
    }

    private static ListViewModel NewList(FakeAddinStore store, FakeFolderOpener opener)
    {
        var dialog = new FakeDialogService();
        var toast = new FakeToastService();
        var undo = ListViewModelFixture.CreateUndoService(store);
        return new(
            ListViewModelFixture.CreateOperations(store, dialog, undo),
            new FakeAddinChangeWatcher(),
            new RecordingUiDispatcher(),
            NullLogger<ListViewModel>.Instance,
            new FakeLocalizationService(),
            TestLocalization.For<ListViewModel>(),
            ListViewModelFixture.CreateCatalog(store),
            new FakeInstalledRevitVersions(),
            toast,
            new FakeRevitProcessGuard(),
            dialog,
            opener,
            new FakeClipboardService(),
            undo);
    }

    private static AddinFile NewFile(string fileName, AddinScope scope, string version, bool enabled) =>
        new(fileName, scope, version, enabled,
            FullPath: $@"C:\fake\{version}\{fileName}",
            VersionRootDirectory: $@"C:\fake\{version}",
            Manifest: new AddinManifest([], null, null, null, null, [], [], []));
}

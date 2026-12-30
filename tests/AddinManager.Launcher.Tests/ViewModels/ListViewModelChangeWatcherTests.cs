using System.Globalization;
using System.IO;
using AddinManager.Core.Abstractions.Parsing;
using AddinManager.Core.Abstractions.Storage;
using AddinManager.Core.Parsing;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Abstractions.Composition;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Services;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.Tests.ViewModels;

/// <summary>
/// Проверяет вторую часть задачи ("если меняем что-то в файловой системе, окно тоже
/// обновляется"): <see cref="ListViewModel"/> должен запускать слежение
/// (<see cref="IAddinChangeWatcher"/>) при создании и перечитывать диск (<see cref="ListViewModel.Refresh"/>)
/// на каждое его срабатывание — через <see cref="IUiDispatcher"/>, а не напрямую (событие
/// watcher'а может прийти не из потока UI, см. его контракт).
/// </summary>
public sealed class ListViewModelChangeWatcherTests
{
    private static readonly IAddinManifestParser Parser =
        new LinqToXmlAddinManifestParser(TestLocalization.For<LinqToXmlAddinManifestParser>());

    [Fact]
    public void Constructor_StartsChangeWatcher()
    {
        var watcher = new FakeAddinChangeWatcher();

        _ = NewListViewModel(new FakeAddinStore(), watcher, out _);

        Assert.Equal(1, watcher.StartCallCount);
    }

    [Fact]
    public void ChangeWatcher_Changed_RefreshesThroughDispatcher()
    {
        var store = new FakeAddinStore();
        var watcher = new FakeAddinChangeWatcher();
        var list = NewListViewModel(store, watcher, out var dispatcher);
        var scansBeforeRaise = store.ScanCallCount;

        watcher.Raise();

        Assert.True(dispatcher.InvokeCount > 0, "Changed должен маршалиться через IUiDispatcher.Invoke.");
        Assert.True(store.ScanCallCount > scansBeforeRaise, "Changed должен приводить к повторному ScanVersion (т.е. Refresh()).");
        Assert.Equal(0, list.FileCount); // диск как был пуст, так и остался — Refresh честно это подтвердил
    }

    [Fact]
    public void ChangeWatcher_Changed_PicksUpFileThatAppearedOnDisk()
    {
        var store = new FakeAddinStore();
        var watcher = new FakeAddinChangeWatcher();
        var list = NewListViewModel(store, watcher, out _);

        Assert.Equal(0, list.FileCount);

        // Файл "появился на диске" между сканированиями — типичный случай внешнего изменения.
        store.SetFiles("2025", NewFile("New.addin", "2025"));
        watcher.Raise();

        Assert.Equal(1, list.FileCount);
        Assert.Equal("New.addin", list.SelectedFile?.FileName);
    }

    [Fact]
    public void ChangeWatcher_Changed_PicksUpFileThatDisappearedFromDisk()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("Gone.addin", "2025"));
        var watcher = new FakeAddinChangeWatcher();
        var list = NewListViewModel(store, watcher, out _);

        Assert.Equal(1, list.FileCount);

        // Файл удалили извне (в проводнике, другим процессом) между сканированиями.
        store.SetFiles("2025");
        watcher.Raise();

        Assert.Equal(0, list.FileCount);
        Assert.Null(list.SelectedFile);
    }

    /// <summary>
    /// Часть плотного логирования "сервисов обновления данных аддинов" — когда файл, выбранный
    /// до Refresh, не пережил пересканирование (удалён извне между сканированиями), это должно
    /// быть видно в логе на уровне Information, а не только по факту смены SelectedFile.
    /// </summary>
    [Fact]
    public void Refresh_PreviousSelectionGone_LogsInformation()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("Gone.addin", "2025"));
        var watcher = new FakeAddinChangeWatcher();
        var logger = new RecordingLogger<ListViewModel>();
        var list = ListViewModelFixture.Create(store, changeWatcher: watcher, logger: logger);
        Assert.Equal("Gone.addin", list.SelectedFile?.FileName);

        store.SetFiles("2025");
        list.Refresh();

        Assert.True(
            logger.HasEntry(LogLevel.Information, "не пережил пересканирование"),
            "Потеря прежнего выбора при Refresh должна быть залогирована на уровне Information.");
    }

    [Fact]
    public void Refresh_FindsFilesForVersion_LogsDebugCount()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", "2025"));
        var watcher = new FakeAddinChangeWatcher();
        var logger = new RecordingLogger<FileCatalog>();

        _ = ListViewModelFixture.Create(store, changeWatcher: watcher, catalogLogger: logger);

        Assert.True(
            logger.HasEntry(LogLevel.Debug, "2025"),
            "Найденные для конкретной версии файлы должны попадать в Debug-лог каталога с номером версии.");
    }

    /// <summary>
    /// Смена языка — тоже Refresh (пересоздаёт строки, те читают новые строки при построении),
    /// и тоже через <see cref="IUiDispatcher"/> — тот же путь,
    /// что у внешнего изменения диска выше.
    /// </summary>
    [Fact]
    public void Localization_LanguageChanged_RefreshesThroughDispatcher()
    {
        var store = new FakeAddinStore();
        var watcher = new FakeAddinChangeWatcher();
        var dispatcher = new RecordingUiDispatcher();
        var localization = new FakeLocalizationService();
        var list = NewListViewModel(store, watcher, dispatcher, localization, new FakeRevitProcessGuard(), new FakeDialogService());
        var scansBeforeRaise = store.ScanCallCount;

        localization.RaiseLanguageChanged();

        Assert.True(dispatcher.InvokeCount > 0, "Смена языка должна маршалиться через IUiDispatcher.Invoke.");
        Assert.True(store.ScanCallCount > scansBeforeRaise, "Смена языка должна приводить к повторному ScanVersion (т.е. Refresh()).");
        Assert.Equal(0, list.FileCount);
    }

    /// <summary>
    /// Подписи тулбара читаются из resx под текущую <see cref="CultureInfo.CurrentUICulture"/>,
    /// а не зашиты: культуру выставляет сам тест, чтобы не зависеть от языка ОС.
    /// </summary>
    [Fact]
    public void Labels_FollowCurrentUiCulture()
    {
        var list = NewListViewModel(new FakeAddinStore(), new FakeAddinChangeWatcher(), out _);

        TestCulture.RunIn("ru", () =>
        {
            Assert.Equal("Поиск по имени", list.SearchPlaceholder);
            Assert.Equal("Имя", list.SortNameLabel);
            Assert.Equal("Область", list.SortScopeLabel);
            Assert.Equal("Версия", list.SortVersionLabel);
            Assert.Equal("Область", list.GroupScopeLabel);
            Assert.Equal("Версия", list.GroupVersionLabel);
        });
        TestCulture.RunIn("en", () =>
        {
            Assert.Equal("Search by name", list.SearchPlaceholder);
            Assert.Equal("Name", list.SortNameLabel);
            Assert.Equal("Scope", list.SortScopeLabel);
            Assert.Equal("Version", list.SortVersionLabel);
            Assert.Equal("Scope", list.GroupScopeLabel);
            Assert.Equal("Version", list.GroupVersionLabel);
        });
    }

    /// <summary>
    /// Строки списка обязан создавать контейнер через фабрику: Refresh сканирует диск, а сами
    /// строки собирает <see cref="IAddinFileRowViewModelFactory"/>
    /// (прямого <c>new</c> в прод-коде нет — см. политику в docs/policies/development.md).
    /// </summary>
    [Fact]
    public void Refresh_CreatesRowsThroughFactory()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", "2025"), NewFile("B.addin", "2025"));
        var factory = new FakeFileRowFactory(store);
        var list = ListViewModelFixture.Create(store, rowFactory: factory);

        Assert.Equal(2, factory.CreatedFiles.Count);
        Assert.Equal(2, list.Files.Count);
    }

    /// <summary>
    /// Ручное обновление по кнопке показывает тост-подтверждение на языке интерфейса, а тихий
    /// <see cref="ListViewModel.Refresh"/> (старт, вотчер, сохранения) — нет.
    /// </summary>
    [Fact]
    public void RefreshManualCommand_ShowsToastButSilentRefreshDoesNot()
    {
        var store = new FakeAddinStore();
        var toast = new FakeToastService();
        var list = ListViewModelFixture.Create(store, toastService: toast);
        Assert.Empty(toast.ShownMessages);

        TestCulture.RunIn("ru", () =>
        {
            list.RefreshManualCommand.Execute(null);

            Assert.Equal(["Список обновлён"], toast.ShownMessages);
        });

        list.Refresh();

        Assert.Single(toast.ShownMessages);
    }

    /// <summary>
    /// Пока жив Revit, тогглы строк гаснут: сторож разносит состояние по строкам, новые строки
    /// после Refresh подхватывают текущее.
    /// </summary>
    [Fact]
    public void GuardChanged_LocksRows()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin", "2025"));
        var guard = new FakeRevitProcessGuard();
        var list = ListViewModelFixture.Create(store, guard: guard);
        var row = Assert.Single(list.Files);
        Assert.False(row.IsLocked);

        guard.RunningVersions = new HashSet<string>(["2025"], StringComparer.Ordinal);
        guard.RaiseChanged();

        Assert.True(row.IsLocked);

        guard.RunningVersions = new HashSet<string>(StringComparer.Ordinal);
        guard.RaiseChanged();

        Assert.False(row.IsLocked);
    }

    /// <summary>
    /// Крестик строки: подтверждение — файл исчезает из стора и списка, выбор переезжает
    /// (тут список пуст — в null); отказ — ничего не трогает, даже рескана нет.
    /// </summary>
    [Fact]
    public void RowDeleteCommand_Confirmed_DeletesAndRefreshes()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("Gone.addin", "2025"));
        var dialog = new FakeDialogService();
        var list = NewListViewModel(store, new FakeAddinChangeWatcher(), out _, dialog);
        var row = Assert.Single(list.Files);
        Assert.Equal(1, list.FileCount);
        var scansBeforeDelete = store.ScanCallCount;

        TestCulture.RunIn("ru", () =>
        {
            row.DeleteCommand.Execute(null);

            Assert.Equal(["Переместить 'Gone.addin' в Корзину?"], dialog.ShownMessages);
        });

        Assert.Equal(0, list.FileCount);
        Assert.Null(list.SelectedFile);
        Assert.True(store.ScanCallCount > scansBeforeDelete, "После удаления список должен перечитаться.");
    }

    [Fact]
    public void RowDeleteCommand_Declined_DoesNothing()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("Stay.addin", "2025"));
        var dialog = new FakeDialogService { Result = false };
        var list = NewListViewModel(store, new FakeAddinChangeWatcher(), out _, dialog);
        var row = Assert.Single(list.Files);
        var scansBeforeDelete = store.ScanCallCount;

        row.DeleteCommand.Execute(null);

        Assert.Single(dialog.ShownMessages);
        Assert.Equal(1, list.FileCount);
        Assert.Equal("Stay.addin", list.SelectedFile?.FileName);
        Assert.Equal(scansBeforeDelete, store.ScanCallCount);
    }

    [Fact]
    public void RowDeleteCommand_StoreThrows_ShowsRowErrorAndKeepsSelection()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("Locked.addin", "2025"));
        var list = NewListViewModel(store, new FakeAddinChangeWatcher(), out _, new FakeDialogService());
        var row = Assert.Single(list.Files);
        store.ThrowOnNextDelete = new IOException("boom");

        row.DeleteCommand.Execute(null);

        Assert.Equal("boom", row.ErrorMessage);
        Assert.Equal("Locked.addin", list.SelectedFile?.FileName);
        Assert.Equal(1, list.FileCount);
    }

    private static ListViewModel NewListViewModel(
        FakeAddinStore store, FakeAddinChangeWatcher watcher, out RecordingUiDispatcher dispatcher)
    {
        dispatcher = new RecordingUiDispatcher();
        return NewListViewModel(store, watcher, dispatcher, new FakeLocalizationService(), new FakeRevitProcessGuard(), new FakeDialogService());
    }

    private static ListViewModel NewListViewModel(
        FakeAddinStore store, FakeAddinChangeWatcher watcher, out RecordingUiDispatcher dispatcher, FakeDialogService dialog)
    {
        dispatcher = new RecordingUiDispatcher();
        return NewListViewModel(store, watcher, dispatcher, new FakeLocalizationService(), new FakeRevitProcessGuard(), dialog);
    }

    private static ListViewModel NewListViewModel(
        FakeAddinStore store,
        FakeAddinChangeWatcher watcher,
        RecordingUiDispatcher dispatcher,
        FakeLocalizationService localization,
        FakeRevitProcessGuard guard,
        FakeDialogService dialog)
    {
        return ListViewModelFixture.Create(
            store, guard: guard, changeWatcher: watcher, dispatcher: dispatcher,
            localizationService: localization, dialogService: dialog);
    }

    private static AddinFile NewFile(string fileName, string version) =>
        new(fileName, AddinScope.User, version, Enabled: true,
            FullPath: $@"C:\fake\{version}\{fileName}",
            VersionRootDirectory: $@"C:\fake\{version}",
            Manifest: Parser.Parse(TestManifestXml.ValidAddin(fileName)));

}

using System.Threading;
using System.Windows.Controls;
using System.Windows.Data;
using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Services;
using AddinManager.Launcher.Tests.TestDoubles;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Tests.Views;

/// <summary>
/// Связка настоящего <see cref="ListBox"/> с <see cref="AddinManager.Launcher.ViewModels.ListViewModel"/>: WPF сам пишет
/// <see langword="null"/> в <c>SelectedItem</c>, когда фильтр скрывает выбранную строку или каталог
/// пересоздаёт строки после пересканирования. Это не переход на другой файл, поэтому редактор
/// сохраняет файл, подсветка возвращается вместе со строкой, а вопроса о несохранённых правках нет.
/// </summary>
public sealed class ListBoxSelectionTests
{
    [Fact]
    public void FilterHidingSelectedFile_KeepsFileAndAsksNothing()
    {
        RunOnSta(() =>
        {
            var store = new FakeAddinStore();
            store.SetFiles("2025", NewFile("A.addin"), NewFile("B.addin"));
            var dialog = new FakeDialogService();
            var dirty = new EditorDirtyState();
            dirty.Update(isDirty: true, save: () => true);
            var list = ListViewModelFixture.Create(store, dialogService: dialog, dirtyState: dirty);
            var box = CreateListBox(list);
            Assert.Same(list.Files[0], box.SelectedItem);

            list.SearchText = "B.addin";

            Assert.Empty(dialog.ShownMessages);
            Assert.Same(list.Files[0], list.SelectedFile);
        });
    }

    [Fact]
    public void FilterClearing_ReturnsHighlightToSelectedRow()
    {
        RunOnSta(() =>
        {
            var store = new FakeAddinStore();
            store.SetFiles("2025", NewFile("A.addin"), NewFile("B.addin"));
            var list = ListViewModelFixture.Create(store);
            var box = CreateListBox(list);
            list.SearchText = "B.addin";

            list.SearchText = null;

            Assert.Same(list.SelectedFile, box.SelectedItem);
        });
    }

    [Fact]
    public void FilterKeepingSelectedFile_DoesNotRenotifyTheSelection()
    {
        RunOnSta(() =>
        {
            var store = new FakeAddinStore();
            store.SetFiles("2025", NewFile("A.addin"), NewFile("B.addin"));
            var list = ListViewModelFixture.Create(store);
            CreateListBox(list);
            var notifications = 0;
            list.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ListViewModel.SelectedFile))
                    notifications++;
            };

            list.SearchText = "A.addin";

            Assert.Same(list.Files[0], list.SelectedFile);
            Assert.Equal(0, notifications);
        });
    }

    [Fact]
    public void Refresh_WithDirtyEditor_KeepsFileAndAsksNothing()
    {
        RunOnSta(() =>
        {
            var store = new FakeAddinStore();
            store.SetFiles("2025", NewFile("A.addin"), NewFile("B.addin"));
            var dialog = new FakeDialogService();
            var dirty = new EditorDirtyState();
            dirty.Update(isDirty: true, save: () => true);
            var list = ListViewModelFixture.Create(store, dialogService: dialog, dirtyState: dirty);
            var box = CreateListBox(list);

            list.Refresh();

            Assert.Empty(dialog.ShownMessages);
            Assert.NotNull(list.SelectedFile);
            Assert.Same(list.SelectedFile, box.SelectedItem);
        });
    }

    private static ListBox CreateListBox(ListViewModel list)
    {
        var box = new ListBox { ItemsSource = list.FilesView, SelectionMode = SelectionMode.Extended };
        BindingOperations.SetBinding(
            box,
            System.Windows.Controls.Primitives.Selector.SelectedItemProperty,
            new Binding(nameof(ListViewModel.SelectedFile)) { Source = list, Mode = BindingMode.TwoWay });

        // В виде ListBoxItem.IsSelected привязан к отметке строки, поэтому открытая строка
        // получает галочку, как только у неё появляется контейнер. Без окна контейнеров нет,
        // и этот шаг повторяет то, что сделал бы вид.
        list.SelectedFile?.IsSelected = true;
        return box;
    }

    private static AddinFile NewFile(string fileName) =>
        new(fileName, AddinScope.User, "2025", Enabled: true,
            FullPath: $@"C:\fake\2025\{fileName}",
            VersionRootDirectory: @"C:\fake\2025",
            Manifest: new AddinManifest([], null, null, null, null, [], [], []));

    private static void RunOnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
            throw new InvalidOperationException("Проверка WPF упала на STA-потоке.", failure);
    }
}

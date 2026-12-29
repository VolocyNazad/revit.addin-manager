using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using AddinManager.Core.Manifests;
using AddinManager.Core.Storage;
using AddinManager.Launcher.Abstractions.Services;
using AddinManager.Launcher.Views;
using AddinManager.Launcher.Views.Dialogs;
using ListView = AddinManager.Launcher.Views.ListView;

namespace AddinManager.Launcher.Tests.Views;

/// <summary>
/// Дымовая проверка XAML: реальные диалоги и <see cref="MarkupView"/> создаются поверх ресурсов
/// <see cref="App"/>. Компиляция XAML не ловит ошибки, которые WPF находит только при разборе BAML
/// (например, неразрешимый <c>Setter.Property</c> в общем стиле окна или отсутствующий
/// <c>StaticResource</c>). Здесь же проверяется выбор строк настоящего списка файлов.
/// </summary>
public sealed class DialogViewSmokeTests
{
    [Fact]
    public void Views_Construct_AndListSelectionStaysConsistent()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var application = new App();
                application.InitializeComponent();
                AssertDialogs(application);
                AssertListViewSelection();
            }
            catch (XamlParseException exception)
            {
                failure = new InvalidOperationException(
                    $"{exception.BaseUri} line {exception.LineNumber}:{exception.LinePosition}: {exception.Message}",
                    exception);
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

    private static void AssertDialogs(App application)
    {
        var initialScale = Assert.IsType<ScaleTransform>(application.Resources["AppScaleTransform"]);
        Assert.True(initialScale.IsFrozen);

        ConfirmDialogView confirm = new();
        AddFileDialogView addFile = new();
        AddEntryDialogView addEntry = new();
        UpdateDialogView update = new();
        MoveCopyDialogView moveCopy = new();
        MarkupView markup = new();

        Assert.NotNull(markup.FindName("EditorScaleButton"));
        Assert.NotNull(markup.FindName("Editor"));

        Border[] roots =
        [
            Assert.IsType<Border>(confirm.Content),
            Assert.IsType<Border>(addFile.Content),
            Assert.IsType<Border>(addEntry.Content),
            Assert.IsType<Border>(update.Content),
            Assert.IsType<Border>(moveCopy.Content),
        ];
        Assert.All(roots, root => Assert.Same(initialScale, root.LayoutTransform));

        var scaled = new ScaleTransform(1.5, 1.5);
        scaled.Freeze();
        application.Resources["AppScaleTransform"] = scaled;
        Assert.All(roots, root => Assert.Same(scaled, root.LayoutTransform));
        application.Resources["AppScaleTransform"] = initialScale;
    }

    private static void AssertListViewSelection()
    {
        var store = new FakeAddinStore();
        store.SetFiles("2025", NewFile("A.addin"), NewFile("B.addin"), NewFile("C.addin"));
        var list = ListViewModelFixture.Create(store, dispatcher: new WpfDispatcher());
        var view = new ListView { DataContext = list };
        var window = new Window
        {
            Content = view,
            Width = 500,
            Height = 500,
            ShowInTaskbar = false,
        };

        try
        {
            window.Show();
            DoEvents();
            var listBox = FindChild<ListBox>(view) ?? throw new InvalidOperationException("В виде нет списка.");
            Assert.Equal(1, list.SelectedCount);
            Assert.True(list.Files[0].IsSelected);
            Assert.Single(listBox.SelectedItems);

            listBox.SelectedItems.Remove(list.Files[0]);
            listBox.SelectedItems.Add(list.Files[1]);
            DoEvents();
            Assert.Single(listBox.SelectedItems);
            Assert.Equal(1, list.SelectedCount);
            Assert.False(list.Files[0].IsSelected);
            Assert.True(list.Files[1].IsSelected);

            var containerC = (ListBoxItem)listBox.ItemContainerGenerator.ContainerFromItem(list.Files[2]);
            var checkboxC = FindChild<CheckBox>(containerC) ?? throw new InvalidOperationException("У строки нет чекбокса.");
            checkboxC.IsChecked = true;
            DoEvents();
            Assert.Equal(2, list.SelectedCount);
            Assert.Equal(2, listBox.SelectedItems.Count);
            Assert.False(list.Files[0].IsSelected);
            Assert.True(list.Files[1].IsSelected);
            Assert.True(list.Files[2].IsSelected);

            list.SearchText = "A.addin";
            DoEvents();
            Assert.Equal(2, list.SelectedCount);
            Assert.True(list.Files[1].IsSelected);
            Assert.True(list.Files[2].IsSelected);
            Assert.Equal("B.addin", list.SelectedFile?.FileName);

            list.SearchText = null;
            DoEvents();
            Assert.Equal(2, list.SelectedCount);
            Assert.Equal(2, listBox.SelectedItems.Count);

            list.Refresh();
            DoEvents();
            Assert.Equal(2, list.SelectedCount);
            Assert.Equal(2, listBox.SelectedItems.Count);
            Assert.Equal("B.addin", list.SelectedFile?.FileName);
            Assert.False(list.Files.Single(file => file.FileName == "A.addin").IsSelected);
            Assert.True(list.Files.Single(file => file.FileName == "B.addin").IsSelected);
            Assert.True(list.Files.Single(file => file.FileName == "C.addin").IsSelected);
        }
        finally
        {
            window.Close();
        }
    }

    private static void DoEvents()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }

    private static T? FindChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            if (child is T match)
                return match;

            var nested = FindChild<T>(child);
            if (nested is not null)
                return nested;
        }

        return null;
    }

    private static AddinFile NewFile(string fileName) =>
        new(fileName, AddinScope.User, "2025", Enabled: true,
            FullPath: $@"C:\fake\2025\{fileName}",
            VersionRootDirectory: @"C:\fake\2025",
            Manifest: new AddinManifest([], null, null, null, null, [], [], []));

    private sealed class WpfDispatcher : IUiDispatcher
    {
        public void Invoke(Action action) => Dispatcher.CurrentDispatcher.Invoke(action);

        public void Post(Action action) => Dispatcher.CurrentDispatcher.BeginInvoke(action);
    }
}

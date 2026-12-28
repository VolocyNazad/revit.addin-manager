using System.ComponentModel;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Linq;
using AddinManager.Launcher.Abstractions;
using AddinManager.Launcher.Behaviors;

namespace AddinManager.Launcher.Tests.Behaviors;

/// <summary>
/// Связка выбора списка и отметки строк: выделение списком отмечает строку, смена отметки
/// выбирает строку в списке, а строка, скрытая фильтром, сохраняет отметку и возвращается
/// выбранной.
/// </summary>
public sealed class SelectionSyncBehaviorTests
{
    private static readonly XNamespace BehaviorsNamespace = "clr-namespace:AddinManager.Launcher.Behaviors";
    private const string EnabledAttribute = "SelectionSyncBehavior.Enabled";

    [Fact]
    public void SelectionChanged_MarksAddedRowAndClearsRemovedRow()
    {
        RunOnSta(() =>
        {
            var (listBox, rows) = CreateList();
            rows[0].IsSelected = false;
            rows[1].IsSelected = false;

            listBox.SelectedItems.Add(rows[0]);
            Assert.True(rows[0].IsSelected);

            listBox.SelectedItems.Add(rows[1]);
            Assert.True(rows[1].IsSelected);

            listBox.SelectedItems.Remove(rows[0]);
            Assert.False(rows[0].IsSelected);
            Assert.True(rows[1].IsSelected);
        });
    }

    [Fact]
    public void RowMarkChanged_SelectsAndDeselectsInList()
    {
        RunOnSta(() =>
        {
            var (listBox, rows) = CreateList();

            rows[0].IsSelected = true;
            Assert.Contains(rows[0], listBox.SelectedItems.Cast<TestRow>());

            rows[0].IsSelected = false;
            Assert.DoesNotContain(rows[0], listBox.SelectedItems.Cast<TestRow>());
        });
    }

    [Fact]
    public void FilterHidingMarkedRow_KeepsMarkAndSelectsItAgain()
    {
        RunOnSta(() =>
        {
            var rows = new List<TestRow> { new(), new() };
            var view = new ListCollectionView(rows);
            var listBox = new ListBox
            {
                ItemsSource = view,
                SelectionMode = SelectionMode.Extended,
            };
            SelectionSyncBehavior.SetEnabled(listBox, true);
            rows[0].IsSelected = true;

            view.Filter = item => ReferenceEquals(item, rows[1]);
            view.Refresh();
            Assert.True(rows[0].IsSelected);
            Assert.DoesNotContain(rows[0], listBox.SelectedItems.Cast<TestRow>());

            view.Filter = null;
            view.Refresh();
            Assert.True(rows[0].IsSelected);
            Assert.Contains(rows[0], listBox.SelectedItems.Cast<TestRow>());
        });
    }

    [Theory]
    [InlineData("ListView.xaml")]
    [InlineData("EntriesView.xaml")]
    public void View_EnablesSelectionSyncWithoutContainerIsSelectedBinding(string fileName)
    {
        var path = Path.Combine(RepositoryRoot.Find(), "src", "AddinManager.Launcher", "Views", fileName);
        var document = XDocument.Load(path);
        var listBoxes = document.Descendants()
            .Where(element => element.Name.LocalName == "ListBox")
            .ToList();

        Assert.NotEmpty(listBoxes);
        Assert.All(listBoxes, listBox =>
        {
            Assert.Equal("True", (string?)listBox.Attribute(BehaviorsNamespace + EnabledAttribute));
            var containerStyle = listBox.Elements()
                .SingleOrDefault(element => element.Name.LocalName == "ListBox.ItemContainerStyle")
                ?.Elements()
                .SingleOrDefault(element => element.Name.LocalName == "Style");
            Assert.NotNull(containerStyle);
            Assert.Contains("RowContainerStyle", (string?)containerStyle.Attribute("BasedOn"), StringComparison.Ordinal);
        });
        Assert.DoesNotContain(
            document.Descendants().Where(element => element.Name.LocalName == "Setter"),
            setter => (string?)setter.Attribute("Property") == "IsSelected");
    }

    private static (ListBox ListBox, TestRow[] Rows) CreateList()
    {
        TestRow[] rows = [new(), new()];
        var listBox = new ListBox
        {
            ItemsSource = rows,
            SelectionMode = SelectionMode.Extended,
        };
        SelectionSyncBehavior.SetEnabled(listBox, true);
        return (listBox, rows);
    }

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

    private sealed class TestRow : INotifyPropertyChanged, IBulkSelectableRow
    {
        private bool _isSelected;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                    return;

                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}

using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using AddinManager.Launcher.Abstractions;
using VolocyNazad.Wpf.DependencyProperties;

namespace AddinManager.Launcher.Behaviors;

/// <summary>
/// Держит выбор <see cref="ListBox"/> и отметку строк <see cref="IBulkSelectableRow.IsSelected"/>
/// в согласии без привязки <c>ListBoxItem.IsSelected</c>: выделение списком переносится в отметку
/// строки, а смена отметки (чекбокс, «Выбрать все», восстановление после перечитывания) — в выбор
/// списка.
/// </summary>
/// <remarks>
/// Привязка <c>ListBoxItem.IsSelected</c> к строке вместе с привязкой <c>SelectedItem</c>
/// добавляет уже выбранную при старте строку в <c>SelectedItems</c> второй раз. После обычного
/// клика по другой строке запасная копия возвращает отметку прежней строке, и список показывает
/// на одну отмеченную строку больше. Связка переносит выбор без участия контейнеров, поэтому
/// повторной записи в <c>SelectedItems</c> не возникает. Строку, ушедшую из текущего вида
/// (фильтр или пересборка каталога), связка не разотмечает: её отметка должна пережить возврат
/// в вид.
/// </remarks>
[GenerateAttachedDependencyProperty<bool>(
    "Enabled",
    XmlDocumentation = "Включает поведение на списке.",
    GetterXmlDocumentation = "<summary>Читает признак включения поведения.</summary>",
    SetterXmlDocumentation = "<summary>Задаёт признак включения поведения.</summary>")]
public static partial class SelectionSyncBehavior
{
    private static readonly ConditionalWeakTable<ListBox, SyncState> States = new();

    private static void OnEnabledChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is not ListBox listBox)
            return;

        if ((bool)e.NewValue)
        {
            var state = new SyncState(listBox);
            States.AddOrUpdate(listBox, state);
            state.Attach();
        }
        else if (States.TryGetValue(listBox, out var state))
        {
            state.Detach();
            States.Remove(listBox);
        }
    }

    private sealed class SyncState
    {
        private readonly ListBox _listBox;
        private readonly HashSet<IBulkSelectableRow> _rows = [];
        private bool _isSyncing;

        internal SyncState(ListBox listBox) => _listBox = listBox;

        internal void Attach()
        {
            _listBox.SelectionChanged += OnSelectionChanged;
            ((INotifyCollectionChanged)_listBox.Items).CollectionChanged += OnItemsChanged;
            TrackRows(_listBox.Items);
            ApplyRowMarksToSelection(_listBox.Items);
        }

        internal void Detach()
        {
            _listBox.SelectionChanged -= OnSelectionChanged;
            ((INotifyCollectionChanged)_listBox.Items).CollectionChanged -= OnItemsChanged;
            UntrackRows(_listBox.Items);
        }

        private void OnItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                UntrackAllRows();
                TrackRows(_listBox.Items);
                ApplyRowMarksToSelection(_listBox.Items);
                return;
            }

            if (e.OldItems is not null)
                UntrackRows(e.OldItems);

            if (e.NewItems is not null)
            {
                TrackRows(e.NewItems);
                ApplyRowMarksToSelection(e.NewItems);
            }
        }

        private void TrackRows(IEnumerable items)
        {
            foreach (var item in items)
            {
                if (item is not IBulkSelectableRow row || !_rows.Add(row))
                    continue;

                if (row is INotifyPropertyChanged notify)
                    notify.PropertyChanged += OnRowPropertyChanged;
            }
        }

        private void UntrackRows(IEnumerable items)
        {
            foreach (var item in items)
            {
                if (item is IBulkSelectableRow row && _rows.Remove(row) && row is INotifyPropertyChanged notify)
                    notify.PropertyChanged -= OnRowPropertyChanged;
            }
        }

        private void UntrackAllRows()
        {
            foreach (var row in _rows)
            {
                if (row is INotifyPropertyChanged notify)
                    notify.PropertyChanged -= OnRowPropertyChanged;
            }

            _rows.Clear();
        }

        private void ApplyRowMarksToSelection(IEnumerable items)
        {
            if (_isSyncing)
                return;

            _isSyncing = true;
            try
            {
                foreach (var item in items)
                {
                    if (item is IBulkSelectableRow { IsSelected: true } && !_listBox.SelectedItems.Contains(item))
                        _listBox.SelectedItems.Add(item);
                }
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing)
                return;

            _isSyncing = true;
            try
            {
                foreach (var item in e.AddedItems)
                {
                    if (item is IBulkSelectableRow { IsSelected: false } row)
                        row.IsSelected = true;
                }

                foreach (var item in e.RemovedItems)
                {
                    if (item is IBulkSelectableRow { IsSelected: true } row && _listBox.Items.Contains(item))
                        row.IsSelected = false;
                }
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void OnRowPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (_isSyncing || e.PropertyName != nameof(IBulkSelectableRow.IsSelected))
                return;

            if (sender is not IBulkSelectableRow row)
                return;

            _isSyncing = true;
            try
            {
                if (row.IsSelected)
                {
                    if (_listBox.Items.Contains(row) && !_listBox.SelectedItems.Contains(row))
                        _listBox.SelectedItems.Add(row);
                }
                else if (_listBox.SelectedItems.Contains(row))
                {
                    _listBox.SelectedItems.Remove(row);
                }
            }
            finally
            {
                _isSyncing = false;
            }
        }
    }
}

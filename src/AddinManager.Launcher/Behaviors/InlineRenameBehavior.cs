using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AddinManager.Launcher.Abstractions;
using VolocyNazad.Wpf.DependencyProperties;

namespace AddinManager.Launcher.Behaviors;

/// <summary>
/// Механика переименования строки прямо в списке: поле получает фокус и выделяет текст при
/// появлении, Enter сохраняет, Esc отменяет, потеря фокуса сохраняет начатое переименование.
/// </summary>
[GenerateAttachedDependencyProperty<bool>(
    "Enabled",
    XmlDocumentation = "Включает поведение переименования на поле ввода.",
    GetterXmlDocumentation = "<summary>Читает признак включения поведения.</summary>",
    SetterXmlDocumentation = "<summary>Задаёт признак включения поведения.</summary>")]
public static partial class InlineRenameBehavior
{
    private static readonly DispatcherPriority FocusPriority = DispatcherPriority.Input;

    private static void OnEnabledChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is not TextBox box)
            return;

        if ((bool)e.NewValue)
        {
            box.IsVisibleChanged += OnIsVisibleChanged;
            box.KeyDown += OnKeyDown;
            box.LostKeyboardFocus += OnLostKeyboardFocus;
        }
        else
        {
            box.IsVisibleChanged -= OnIsVisibleChanged;
            box.KeyDown -= OnKeyDown;
            box.LostKeyboardFocus -= OnLostKeyboardFocus;
        }
    }

    private static void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is not TextBox box || !box.IsVisible)
            return;

        // Поле только что появилось вместо TextBlock; фокус ставим после раскладки.
        box.Dispatcher.BeginInvoke(FocusPriority, new Action(() =>
        {
            if (!box.IsVisible)
                return;
            box.Focus();
            box.SelectAll();
        }));
    }

    private static void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not TextBox { DataContext: IInlineRenameRow row })
            return;

        if (TryHandleKey(row, e.Key))
            e.Handled = true;
    }

    private static void OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextBox { DataContext: IInlineRenameRow row })
            CommitIfRenaming(row);
    }

    internal static bool TryHandleKey(IInlineRenameRow row, Key key)
    {
        switch (key)
        {
            case Key.Enter:
                row.CommitRename();
                return true;
            case Key.Escape:
                row.CancelRename();
                return true;
            default:
                return false;
        }
    }

    internal static void CommitIfRenaming(IInlineRenameRow row)
    {
        if (row.IsRenaming)
            row.CommitRename();
    }
}

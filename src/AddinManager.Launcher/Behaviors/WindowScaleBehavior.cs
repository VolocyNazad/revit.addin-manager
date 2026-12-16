using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shell;
using AddinManager.Scaling;
using ICSharpCode.AvalonEdit;
using VolocyNazad.Wpf.DependencyProperties;

namespace AddinManager.Launcher.Behaviors;

/// <summary>
/// Масштаб главного окна: держит общий <see cref="ScaleTransform"/> приложения и размеры
/// хрома в актуальном состоянии, пересчитывает логический размер корня под масштаб,
/// а <c>Ctrl + колесо мыши</c> передаёт как шаг команде ViewModel.
/// </summary>
[GenerateAttachedDependencyProperty<int>(
    "ScalePercent",
    DefaultValueExpression = "100",
    XmlDocumentation = "Текущий масштаб окна в процентах.",
    GetterXmlDocumentation = "<summary>Читает масштаб окна.</summary>",
    SetterXmlDocumentation = "<summary>Задаёт масштаб окна и применяет его.</summary>")]
[GenerateAttachedDependencyProperty<ICommand>(
    "ScaleStepCommand",
    IsNullable = true,
    XmlDocumentation = "Команда шага масштаба для Ctrl + колесо мыши; параметр — направление (±1).",
    GetterXmlDocumentation = "<summary>Читает команду шага масштаба.</summary>",
    SetterXmlDocumentation = "<summary>Задаёт команду шага масштаба.</summary>")]
public static partial class WindowScaleBehavior
{
    private const double BaseCaptionHeight = 40;
    private const double BaseCornerRadius = 8;

    private static readonly DependencyProperty StateProperty = DependencyProperty.RegisterAttached(
        "State",
        typeof(WindowScaleState),
        typeof(WindowScaleBehavior),
        new PropertyMetadata(null));

    private static void OnScalePercentChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is Window window)
            EnsureState(window).ApplyScale();
    }

    private static WindowScaleState EnsureState(Window window)
    {
        if (window.GetValue(StateProperty) is WindowScaleState existing)
            return existing;

        var state = new WindowScaleState(window);
        window.SetValue(StateProperty, state);
        return state;
    }

    /// <summary>
    /// Обрабатывает колесо мыши с Ctrl: шагает масштаб через привязанную команду и сообщает,
    /// нужно ли пометить событие обработанным, чтобы панель под курсором не прокрутилась.
    /// </summary>
    internal static bool TryStepScale(Window window, int delta, ModifierKeys modifiers)
    {
        if ((modifiers & ModifierKeys.Control) == 0 || delta == 0)
            return false;

        if (GetScaleStepCommand(window) is { } command)
        {
            int direction = delta > 0 ? 1 : -1;
            if (command.CanExecute(direction))
                command.Execute(direction);
        }

        return true;
    }

    /// <summary>
    /// Источник события колеса лежит внутри AvalonEdit-редактора — такое колесо уходит
    /// редактору, а не масштабу окна.
    /// </summary>
    internal static bool IsInsideTextEditor(DependencyObject? source)
    {
        for (DependencyObject? current = source; current is not null;)
        {
            if (current is TextEditor)
                return true;

            DependencyObject? visualParent = current is Visual or Visual3D
                ? VisualTreeHelper.GetParent(current)
                : null;
            current = visualParent ?? LogicalTreeHelper.GetParent(current);
        }

        return false;
    }

    private sealed class WindowScaleState
    {
        private readonly Window _window;
        private int? _appliedScalePercent;

        internal WindowScaleState(Window window)
        {
            _window = window;
            window.Loaded += OnLoaded;
            window.SizeChanged += OnSizeChanged;
            window.PreviewMouseWheel += OnPreviewMouseWheel;
            window.Closed += OnClosed;
        }

        internal void ApplyScale()
        {
            int percent = Math.Clamp(
                GetScalePercent(_window),
                AppScaleService.MinimumPercent,
                AppScaleService.MaximumPercent);
            double scale = percent / 100.0;

            if (_appliedScalePercent != percent)
            {
                var transform = new ScaleTransform(scale, scale);
                transform.Freeze();
                if (Application.Current is { } application)
                    application.Resources["AppScaleTransform"] = transform;

                if (WindowChrome.GetWindowChrome(_window) is { } chrome)
                {
                    chrome.CaptionHeight = BaseCaptionHeight * scale;
                    chrome.CornerRadius = new CornerRadius(BaseCornerRadius * scale);
                }

                _appliedScalePercent = percent;
            }

            if (_window.ActualWidth > 0 && _window.ActualHeight > 0)
                SyncRootLayoutSize(_window.ActualWidth, _window.ActualHeight);
            else
                SyncRootLayoutSize(_window.Width, _window.Height);
        }

        private void OnLoaded(object sender, RoutedEventArgs e) => ApplyScale();

        private void OnSizeChanged(object sender, SizeChangedEventArgs e) =>
            SyncRootLayoutSize(e.NewSize.Width, e.NewSize.Height);

        private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Над редактором разметки Ctrl + колесо масштабирует сам редактор
            // (AvalonEditMarkupBehavior), а не всё окно.
            if (IsInsideTextEditor(e.OriginalSource as DependencyObject))
                return;

            if (TryStepScale(_window, e.Delta, Keyboard.Modifiers))
                e.Handled = true;
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            _window.Loaded -= OnLoaded;
            _window.SizeChanged -= OnSizeChanged;
            _window.PreviewMouseWheel -= OnPreviewMouseWheel;
            _window.Closed -= OnClosed;
        }

        /// <summary>
        /// Явный размер корня в логических единицах: LayoutTransform умножает его обратно на
        /// масштаб, поэтому после ручного изменения размеров окна содержимое гарантированно
        /// заполняет клиентскую область, а не остаётся в старом размере.
        /// </summary>
        private void SyncRootLayoutSize(double width, double height)
        {
            if (width <= 0 || height <= 0 || _window.Content is not FrameworkElement root)
                return;

            double scale = Math.Clamp(
                GetScalePercent(_window),
                AppScaleService.MinimumPercent,
                AppScaleService.MaximumPercent) / 100.0;
            root.Width = width / scale;
            root.Height = height / scale;
        }
    }
}

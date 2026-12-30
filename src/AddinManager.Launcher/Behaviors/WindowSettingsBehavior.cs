using System.Windows;
using AddinManager.Launcher.Abstractions.Services;
using VolocyNazad.Wpf.DependencyProperties;

namespace AddinManager.Launcher.Behaviors;

/// <summary>
/// Восстанавливает и сохраняет границы окна и состояние развёртывания через <see cref="IWindowSettings"/>.
/// Поведение владеет состоянием окна; представления только подключают его.
/// </summary>
[GenerateAttachedDependencyProperty<IWindowSettings>(
    "Settings",
    IsNullable = true,
    XmlDocumentation = "Window settings used to restore and save bounds and maximized state.",
    GetterXmlDocumentation = "<summary>Gets the window settings attached to the window.</summary>",
    SetterXmlDocumentation = "<summary>Attaches window settings to the window and restores saved bounds.</summary>")]
public static partial class WindowSettingsBehavior
{
    private static readonly DependencyProperty StateProperty = DependencyProperty.RegisterAttached(
        "State",
        typeof(WindowSettingsState),
        typeof(WindowSettingsBehavior),
        new PropertyMetadata(null));

    private static void OnSettingsChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        if (dependencyObject is not Window window)
            return;

        if (window.GetValue(StateProperty) is WindowSettingsState existing)
        {
            existing.Detach();
            window.ClearValue(StateProperty);
        }

        if (e.NewValue is IWindowSettings settings)
        {
            var state = new WindowSettingsState(window, settings);
            window.SetValue(StateProperty, state);
            state.Attach();
        }
    }

    private sealed class WindowSettingsState(Window window, IWindowSettings settings)
    {
        private bool _attached;

        internal void Attach()
        {
            if (double.IsFinite(settings.WindowWidth) && settings.WindowWidth > 0)
                window.Width = settings.WindowWidth;
            if (double.IsFinite(settings.WindowHeight) && settings.WindowHeight > 0)
                window.Height = settings.WindowHeight;

            if (window.IsLoaded)
                ApplyMaximized();
            else
                window.Loaded += OnLoaded;

            window.Closed += OnClosed;
            _attached = true;
        }

        internal void Detach()
        {
            if (!_attached)
                return;

            window.Loaded -= OnLoaded;
            window.Closed -= OnClosed;
            _attached = false;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            window.Loaded -= OnLoaded;
            ApplyMaximized();
        }

        private void ApplyMaximized()
        {
            if (settings.IsWindowMaximized)
                window.WindowState = WindowState.Maximized;
        }

        private void OnClosed(object? sender, EventArgs e)
        {
            Save();
            Detach();
        }

        private void Save()
        {
            bool maximized = window.WindowState == WindowState.Maximized;
            Rect bounds = window.WindowState == WindowState.Normal
                ? new Rect(0, 0, window.ActualWidth, window.ActualHeight)
                : window.RestoreBounds;
            if (double.IsFinite(bounds.Width) && bounds.Width >= 640)
                settings.WindowWidth = bounds.Width;
            if (double.IsFinite(bounds.Height) && bounds.Height >= 480)
                settings.WindowHeight = bounds.Height;
            settings.IsWindowMaximized = maximized;
        }
    }
}

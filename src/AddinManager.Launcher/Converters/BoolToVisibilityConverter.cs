using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Converters;

/// <summary>
/// Возвращает <see cref="Visibility.Visible"/>, когда привязанное <see cref="bool"/> равно
/// <see langword="true"/>, иначе <see cref="Visibility.Collapsed"/>; параметр
/// <c>ConverterParameter="Invert"</c> меняет оба результата на противоположные — у встроенного
/// <see cref="BooleanToVisibilityConverter"/> такого параметра нет, поэтому он не может покрыть
/// половину пары «скрыть, когда поддерживается» вроде <see cref="ManifestSettingsViewModel.IsSupported"/>
/// без второго отдельно вычисляемого свойства.
/// </summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        VisibilityConversion.FromFlag(value is true, parameter);

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

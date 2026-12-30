using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AddinManager.Launcher.Converters;

/// <summary>
/// Возвращает <see cref="Visibility.Collapsed"/>, когда привязанное значение равно
/// <see langword="null"/>, иначе <see cref="Visibility.Visible"/>; параметр
/// <c>ConverterParameter="Invert"</c> меняет оба результата на противоположные.
/// Для нестроковых значений; для строк используйте <see cref="NullOrEmptyToVisibilityConverter"/>.
/// </summary>
public sealed class NullToVisibilityConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        VisibilityConversion.FromFlag(value is not null, parameter);

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

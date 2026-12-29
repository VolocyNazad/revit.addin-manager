using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using AddinManager.Launcher.ViewModels;

namespace AddinManager.Launcher.Converters;

/// <summary>
/// <see cref="Visibility.Visible"/> when the bound <see cref="bool"/> is <see langword="true"/>,
/// otherwise <see cref="Visibility.Collapsed"/>; pass <c>ConverterParameter="Invert"</c> to flip
/// both outcomes — the built-in <see cref="BooleanToVisibilityConverter"/>
/// has no such parameter, so it can't cover the "hide when supported" half of a pair like
/// <see cref="ManifestSettingsViewModel.IsSupported"/> without a second,
/// separately-computed property.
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
